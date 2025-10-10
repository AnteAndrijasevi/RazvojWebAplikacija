using GameTracker.DataAccess.Interfaces;
using GameTracker.DataAccess.Data;
using GameTracker.Common.DTOs;
using GameTracker.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace GameTracker.DataAccess.Repositories
{
    public class GameRepository : IGameRepository
    {
        private readonly GamePlatformContext _context;

        public GameRepository(GamePlatformContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Game>> GetAllAsync()
        {
            return await _context.Games
                .OrderBy(g => g.Name)
                .ToListAsync();
        }

        public async Task<Game?> GetByIdAsync(int id)
        {
            return await _context.Games.FindAsync(id);
        }

        public async Task<Game> AddAsync(Game entity)
        {
            _context.Games.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(Game entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var game = await _context.Games.FindAsync(id);
            if (game != null)
            {
                _context.Games.Remove(game);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Games.AnyAsync(g => g.Id == id);
        }

        public async Task<IEnumerable<Game>> GetGamesWithDetailsAsync()
        {
            return await _context.Games
                .Include(g => g.GameType)
                .Include(g => g.Genres) 
                .Include(g => g.UserGameReviews.Where(r => r.IsApproved == true)) 
                .OrderBy(g => g.Name)
                .ToListAsync();
        }

        public async Task<Game?> GetGameWithDetailsAsync(int id)
        {
            return await _context.Games
                .Include(g => g.GameType)
                .Include(g => g.Genres) 
                .Include(g => g.UserGameReviews.Where(r => r.IsApproved == true))
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<IEnumerable<Game>> SearchGamesAsync(string? name, int? gameTypeId)
        {
            var query = _context.Games
                .Include(g => g.GameType)
                .Include(g => g.Genres) 
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(g => g.Name.Contains(name) ||
                               (g.Description != null && g.Description.Contains(name)));
            }

            if (gameTypeId.HasValue && gameTypeId.Value > 0)
            {
                query = query.Where(g => g.GameTypeId == gameTypeId.Value);
            }

            return await query.OrderBy(g => g.Name).ToListAsync();
        }

        public async Task<bool> GameNameExistsAsync(string name, int? excludeId = null)
        {
            return await _context.Games.AnyAsync(g =>
                g.Name.ToLower() == name.ToLower() &&
                (!excludeId.HasValue || g.Id != excludeId.Value));
        }

        public async Task<PagedResult<Game>> GetPagedGamesAsync(int page, int pageSize, string? searchName = null, int? gameTypeFilter = null)
        {
            var query = _context.Games
                .Include(g => g.GameType)
                .Include(g => g.Genres) 
                .Include(g => g.UserGameReviews.Where(r => r.IsApproved == true))
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchName))
            {
                query = query.Where(g => g.Name.Contains(searchName));
            }

            if (gameTypeFilter.HasValue && gameTypeFilter.Value > 0)
            {
                query = query.Where(g => g.GameTypeId == gameTypeFilter.Value);
            }

            var totalCount = await query.CountAsync();
            var games = await query
                .OrderBy(g => g.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Game>
            {
                Items = games,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }



        public async Task<Game> AddGameWithGenresAsync(Game game, List<int> genreIds)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Games.Add(game);
                await _context.SaveChangesAsync();

                if (genreIds != null && genreIds.Any())
                {
                    var genres = await _context.Genres
                        .Where(g => genreIds.Contains(g.Id))
                        .ToListAsync();

                    foreach (var genre in genres)
                    {
                        game.Genres.Add(genre);
                    }

                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
                
                return await GetGameWithDetailsAsync(game.Id) ?? game;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        public async Task UpdateGameGenresAsync(int gameId, List<int> genreIds)
        {
            var game = await _context.Games
                .Include(g => g.Genres)
                .FirstOrDefaultAsync(g => g.Id == gameId);

            if (game == null)
                throw new InvalidOperationException($"Igra s ID {gameId} nije pronađena.");

            game.Genres.Clear();

            if (genreIds != null && genreIds.Any())
            {
                var genres = await _context.Genres
                    .Where(g => genreIds.Contains(g.Id))
                    .ToListAsync();

                foreach (var genre in genres)
                {
                    game.Genres.Add(genre);
                }
            }

            await _context.SaveChangesAsync();
        }


        public async Task<bool> AddGenreToGameAsync(int gameId, int genreId)
        {
            var game = await _context.Games
                .Include(g => g.Genres)
                .FirstOrDefaultAsync(g => g.Id == gameId);

            var genre = await _context.Genres.FindAsync(genreId);

            if (game == null || genre == null)
                return false;

            if (game.Genres.Any(g => g.Id == genreId))
                return false;

            game.Genres.Add(genre);
            await _context.SaveChangesAsync();
            return true;
        }

 
        public async Task<bool> RemoveGenreFromGameAsync(int gameId, int genreId)
        {
            var game = await _context.Games
                .Include(g => g.Genres)
                .FirstOrDefaultAsync(g => g.Id == gameId);

            if (game == null)
                return false;

            var genreToRemove = game.Genres.FirstOrDefault(g => g.Id == genreId);
            if (genreToRemove == null)
                return false;

            game.Genres.Remove(genreToRemove);
            await _context.SaveChangesAsync();
            return true;
        }


        public async Task ClearGameGenresAsync(int gameId)
        {
            var game = await _context.Games
                .Include(g => g.Genres)
                .FirstOrDefaultAsync(g => g.Id == gameId);

            if (game != null)
            {
                game.Genres.Clear();
                await _context.SaveChangesAsync();
            }
        }
    }
}