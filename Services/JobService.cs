using Hangfire;
using Microsoft.Data.SqlClient;

namespace HangfireExample.Services
{
    public class JobService : IJobService
    {
        private readonly ILogger<JobService> _logger;
        private readonly IConfiguration _configuration;

        public JobService(ILogger<JobService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        [Queue("default")]
        public async Task SendWelcomeEmail(string email)
        {
            _logger.LogInformation("Starting welcome email job for {Email}", email);

            try
            {
                // Simulate email sending
                await Task.Delay(2000);

                _logger.LogInformation("Welcome email sent successfully to {Email}", email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send welcome email to {Email}", email);
                throw;
            }
        }

        [Queue("critical")]
        public async Task ProcessPayment(int orderId)
        {
            _logger.LogInformation("Starting payment processing for order {OrderId}", orderId);

            try
            {
                // Simulate payment processing
                await Task.Delay(3000);

                _logger.LogInformation("Payment processed successfully for order {OrderId}", orderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process payment for order {OrderId}", orderId);
                throw;
            }
        }

        [Queue("background")]
        public async Task SendNewsletter()
        {
            _logger.LogInformation("Starting newsletter job");

            try
            {
                // Simulate newsletter sending
                await Task.Delay(5000);

                _logger.LogInformation("Newsletter sent to all subscribers");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send newsletter");
                throw;
            }
        }

        [Queue("background")]
        public async Task CleanupTempFiles()
        {
            _logger.LogInformation("Starting cleanup of temporary files");

            try
            {
                // Simulate file cleanup
                await Task.Delay(1000);

                _logger.LogInformation("Temporary files cleanup completed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to cleanup temporary files");
                throw;
            }
        }

        [Queue("background")]
        public async Task GenerateReport(string reportType)
        {
            _logger.LogInformation("Starting generation of {ReportType} report", reportType);

            try
            {
                // Simulate report generation
                await Task.Delay(10000);

                _logger.LogInformation("{ReportType} report generated successfully", reportType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate {ReportType} report", reportType);
                throw;
            }
        }

        [Queue("background")]
        public async Task SendBulkEmails(List<string> emails)
        {
            _logger.LogInformation("Starting bulk email job for {Count} emails", emails.Count);

            try
            {
                foreach (var email in emails)
                {
                    // Simulate individual email sending
                    await Task.Delay(500);
                    _logger.LogDebug("Email sent to {Email}", email);
                }

                _logger.LogInformation("Bulk email job completed for {Count} emails", emails.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send bulk emails");
                throw;
            }
        }

        [Queue("background")]
        public async Task ProcessDataImport(string filePath)
        {
            _logger.LogInformation("Starting data import from {FilePath}", filePath);

            try
            {
                // Simulate data import processing
                await Task.Delay(15000);

                _logger.LogInformation("Data import completed from {FilePath}", filePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to import data from {FilePath}", filePath);
                throw;
            }
        }

        [Queue("background")]
        public async Task GenerateMonthlyReport(int month, int year)
        {
            _logger.LogInformation("Starting monthly report generation for {Month}/{Year}", month, year);

            try
            {
                // Simulate monthly report generation
                await Task.Delay(20000);

                _logger.LogInformation("Monthly report generated successfully for {Month}/{Year}", month, year);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate monthly report for {Month}/{Year}", month, year);
                throw;
            }
        }

        [Queue("critical")]
        public async Task BackupDatabase()
        {
            _logger.LogInformation("Starting database backup");

            try
            {
                // Simulate database backup
                await Task.Delay(30000);

                _logger.LogInformation("Database backup completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to backup database");
                throw;
            }
        }

        [Queue("critical")]
        public async Task RollbackHold(long holdId)
        {
            _logger.LogInformation($"Calling rollback_hold procedure for Hold_id={holdId}");
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("rollback_hold", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@hold_id", holdId);
                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
                _logger.LogInformation($"rollback_hold procedure executed for Hold_id={holdId}");
            }
        }
    }
}