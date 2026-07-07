using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SchoolIntegration.Application.Imports;
using SchoolIntegration.Application.Interfaces;
using SchoolIntegration.Application.Repositories;
using SchoolIntegration.Domain.Enums;
using SchoolIntegration.Domain.Events;
using SchoolIntegration.Domain.Models;

namespace SchoolIntegration.Application.Services
{
    public class StudentImportService : Service<Student>
    {
        private readonly IRepository<Import> _importRepository;
        private readonly IEventPublisher _eventPublisher;
        private readonly IClock _clock;
        private readonly ILogger<StudentImportService> _logger;

        public StudentImportService(
            IRepository<Student> studentRepository,
            IRepository<Import> importRepository,
            IEventPublisher eventPublisher,
            IClock clock,
            ILogger<StudentImportService> logger)
            : base(studentRepository)
        {
            _importRepository = importRepository;
            _eventPublisher = eventPublisher;
            _clock = clock;
            _logger = logger;
        }

        public async Task<Import> ImportAsync(StudentImportRequest request)
        {
            Contract.Requires(request != null);

            if (string.IsNullOrWhiteSpace(request.SchoolId))
            {
                throw new ArgumentException("SchoolId is required.", nameof(request));
            }

            var receivedAt = _clock.UtcNow;
            var incoming = request.Students ?? Enumerable.Empty<StudentImportItem>();

            var deduped = incoming
                .Where(x => !string.IsNullOrWhiteSpace(x.ExternalId))
                .GroupBy(x => x.ExternalId, StringComparer.Ordinal)
                .Select(g => g.Last())
                .ToList();

            var import = new Import
            {
                Id = Guid.NewGuid(),
                SchoolId = request.SchoolId,
                ReceivedAt = receivedAt,
                TotalRecords = deduped.Count,
                Status = ImportStatus.Pending
            };

            await _importRepository.CreateAsync(import, autoSaveAll: false).ConfigureAwait(false);

            var externalIds = deduped.Select(x => x.ExternalId).ToList();
            var existingStudents = deduped.Count == 0
                ? new List<Student>()
                : (await _repository.FindByAsync(x => x.SchoolId == request.SchoolId && externalIds.Contains(x.ExternalId)).ConfigureAwait(false)).ToList();

            var existingByExternalId = existingStudents.ToDictionary(x => x.ExternalId, StringComparer.Ordinal);

            var success = 0;
            var failed = 0;

            foreach (var item in deduped)
            {
                try
                {
                    Validate(item);

                    if (existingByExternalId.TryGetValue(item.ExternalId, out var current))
                    {
                        current.FirstName = item.FirstName;
                        current.LastName = item.LastName;
                        current.YearLevel = item.YearLevel;
                        current.Status = item.Status;
                        current.UpdatedAt = receivedAt;
                    }
                    else
                    {
                        var student = new Student
                        {
                            Id = Guid.NewGuid(),
                            SchoolId = request.SchoolId,
                            ExternalId = item.ExternalId,
                            FirstName = item.FirstName,
                            LastName = item.LastName,
                            YearLevel = item.YearLevel,
                            Status = item.Status,
                            CreatedAt = receivedAt,
                            UpdatedAt = receivedAt
                        };

                        await _repository.CreateAsync(student, autoSaveAll: false).ConfigureAwait(false);
                    }

                    success++;
                }
                catch (Exception ex)
                {
                    failed++;
                    _logger.LogWarning(ex,
                        "Failed to import student ExternalId={ExternalId} in ImportId={ImportId}",
                        item.ExternalId, import.Id);
                }
            }

            import.SuccessfulRecords = success;
            import.FailedRecords = failed;
            import.Status = ResolveStatus(success, failed);

            var saveResult = await _repository.SaveAllAsync().ConfigureAwait(false);
            if (!saveResult.IsSuccessful)
            {
                _logger.LogError("Failed to persist import {ImportId}: {Message}", import.Id, saveResult.Message);
            }

            var completedEvent = new StudentImportCompleted
            {
                ImportId = import.Id,
                SchoolId = import.SchoolId,
                Total = import.TotalRecords,
                Successful = import.SuccessfulRecords,
                Failed = import.FailedRecords,
                Status = import.Status,
                CompletedAt = _clock.UtcNow
            };

            await _eventPublisher.PublishAsync(completedEvent).ConfigureAwait(false);

            _logger.LogInformation(
                "Import {ImportId} completed for school {SchoolId}: total={Total} success={Success} failed={Failed} status={Status}",
                import.Id, import.SchoolId, import.TotalRecords, import.SuccessfulRecords, import.FailedRecords, import.Status);

            return import;
        }

        private static void Validate(StudentImportItem item)
        {
            if (string.IsNullOrWhiteSpace(item.FirstName))
            {
                throw new ArgumentException("FirstName is required.");
            }

            if (string.IsNullOrWhiteSpace(item.LastName))
            {
                throw new ArgumentException("LastName is required.");
            }

            if (item.YearLevel < 0 || item.YearLevel > 13)
            {
                throw new ArgumentOutOfRangeException(nameof(item.YearLevel), item.YearLevel, "YearLevel must be 0..13.");
            }
        }

        private static ImportStatus ResolveStatus(int success, int failed)
        {
            if (success == 0 && failed > 0)
            {
                return ImportStatus.Failed;
            }

            if (failed > 0)
            {
                return ImportStatus.CompletedWithErrors;
            }

            return ImportStatus.Completed;
        }
    }
}
