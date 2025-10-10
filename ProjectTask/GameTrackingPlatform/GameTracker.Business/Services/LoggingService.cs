using Microsoft.EntityFrameworkCore;
using GameTracker.Common.Interfaces;
using GameTracker.DataAccess.Models;
using GameTracker.DataAccess.Data;
using GameTracker.Common.DTOs;


namespace GameTracker.Business.Services
{
    public class LoggingService : ILoggingService
    {
        private readonly GamePlatformContext _context;

        public LoggingService(GamePlatformContext context)
        {
            _context = context;
        }

        public async Task LogInfoAsync(string message)
        {
            await LogAsync("INFO", message);
        }

        public async Task LogWarningAsync(string message)
        {
            await LogAsync("WARNING", message);
        }

        public async Task LogErrorAsync(string message)
        {
            await LogAsync("ERROR", message);
        }

        private async Task LogAsync(string level, string message)
        {
            try
            {
                var log = new AppLog
                {
                    Level = level,
                    Message = message,
                    Timestamp = DateTime.Now
                };

                _context.AppLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {

            }
        }

        public async Task<List<LogDto>> GetLastNLogsAsync(int count)
        {
            return await _context.AppLogs
                .OrderByDescending(l => l.Timestamp)
                .Take(count)
                .Select(l => new LogDto
                {
                    Id = l.Id,
                    Timestamp = l.Timestamp,
                    Level = l.Level,
                    Message = l.Message
                })
                .ToListAsync();
        }

        public async Task<int> GetLogCountAsync()
        {
            return await _context.AppLogs.CountAsync();
        }
    }
}
