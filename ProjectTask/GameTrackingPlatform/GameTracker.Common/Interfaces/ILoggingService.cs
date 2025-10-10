using GameTracker.Common.DTOs;

namespace GameTracker.Common.Interfaces
{
    public interface ILoggingService
    {
        Task LogInfoAsync(string message);
        Task LogWarningAsync(string message);
        Task LogErrorAsync(string message);
        Task<List<LogDto>> GetLastNLogsAsync(int count);
        Task<int> GetLogCountAsync();
    }
}
