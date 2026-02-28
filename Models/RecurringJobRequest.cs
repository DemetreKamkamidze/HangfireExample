using System.ComponentModel.DataAnnotations;

namespace HangfireExample.Models
{
    public class RecurringJobRequest
    {
        [Required]
        public string JobId { get; set; } = string.Empty;

        [Required]
        public string ReportType { get; set; } = string.Empty;

        [Required]
        public string CronExpression { get; set; } = string.Empty;
    }

    public class BulkEmailRequest
    {
        [Required]
        public List<string> Emails { get; set; } = new();
    }

    public class DataImportRequest
    {
        [Required]
        public string FilePath { get; set; } = string.Empty;
    }

    public class MonthlyReportRequest
    {
        [Required]
        [Range(1, 12)]
        public int Month { get; set; }

        [Required]
        [Range(2020, 2030)]
        public int Year { get; set; }
    }

    public class JobResponse
    {
        public string JobId { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}