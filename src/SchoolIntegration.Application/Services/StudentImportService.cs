using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SchoolIntegration.Application.Imports;
using SchoolIntegration.Application.IntegrationEvents;
using SchoolIntegration.Application.Interfaces;
using SchoolIntegration.Application.Repositories;
using SchoolIntegration.Domain.Entities;

namespace SchoolIntegration.Application.Services
{
    public class StudentImportService : Service<Student>, IStudentImportService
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

        public async Task<Import> ImportAsync(StudentImportRequest request, CancellationToken cancellationToken)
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

            var import = Import.Start(request.SchoolId, deduped.Count, receivedAt);
            await _importRepository.CreateAsync(import, autoSaveAll: false, cancellationToken);

            var externalIds = deduped.Select(x => x.ExternalId).ToList();
            var existingStudents = deduped.Count == 0
                ? new List<Student>()
                : (await _repository.FindByAsync(
                    x => x.SchoolId == request.SchoolId && externalIds.Contains(x.ExternalId),
                    cancellationToken)).ToList();

            var existingByExternalId = existingStudents.ToDictionary(x => x.ExternalId, StringComparer.Ordinal);

            var success = 0;
            var failed = 0;

            foreach (var item in deduped)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    Validate(item);

                    if (existingByExternalId.TryGetValue(item.ExternalId, out var current))
                    {
                        current.UpdateDetails(item.FirstName, item.LastName, item.YearLevel, item.Status, receivedAt);
                    }
                    else
                    {
                        var student = Student.Create(
                            request.SchoolId,
                            item.ExternalId,
                            item.FirstName,
                            item.LastName,
                            item.YearLevel,
                            item.Status,
                            receivedAt);

                        await _repository.CreateAsync(student, autoSaveAll: false, cancellationToken);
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

            import.Complete(success, failed);

            var saveResult = await _repository.SaveAllAsync(cancellationToken);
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

            await _eventPublisher.PublishAsync(completedEvent, cancellationToken);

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
    }
}
