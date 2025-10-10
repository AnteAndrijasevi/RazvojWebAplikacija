using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GameTracker.DataAccess.Data;
using GameTracker.Common.Interfaces;
using GameTracker.Common.DTOs;
using GameTracker.DataAccess.Models;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class LogsController : ControllerBase
    {
        private readonly ILoggingService _loggingService;

        public LogsController(ILoggingService loggingService)
        {
            _loggingService = loggingService;
        }


        [HttpGet("get/{count}")]
        public async Task<ActionResult<IEnumerable<LogDto>>> GetLastLogs(int count)
        {
            try
            {
                if (count < 1)
                {
                    return BadRequest("Count mora biti veći od 0.");
                }

                if (count > 1000)
                {
                    count = 1000; 
                }

                var logs = await _loggingService.GetLastNLogsAsync(count);

                return Ok(logs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Došlo je do greške prilikom dohvaćanja logova: {ex.Message}");
            }
        }

        [HttpGet("count")]
        public async Task<ActionResult<int>> GetLogCount()
        {
            try
            {
                var count = await _loggingService.GetLogCountAsync();
                return Ok(count);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Došlo je do greške prilikom dohvaćanja broja logova: {ex.Message}");
            }
        }

   
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LogDto>>> GetAllLogs()
        {
            try
            {
                var logs = await _loggingService.GetLastNLogsAsync(int.MaxValue);
                return Ok(logs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Došlo je do greške prilikom dohvaćanja svih logova: {ex.Message}");
            }
        }
    }
}