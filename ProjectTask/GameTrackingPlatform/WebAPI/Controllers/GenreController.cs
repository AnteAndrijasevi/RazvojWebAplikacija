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
    public class GenreController : ControllerBase
    {
        private readonly GamePlatformContext _context;
        private readonly ILoggingService _loggingService;

        public GenreController(GamePlatformContext context, ILoggingService loggingService)
        {
            _context = context;
            _loggingService = loggingService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<GenreDto>>> GetGenres()
        {
            try
            {
                var genres = await _context.Genres
                    .Select(g => new GenreDto
                    {
                        Id = g.Id,
                        Name = g.Name,
                        GameCount = g.Games.Count() 
                    })
                    .OrderBy(g => g.Name)
                    .ToListAsync();

                await _loggingService.LogInfoAsync($"Dohvaćeno je {genres.Count} žanrova.");
                return Ok(genres);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju žanrova: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom dohvaćanja žanrova.");
            }
        }

  
        [HttpGet("{id}")]
        public async Task<ActionResult<GenreDto>> GetGenre(int id)
        {
            try
            {
                var genre = await _context.Genres
                    .Select(g => new GenreDto
                    {
                        Id = g.Id,
                        Name = g.Name,
                        GameCount = g.Games.Count() 
                    })
                    .FirstOrDefaultAsync(g => g.Id == id);

                if (genre == null)
                {
                    await _loggingService.LogWarningAsync($"Žanr s id={id} nije pronađen.");
                    return NotFound($"Žanr s id={id} nije pronađen.");
                }

                return Ok(genre);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju žanra s id={id}: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom dohvaćanja žanra.");
            }
        }


        [HttpPost]
        public async Task<ActionResult<GenreDto>> CreateGenre(GenreCreateDto genreCreateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (await _context.Genres.AnyAsync(g => g.Name == genreCreateDto.Name))
                {
                    return BadRequest($"Žanr s nazivom '{genreCreateDto.Name}' već postoji.");
                }

                var genre = new Genre { Name = genreCreateDto.Name };
                _context.Genres.Add(genre);
                await _context.SaveChangesAsync();

                var genreDto = new GenreDto
                {
                    Id = genre.Id,
                    Name = genre.Name,
                    GameCount = 0
                };

                await _loggingService.LogInfoAsync($"Kreiran žanr: {genre.Name}");
                return CreatedAtAction(nameof(GetGenre), new { id = genre.Id }, genreDto);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri kreiranju žanra: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom kreiranja žanra.");
            }
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGenre(int id, GenreUpdateDto genreUpdateDto)
        {
            try
            {
                if (id != genreUpdateDto.Id)
                {
                    return BadRequest("Id u URL-u ne odgovara id-u u tijelu zahtjeva.");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var genre = await _context.Genres.FindAsync(id);
                if (genre == null)
                {
                    return NotFound($"Žanr s id={id} nije pronađen.");
                }

                if (await _context.Genres.AnyAsync(g => g.Name == genreUpdateDto.Name && g.Id != id))
                {
                    return BadRequest($"Žanr s nazivom '{genreUpdateDto.Name}' već postoji.");
                }

                genre.Name = genreUpdateDto.Name;
                await _context.SaveChangesAsync();

                await _loggingService.LogInfoAsync($"Ažuriran žanr s id={id}");
                return NoContent();
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri ažuriranju žanra: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom ažuriranja žanra.");
            }
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<DeleteResponseDto>> DeleteGenre(int id, bool force = false)
        {
            try
            {
                var genre = await _context.Genres
                    .Include(g => g.Games) 
                    .FirstOrDefaultAsync(g => g.Id == id);

                if (genre == null)
                {
                    return NotFound($"Žanr s id={id} nije pronađen.");
                }

                var affectedGames = genre.Games.ToList(); 
                var affectedGameNames = affectedGames.Select(g => g.Name).ToList();

                if (affectedGames.Any() && !force)
                {
                    return BadRequest(new DeleteResponseDto
                    {
                        Success = false,
                        Message = $"Ne možete obrisati žanr '{genre.Name}' jer ima {affectedGames.Count} povezanih igara. Koristite 'force=true' za prisilno brisanje.",
                        AffectedCount = affectedGames.Count,
                        AffectedItems = affectedGameNames
                    });
                }

                if (force && affectedGames.Any())
                {
                    genre.Games.Clear();
                    await _context.SaveChangesAsync();
                }

                _context.Genres.Remove(genre);
                await _context.SaveChangesAsync();

                await _loggingService.LogInfoAsync($"Obrisan žanr: {genre.Name}");

                return Ok(new DeleteResponseDto
                {
                    Success = true,
                    Message = $"Žanr '{genre.Name}' je uspješno obrisan.",
                    AffectedCount = affectedGames.Count,
                    AffectedItems = affectedGameNames
                });
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri brisanju žanra: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom brisanja žanra.");
            }
        }


        [HttpPost("{id}/games/{gameId}")]
        public async Task<IActionResult> AddGenreToGame(int id, int gameId)
        {
            try
            {
                var genre = await _context.Genres
                    .Include(g => g.Games)
                    .FirstOrDefaultAsync(g => g.Id == id);
                
                var game = await _context.Games
                    .Include(g => g.Genres)
                    .FirstOrDefaultAsync(g => g.Id == gameId);

                if (genre == null) return NotFound($"Žanr s id={id} nije pronađen.");
                if (game == null) return NotFound($"Igra s id={gameId} nije pronađena.");

                if (game.Genres.Any(g => g.Id == id))
                {
                    return BadRequest("Veza između igre i žanra već postoji.");
                }

                game.Genres.Add(genre);
                await _context.SaveChangesAsync();

                await _loggingService.LogInfoAsync($"Dodana veza: {game.Name} ↔ {genre.Name}");
                return Ok(new { message = $"Žanr '{genre.Name}' je dodan igri '{game.Name}'." });
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dodavanju žanra igri: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom dodavanja žanra igri.");
            }
        }


        [HttpDelete("{id}/games/{gameId}")]
        public async Task<IActionResult> RemoveGenreFromGame(int id, int gameId)
        {
            try
            {
                var genre = await _context.Genres
                    .Include(g => g.Games)
                    .FirstOrDefaultAsync(g => g.Id == id);
                
                var game = await _context.Games
                    .Include(g => g.Genres)
                    .FirstOrDefaultAsync(g => g.Id == gameId);

                if (genre == null) return NotFound($"Žanr s id={id} nije pronađen.");
                if (game == null) return NotFound($"Igra s id={gameId} nije pronađena.");

                var genreToRemove = game.Genres.FirstOrDefault(g => g.Id == id);
                if (genreToRemove == null)
                {
                    return NotFound("Veza između igre i žanra nije pronađena.");
                }

                game.Genres.Remove(genreToRemove);
                await _context.SaveChangesAsync();

                await _loggingService.LogInfoAsync($"Uklonjena veza: {game.Name} ↔ {genre.Name}");
                return Ok(new { message = $"Žanr '{genre.Name}' je uklonjen s igre '{game.Name}'." });
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri uklanjanju žanra s igre: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom uklanjanja žanra s igre.");
            }
        }
    }
}