using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GameTracker.DataAccess.Data;
using GameTracker.Common.Interfaces;
using GameTracker.Common.DTOs;
using GameTracker.DataAccess.Models;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController : ControllerBase
    {
        private readonly GamePlatformContext _context;
        private readonly ILoggingService _loggingService;

        public GameController(GamePlatformContext context, ILoggingService loggingService)
        {
            _context = context;
            _loggingService = loggingService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GameDto>>> GetGames()
        {
            try
            {
                var games = await _context.Games
                    .Include(g => g.GameType)
                    .Include(g => g.Genres) 
                    .Select(g => new GameDto
                    {
                        Id = g.Id,
                        Name = g.Name,
                        Description = g.Description,
                
                        ReleaseDate = g.ReleaseDate,
                        Publisher = g.Publisher,
                        GameTypeId = g.GameTypeId,
                        GameTypeName = g.GameType.Name,
                        Genres = g.Genres.Select(genre => new GenreDto
                        {
                            Id = genre.Id,
                            Name = genre.Name
                        }).ToList()
                    })
                    .ToListAsync();

                await _loggingService.LogInfoAsync($"Dohvaćeno je {games.Count} igara.");
                return Ok(games);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju igara: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom dohvaćanja igara.");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GameDto>> GetGame(int id)
        {
            try
            {
                var game = await _context.Games
                    .Include(g => g.GameType)
                    .Include(g => g.Genres) 
                    .FirstOrDefaultAsync(g => g.Id == id);

                if (game == null)
                {
                    await _loggingService.LogWarningAsync($"Igra s id={id} nije pronađena.");
                    return NotFound($"Igra s id={id} nije pronađena.");
                }

                var gameDto = new GameDto
                {
                    Id = game.Id,
                    Name = game.Name,
                    Description = game.Description,
                    ReleaseDate = game.ReleaseDate,
                    Publisher = game.Publisher,
                    GameTypeId = game.GameTypeId,
                    GameTypeName = game.GameType.Name,
                    Genres = game.Genres.Select(genre => new GenreDto
                    {
                        Id = genre.Id,
                        Name = genre.Name
                    }).ToList()
                };

                await _loggingService.LogInfoAsync($"Dohvaćena je igra s id={id}: {game.Name}");
                return Ok(gameDto);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju igre s id={id}: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom dohvaćanja igre.");
            }
        }

        [HttpGet("search")]
        public async Task<ActionResult<PagedResult<GameDto>>> SearchGames(
            string? name = null,
            string? description = null,
            int page = 1,
            int count = 10)
        {
            try
            {
                if (page < 1) page = 1;
                if (count < 1) count = 10;
                if (count > 100) count = 100; 

                var query = _context.Games
                    .Include(g => g.GameType)
                    .Include(g => g.Genres) 
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(name))
                {
                    query = query.Where(g => g.Name.Contains(name));
                }

                if (!string.IsNullOrWhiteSpace(description))
                {
                    query = query.Where(g => g.Description != null && g.Description.Contains(description));
                }

                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling((double)totalCount / count);

                var games = await query
                    .OrderBy(g => g.Name)
                    .Skip((page - 1) * count)
                    .Take(count)
                    .Select(g => new GameDto
                    {
                        Id = g.Id,
                        Name = g.Name,
                        Description = g.Description,
                        ReleaseDate = g.ReleaseDate,
                        Publisher = g.Publisher,
                        GameTypeId = g.GameTypeId,
                        GameTypeName = g.GameType.Name,
                        Genres = g.Genres.Select(genre => new GenreDto
                        {
                            Id = genre.Id,
                            Name = genre.Name
                        }).ToList()
                    })
                    .ToListAsync();

                var result = new PagedResult<GameDto>
                {
                    Items = games,
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = count
                };

                await _loggingService.LogInfoAsync(
                    $"Pretraživanje igara - stranica {page}/{totalPages}, pronađeno {totalCount} rezultata. " +
                    $"Parametri: name='{name}', description='{description}'");

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri pretraživanju igara: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom pretraživanja igara.");
            }
        }

        [HttpPost]
        public async Task<ActionResult<GameDto>> CreateGame(GameCreateDto gameCreateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await _loggingService.LogWarningAsync("Neispravni podaci za kreiranje igre.");
                    return BadRequest(ModelState);
                }

                var gameType = await _context.GameTypes.FindAsync(gameCreateDto.GameTypeId);
                if (gameType == null)
                {
                    await _loggingService.LogWarningAsync($"GameType s id={gameCreateDto.GameTypeId} ne postoji.");
                    return BadRequest($"GameType s id={gameCreateDto.GameTypeId} ne postoji.");
                }

                List<Genre> selectedGenres = new List<Genre>();
                if (gameCreateDto.GenreIds.Any())
                {
                    selectedGenres = await _context.Genres
                        .Where(g => gameCreateDto.GenreIds.Contains(g.Id))
                        .ToListAsync();

                    if (selectedGenres.Count != gameCreateDto.GenreIds.Count)
                    {
                        await _loggingService.LogWarningAsync("Neki od navedenih žanrova ne postoje.");
                        return BadRequest("Neki od navedenih žanrova ne postoje.");
                    }
                }

                var game = new Game
                {
                    Name = gameCreateDto.Name,
                    Description = gameCreateDto.Description,
                    ReleaseDate = gameCreateDto.ReleaseDate,
                    Publisher = gameCreateDto.Publisher,
                    GameTypeId = gameCreateDto.GameTypeId
                };

                _context.Games.Add(game);
                await _context.SaveChangesAsync();

                foreach (var genre in selectedGenres)
                {
                    game.Genres.Add(genre);
                }
                await _context.SaveChangesAsync();

                var createdGame = await _context.Games
                    .Include(g => g.GameType)
                    .Include(g => g.Genres)
                    .FirstAsync(g => g.Id == game.Id);

                var gameDto = new GameDto
                {
                    Id = createdGame.Id,
                    Name = createdGame.Name,
                    Description = createdGame.Description,
                    ReleaseDate = createdGame.ReleaseDate,
                    Publisher = createdGame.Publisher,
                    GameTypeId = createdGame.GameTypeId,
                    GameTypeName = createdGame.GameType.Name,
                    Genres = createdGame.Genres.Select(genre => new GenreDto
                    {
                        Id = genre.Id,
                        Name = genre.Name
                    }).ToList()
                };

                await _loggingService.LogInfoAsync($"Igra s id={game.Id} je stvorena: {game.Name}");
                return CreatedAtAction(nameof(GetGame), new { id = game.Id }, gameDto);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri kreiranju igre: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom kreiranja igre.");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGame(int id, GameUpdateDto gameUpdateDto)
        {
            try
            {
                if (id != gameUpdateDto.Id)
                {
                    await _loggingService.LogWarningAsync($"Id u URL-u ({id}) ne odgovara id-u u tijelu zahtjeva ({gameUpdateDto.Id}).");
                    return BadRequest("Id u URL-u ne odgovara id-u u tijelu zahtjeva.");
                }

                if (!ModelState.IsValid)
                {
                    await _loggingService.LogWarningAsync("Neispravni podaci za ažuriranje igre.");
                    return BadRequest(ModelState);
                }

                var game = await _context.Games
                    .Include(g => g.Genres) 
                    .FirstOrDefaultAsync(g => g.Id == id);

                if (game == null)
                {
                    await _loggingService.LogWarningAsync($"Igra s id={id} nije pronađena za ažuriranje.");
                    return NotFound($"Igra s id={id} nije pronađena.");
                }

                var gameType = await _context.GameTypes.FindAsync(gameUpdateDto.GameTypeId);
                if (gameType == null)
                {
                    await _loggingService.LogWarningAsync($"GameType s id={gameUpdateDto.GameTypeId} ne postoji.");
                    return BadRequest($"GameType s id={gameUpdateDto.GameTypeId} ne postoji.");
                }

                game.Name = gameUpdateDto.Name;
                game.Description = gameUpdateDto.Description;
                game.ReleaseDate = gameUpdateDto.ReleaseDate;
                game.Publisher = gameUpdateDto.Publisher;
                game.GameTypeId = gameUpdateDto.GameTypeId;

                game.Genres.Clear();

                if (gameUpdateDto.GenreIds.Any())
                {
                    var selectedGenres = await _context.Genres
                        .Where(g => gameUpdateDto.GenreIds.Contains(g.Id))
                        .ToListAsync();

                    foreach (var genre in selectedGenres)
                    {
                        game.Genres.Add(genre);
                    }
                }

                await _context.SaveChangesAsync();

                await _loggingService.LogInfoAsync($"Igra s id={id} je ažurirana: {game.Name}");
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await GameExists(id))
                {
                    await _loggingService.LogWarningAsync($"Igra s id={id} nije pronađena prilikom ažuriranja.");
                    return NotFound();
                }
                else
                {
                    await _loggingService.LogErrorAsync($"Concurrency greška pri ažuriranju igre s id={id}.");
                    throw;
                }
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri ažuriranju igre s id={id}: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom ažuriranja igre.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGame(int id)
        {
            try
            {
                var game = await _context.Games.FindAsync(id);
                if (game == null)
                {
                    await _loggingService.LogWarningAsync($"Igra s id={id} nije pronađena za brisanje.");
                    return NotFound($"Igra s id={id} nije pronađena.");
                }

                var gameName = game.Name;
                _context.Games.Remove(game);
                await _context.SaveChangesAsync();

                await _loggingService.LogInfoAsync($"Igra s id={id} je obrisana: {gameName}");
                return NoContent();
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri brisanju igre s id={id}: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom brisanja igre.");
            }
        }

        private async Task<bool> GameExists(int id)
        {
            return await _context.Games.AnyAsync(e => e.Id == id);
        }
    }
}