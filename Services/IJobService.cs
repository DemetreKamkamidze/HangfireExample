namespace HangfireExample.Services
{
    public interface IJobService
    {
        Task RollbackHold(long holdId);
    }
}