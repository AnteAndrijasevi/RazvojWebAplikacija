using Microsoft.AspNetCore.Mvc;
using GameTracker.Business.Interfaces;
using GameTracker.Common.Interfaces;
using GameTracker.Common.DTOs;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameTypeController : ControllerBase
    {
        private readonly IGameTypeService _gameTypeService;
        private readonly ILoggingService _loggingService;

        public GameTypeController(
            IGameTypeService gameTypeService,
            ILoggingService loggingService)
        {
            _gameTypeService = gameTypeService;
            _loggingService = loggingService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<GameTypeDto>>> GetGameTypes()
        {
            try
            {
                var gameTypes = await _gameTypeService.GetAllGameTypesAsync();
                await _loggingService.LogInfoAsync($"Dohvaćeno je {gameTypes.Count()} tipova igara preko API-ja.");
                return Ok(gameTypes);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"API: Greška pri dohvaćanju tipova igara: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom dohvaćanja tipova igara.");
            }
        }

  
        [HttpGet("{id}")]
        public async Task<ActionResult<GameTypeDto>> GetGameType(int id)
        {
            try
            {
                var gameType = await _gameTypeService.GetGameTypeByIdAsync(id);

                if (gameType == null)
                {
                    await _loggingService.LogWarningAsync($"API: Tip igre s id={id} nije pronađen.");
                    return NotFound($"Tip igre s id={id} nije pronađen.");
                }

                return Ok(gameType);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"API: Greška pri dohvaćanju tipa igre s id={id}: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom dohvaćanja tipa igre.");
            }
        }

   
        [HttpPost]
        public async Task<ActionResult<GameTypeDto>> CreateGameType(GameTypeCreateDto gameTypeCreateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdGameType = await _gameTypeService.CreateGameTypeAsync(gameTypeCreateDto);
                
                await _loggingService.LogInfoAsync($"API: Kreiran tip igre: {createdGameType.Name}");
                return CreatedAtAction(nameof(GetGameType), new { id = createdGameType.Id }, createdGameType);
            }
            catch (InvalidOperationException ex)
            {
                await _loggingService.LogWarningAsync($"API: Business logic greška pri kreiranju tipa igre: {ex.Message}");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"API: Greška pri kreiranju tipa igre: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom kreiranja tipa igre.");
            }
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGameType(int id, GameTypeUpdateDto gameTypeUpdateDto)
        {
            try
            {
                if (id != gameTypeUpdateDto.Id)
                {
                    return BadRequest("Id u URL-u ne odgovara id-u u tijelu zahtjeva.");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var success = await _gameTypeService.UpdateGameTypeAsync(gameTypeUpdateDto);
                
                if (!success)
                {
                    return NotFound($"Tip igre s id={id} nije pronađen.");
                }

                await _loggingService.LogInfoAsync($"API: Ažuriran tip igre s id={id}");
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                await _loggingService.LogWarningAsync($"API: Business logic greška pri ažuriranju tipa igre: {ex.Message}");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"API: Greška pri ažuriranju tipa igre: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom ažuriranja tipa igre.");
            }
        }

   
        [HttpDelete("{id}")]
        public async Task<ActionResult<DeleteResponseDto>> DeleteGameType(int id, bool force = false)
        {
            try
            {
                var result = await _gameTypeService.DeleteGameTypeAsync(id, force);

                if (!result.Success)
                {
                    if (result.AffectedCount > 0)
                    {
                        return BadRequest(result);
                    }
                    else
                    {
                        return NotFound(result);
                    }
                }

                await _loggingService.LogInfoAsync($"API: {result.Message}");
                return Ok(result);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"API: Greška pri brisanju tipa igre s id={id}: {ex.Message}");
                return StatusCode(500, new DeleteResponseDto
                {
                    Success = false,
                    Message = $"Došlo je do greške prilikom brisanja tipa igre: {ex.Message}",
                    AffectedCount = 0,
                    AffectedItems = new List<string>()
                });
            }
        }


        [HttpGet("exists/{name}")]
        public async Task<ActionResult<bool>> CheckGameTypeNameExists(string name)
        {
            try
            {
                var exists = await _gameTypeService.GameTypeNameExistsAsync(name);
                return Ok(new { exists = exists, name = name });
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"API: Greška pri provjeri postojanja naziva GameType: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom provjere naziva.");
            }
        }
    }
}