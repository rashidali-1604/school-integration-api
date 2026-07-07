using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using SchoolIntegration.Api.Contracts;
using SchoolIntegration.Domain.Imports;
using SchoolIntegration.Domain.Students;

namespace SchoolIntegration.Tests.Api;

public class StudentImportsEndpointTests : IClassFixture<StudentImportsApiFactory>
{
    private readonly HttpClient _client;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public StudentImportsEndpointTests(StudentImportsApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_returns_summary_with_upsert_and_dedupe_behaviour()
    {
        var payload = new ImportStudentsRequest
        {
            SchoolId = "school-a",
            Students = new()
            {
                new StudentPayload { ExternalId = "S-1", FirstName = "Ada",   LastName = "Lovelace", YearLevel = 10, Status = StudentStatus.Active },
                new StudentPayload { ExternalId = "S-2", FirstName = "Alan",  LastName = "Turing",   YearLevel = 11, Status = StudentStatus.Active },
                new StudentPayload { ExternalId = "S-1", FirstName = "Ada",   LastName = "Byron",    YearLevel = 10, Status = StudentStatus.Active }
            }
        };

        var response = await _client.PostAsJsonAsync("/student-imports", payload, JsonOptions);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<ImportSummaryResponse>(JsonOptions);
        body.Should().NotBeNull();
        body!.Total.Should().Be(2);
        body.Success.Should().Be(2);
        body.Failed.Should().Be(0);
        body.Status.Should().Be(ImportStatus.Completed);
    }

    [Fact]
    public async Task Second_call_with_same_external_id_updates_instead_of_duplicating()
    {
        var first = new ImportStudentsRequest
        {
            SchoolId = "school-b",
            Students = new()
            {
                new StudentPayload { ExternalId = "X-1", FirstName = "Foo", LastName = "Bar", YearLevel = 5, Status = StudentStatus.Active }
            }
        };

        (await _client.PostAsJsonAsync("/student-imports", first, JsonOptions))
            .EnsureSuccessStatusCode();

        var second = new ImportStudentsRequest
        {
            SchoolId = "school-b",
            Students = new()
            {
                new StudentPayload { ExternalId = "X-1", FirstName = "Foo", LastName = "Baz", YearLevel = 6, Status = StudentStatus.Inactive }
            }
        };

        var response = await _client.PostAsJsonAsync("/student-imports", second, JsonOptions);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<ImportSummaryResponse>(JsonOptions);
        body!.Success.Should().Be(1);
        body.Failed.Should().Be(0);
    }
}
