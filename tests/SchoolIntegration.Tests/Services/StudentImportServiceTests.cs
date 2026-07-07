using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using SchoolIntegration.Application.Imports;
using SchoolIntegration.Application.Interfaces;
using SchoolIntegration.Application.Services;
using SchoolIntegration.Domain.Enums;
using SchoolIntegration.Domain.Models;
using SchoolIntegration.Infrastructure.Context;
using SchoolIntegration.Infrastructure.Repositories;
using Xunit;

namespace SchoolIntegration.Tests.Services
{
    public class StudentImportServiceTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly AppDbContext _context;
        private readonly StudentImportService _service;
        private readonly FixedClock _clock;

        public StudentImportServiceTests()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new AppDbContext(options);
            _context.Database.EnsureCreated();

            var studentRepository = new Repository<Student>(_context);
            var importRepository = new Repository<Import>(_context);
            _clock = new FixedClock(new DateTimeOffset(2026, 07, 07, 10, 0, 0, TimeSpan.Zero));

            _service = new StudentImportService(
                studentRepository,
                importRepository,
                new NoOpEventPublisher(),
                _clock,
                NullLogger<StudentImportService>.Instance);
        }

        public void Dispose()
        {
            _context.Dispose();
            _connection.Dispose();
        }

        [Fact]
        public async Task Import_creates_students_when_none_exist()
        {
            var request = new StudentImportRequest
            {
                SchoolId = "school-a",
                Students = new List<StudentImportItem>
                {
                    new StudentImportItem { ExternalId = "S-1", FirstName = "Ada",  LastName = "Lovelace", YearLevel = 10, Status = StudentStatus.Active },
                    new StudentImportItem { ExternalId = "S-2", FirstName = "Alan", LastName = "Turing",   YearLevel = 11, Status = StudentStatus.Active }
                }
            };

            var import = await _service.ImportAsync(request);

            import.TotalRecords.Should().Be(2);
            import.SuccessfulRecords.Should().Be(2);
            import.FailedRecords.Should().Be(0);
            import.Status.Should().Be(ImportStatus.Completed);

            var stored = await _context.Students.ToListAsync();
            stored.Should().HaveCount(2);
        }

        [Fact]
        public async Task Import_updates_existing_student_matched_by_school_and_external_id()
        {
            _context.Students.Add(new Student
            {
                Id = Guid.NewGuid(),
                SchoolId = "school-a",
                ExternalId = "S-1",
                FirstName = "Ada",
                LastName = "Lovelace",
                YearLevel = 10,
                Status = StudentStatus.Active,
                CreatedAt = _clock.UtcNow.AddDays(-1),
                UpdatedAt = _clock.UtcNow.AddDays(-1)
            });
            await _context.SaveChangesAsync();

            var request = new StudentImportRequest
            {
                SchoolId = "school-a",
                Students = new List<StudentImportItem>
                {
                    new StudentImportItem { ExternalId = "S-1", FirstName = "Ada", LastName = "Byron", YearLevel = 11, Status = StudentStatus.Inactive }
                }
            };

            var import = await _service.ImportAsync(request);

            import.SuccessfulRecords.Should().Be(1);

            var students = await _context.Students.ToListAsync();
            students.Should().ContainSingle();
            students[0].LastName.Should().Be("Byron");
            students[0].YearLevel.Should().Be(11);
            students[0].Status.Should().Be(StudentStatus.Inactive);
        }

        [Fact]
        public async Task Import_dedupes_within_the_same_batch_keeping_last_occurrence()
        {
            var request = new StudentImportRequest
            {
                SchoolId = "school-a",
                Students = new List<StudentImportItem>
                {
                    new StudentImportItem { ExternalId = "S-1", FirstName = "Ada", LastName = "Lovelace", YearLevel = 10, Status = StudentStatus.Active },
                    new StudentImportItem { ExternalId = "S-1", FirstName = "Ada", LastName = "Byron",    YearLevel = 11, Status = StudentStatus.Active }
                }
            };

            var import = await _service.ImportAsync(request);

            import.TotalRecords.Should().Be(1);
            import.SuccessfulRecords.Should().Be(1);

            var students = await _context.Students.ToListAsync();
            students.Should().ContainSingle();
            students[0].LastName.Should().Be("Byron");
        }

        [Fact]
        public async Task Import_continues_on_per_record_failure_and_reports_counts()
        {
            var request = new StudentImportRequest
            {
                SchoolId = "school-a",
                Students = new List<StudentImportItem>
                {
                    new StudentImportItem { ExternalId = "S-1", FirstName = "Ada",   LastName = "Lovelace", YearLevel = 10, Status = StudentStatus.Active },
                    new StudentImportItem { ExternalId = "S-2", FirstName = "",      LastName = "Turing",    YearLevel = 9,  Status = StudentStatus.Active },
                    new StudentImportItem { ExternalId = "S-3", FirstName = "Grace", LastName = "Hopper",   YearLevel = 12, Status = StudentStatus.Active }
                }
            };

            var import = await _service.ImportAsync(request);

            import.TotalRecords.Should().Be(3);
            import.SuccessfulRecords.Should().Be(2);
            import.FailedRecords.Should().Be(1);
            import.Status.Should().Be(ImportStatus.CompletedWithErrors);

            var stored = await _context.Students.Select(x => x.ExternalId).ToListAsync();
            stored.Should().BeEquivalentTo(new[] { "S-1", "S-3" });
        }

        private class FixedClock : IClock
        {
            public FixedClock(DateTimeOffset now)
            {
                UtcNow = now;
            }

            public DateTimeOffset UtcNow { get; }
        }

        private class NoOpEventPublisher : IEventPublisher
        {
            public Task PublishAsync<TEvent>(TEvent @event) where TEvent : class
            {
                return Task.CompletedTask;
            }
        }
    }
}
