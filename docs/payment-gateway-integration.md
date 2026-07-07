# Payment Gateway Integration

## Context

Parents load money onto a wallet held in our platform ("top-ups") and
spend it on canteen orders and other services. We do not want to hold
card data, so we integrate with a third-party payment gateway (Stripe,
Adyen and similar all fit this shape) and treat it as the source of
truth for card authorisation and settlement.

Two flows dominate:

1. Top-up flow. User initiates a payment on our checkout, the gateway
   authorises and captures, we credit the wallet.
2. Reconciliation. We periodically compare our ledger against the
   gateway's settled transactions and correct any drift.

## High level shape

```
[Client] -- 1. create top-up ----> [API + Wallet] -- 2. create charge ---> [Gateway]
                                        ^                                       |
                                        |                                       |
                                        +--- 5. webhook: succeeded / failed ---+
                                        +--- 6. nightly recon pulls settlements
```

The client is never trusted to declare the payment succeeded. The
gateway is the source of truth, delivered either via webhook or via
the recon job.

## Data model (essentials)

- `TopUp`. Id, wallet id, requested amount, currency, status (Pending,
  Authorised, Captured, Failed, Refunded), created and updated
  timestamps, IdempotencyKey.
- `PaymentAttempt`. Id, top-up id, gateway id, status, raw response
  snapshot, timestamps.
- `WebhookEvent`. Id, gateway event id, type, payload, received at,
  processing status. Unique index on gateway event id for dedupe.
- `WalletLedger`. Append-only credits and debits keyed by top-up id.

## Idempotency

Two places matter, and they are not the same.

Outbound requests to the gateway carry an Idempotency-Key derived from
`TopUp.Id`. Every retry uses the same key so the gateway returns the
original charge rather than double-charging the card.

Inbound requests from clients (`POST /top-ups`) require an
Idempotency-Key header. We store `(user_id, idempotency_key) -> top_up_id`
for 24 hours so a retried POST returns the same top-up id.

Both are boring to implement and expensive to skip.

## Retry handling

Outbound gateway calls: exponential backoff with jitter, capped at
around 5 attempts. Only retry on transient signals (5xx, timeouts, the
gateway's documented retryable error codes). Never retry on 4xx
(declined, invalid card). Those are terminal from our side.

Webhook handlers: if processing fails, return 5xx so the gateway
redelivers. Store the event first, process second, so we can replay
from our own storage if the gateway stops retrying.

Never retry inside the HTTP request thread. Push failed work onto a
durable queue (SQS, Service Bus) and let workers process it.

## Webhooks

The endpoint is public but every request is validated using the
gateway's signing secret before we touch the payload. Invalid
signature is dropped.

Dedupe on the gateway event id. If we have seen it, ack with 200 and
move on. Webhooks are at-least-once.

The handler is intentionally thin. Verify signature, persist raw
event, enqueue for processing, ack. Processing failures do not drop
events.

Ordering must be handled. The gateway may deliver `charge.succeeded`
before `charge.authorised`. The `TopUp` state machine must accept
idempotent transitions, so "already at this state" is a no-op.

## Payment failures

- Card declined or insufficient funds. Mark `TopUp.Failed`, surface the
  decline reason to the client, do not retry automatically.
- Gateway 5xx or timeout on capture. Mark as Pending, kick off retry
  worker. Never credit the wallet until we see an explicit success
  signal (webhook or synchronous response).
- 3-D Secure challenge. Treat as PendingCustomerAction, return the
  redirect URL to the client, wait for the follow-up webhook.

## Reconciliation

Nightly job:

1. Pull the gateway's settlement report for yesterday (CSV or the
   list-charges API).
2. For each settled charge, look up our `PaymentAttempt` by gateway
   id.
3. Compare three cases:
   - Match. Settled amount equals expected. No action.
   - We are missing it. Gateway says settled, we have no record.
     Create the top-up and wallet credit, then alert. This means we
     lost an event.
   - Amount mismatch. Quarantine the top-up, page an operator.
4. Store the recon result per day so drift is visible over time.

Reconciliation is the safety net for webhooks. Assume webhooks will
occasionally fail to arrive and the recon job will always catch up.

## Observability

- Metrics. Top-up initiated count, success rate, decline rate by
  reason, webhook lag (received_at minus event.created_at), retry
  counts, recon mismatches per day. Tagged by gateway and card scheme
  so provider-side issues are visible.
- Structured logs with correlation ids. `top_up_id` and
  `gateway_charge_id` on every log line for that flow.
- Distributed tracing across API, outbound gateway call and webhook
  handler. Same trace id, three spans.
- Alerts on: decline rate spikes, webhook delivery lag over 5 minutes,
  recon job failures, any unexplained amount mismatch.

## Security

Card data never touches our servers. Gateway-hosted fields or the
gateway SDK on the client keeps PCI scope at SAQ-A.

Webhook signing secret and API keys live in a secret store, rotated
on schedule, with different keys per environment.

Every top-up request is authenticated to a user and wallet. Wallet
ownership is checked server-side, never trusted from the client.

## Trade-offs and open questions

Provider abstraction depth. Wrapping the gateway behind an internal
`IPaymentGateway` interface makes swapping providers easier but tends
to reduce to the lowest common denominator. I would expose provider
specific fields where they matter (3DS challenge urls for example)
rather than force an abstraction.

Sync vs async top-ups. Small amounts feel best when the client sees a
synchronous result. Larger flows (SEPA, ACH) are inherently async and
need the pending then succeeded webhook flow anyway. The state machine
should fit both.

Refunds and chargebacks. Same idempotent, webhook and recon pattern,
just as debits. Not covered in detail here.
