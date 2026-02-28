using Hangfire;
using HangfireExample.Models;
using HangfireExample.Services;
using Microsoft.AspNetCore.Mvc;

namespace HangfireExample.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobController : ControllerBase
    {
        private readonly IJobService _jobService;
        private readonly ILogger<JobController> _logger;

        public JobController(IJobService jobService, ILogger<JobController> logger)
        {
            _jobService = jobService;
            _logger = logger;
        }

        [HttpPost("rollback-hold")]
        public IActionResult RunRollbackHold([FromQuery] long holdId)
        {
            try
            {
                var jobId = BackgroundJob.Enqueue(() => _jobService.RollbackHold(holdId));
                return Ok(new { JobId = jobId, Message = $"rollback_hold job enqueued for Hold_id={holdId}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to enqueue rollback_hold job");
                return BadRequest(new { Error = "Failed to enqueue job" });
            }
        }

        /// <summary>
        /// Enqueue a fire-and-forget job to run rollback_hold for the given holdId.
        /// </summary>
        [HttpPost("rollback-hold/enqueue")]
        public IActionResult EnqueueRollbackHold([FromQuery] long holdId)
        {
            var jobId = BackgroundJob.Enqueue(() => _jobService.RollbackHold(holdId));
            return Ok(new { JobId = jobId, Message = $"rollback_hold fire-and-forget job enqueued for Hold_id={holdId}" });
        }

        /// <summary>
        /// Schedule a delayed job to run rollback_hold for the given holdId after a delay (in seconds).
        /// </summary>
        [HttpPost("rollback-hold/delayed")]
        public IActionResult ScheduleDelayedRollbackHold([FromQuery] long holdId, [FromQuery] int delaySeconds)
        {
            var jobId = BackgroundJob.Schedule(() => _jobService.RollbackHold(holdId), TimeSpan.FromSeconds(delaySeconds));
            return Ok(new { JobId = jobId, Message = $"rollback_hold delayed job scheduled for Hold_id={holdId} after {delaySeconds} seconds" });
        }

        /// <summary>
        /// Schedule or update a recurring job to run rollback_hold for the given holdId with a CRON expression.
        /// </summary>
        [HttpPost("rollback-hold/recurring")]
        public IActionResult ScheduleRecurringRollbackHold([FromQuery] long holdId, [FromQuery] string cron, [FromQuery] string jobId = "rollback-hold-recurring")
        {
            RecurringJob.AddOrUpdate(jobId, () => _jobService.RollbackHold(holdId), cron);
            return Ok(new { JobId = jobId, Message = $"rollback_hold recurring job scheduled for Hold_id={holdId} with CRON={cron}" });
        }

        /// <summary>
        /// Enqueue a continuation job to run rollback_hold for the given holdId after a parent job completes.
        /// </summary>
        [HttpPost("rollback-hold/continuation")]
        public IActionResult EnqueueContinuationRollbackHold([FromQuery] string parentJobId, [FromQuery] long holdId)
        {
            var jobId = BackgroundJob.ContinueJobWith(parentJobId, () => _jobService.RollbackHold(holdId));
            return Ok(new { JobId = jobId, Message = $"rollback_hold continuation job enqueued for Hold_id={holdId} after parent job {parentJobId}" });
        }

        [HttpGet("status/{jobId}")]
        public IActionResult GetJobStatus(string jobId)
        {
            try
            {
                var jobDetails = JobStorage.Current.GetMonitoringApi().JobDetails(jobId);
                if (jobDetails == null)
                    return NotFound(new { JobId = jobId, Message = "Job not found" });

                // Return only safe, serializable properties
                var result = new
                {
                    JobId = jobId,
                    CreatedAt = jobDetails.CreatedAt,
                    State = jobDetails.History?.FirstOrDefault()?.StateName,
                    History = jobDetails.History?.Select(h => new {
                        h.StateName,
                        h.CreatedAt,
                        h.Reason
                    }),
                    Parameters = jobDetails.Properties
                };
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get job status");
                return BadRequest(new { Error = "Failed to get job status" });
            }
        }
    }
}