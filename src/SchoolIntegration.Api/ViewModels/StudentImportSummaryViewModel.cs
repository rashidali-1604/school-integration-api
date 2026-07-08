using System;
using System.Diagnostics.Contracts;
using SchoolIntegration.Domain.Entities;
using SchoolIntegration.Domain.Enums;

namespace SchoolIntegration.Api.ViewModels
{
    public class StudentImportSummaryViewModel
    {
        public StudentImportSummaryViewModel()
        {
        }

        public StudentImportSummaryViewModel(Import entity)
        {
            Contract.Requires(entity != null);

            ImportId = entity.Id;
            Total = entity.TotalRecords;
            Success = entity.SuccessfulRecords;
            Failed = entity.FailedRecords;
            Status = entity.Status;
        }

        public Guid ImportId { get; set; }
        public int Total { get; set; }
        public int Success { get; set; }
        public int Failed { get; set; }
        public ImportStatus Status { get; set; }
    }
}
