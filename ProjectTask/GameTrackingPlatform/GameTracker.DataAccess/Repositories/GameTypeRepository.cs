using Microsoft.EntityFrameworkCore;
using GameTracker.DataAccess.Models;
using GameTracker.DataAccess.Interfaces;
using GameTracker.DataAccess.Data;

namespace GameTracker.DataAccess.Repositories
{
    public class GameTypeRepository : IGameTypeRepository
    {
        private readonly GamePlatformContext _context;

        public GameTypeRepository(GamePlatformContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GameType>> GetAllAsync()
        {
            return await _context.GameTypes
                .OrderBy(gt => gt.Name)
                .ToListAsync();
        }

        public async Task<GameType?> GetByIdAsync(int id)
        {
            return await _context.GameTypes.FindAsync(id);
        }

        public async Task<GameType> AddAsync(GameType entity)
        {
            _context.GameTypes.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(GameType entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var gamesCount = await _context.Games.CountAsync(g => g.GameTypeId == id);
                
                if (gamesCount > 0)
                {
                    var unknownGameType = await _context.GameTypes
                        .FirstOrDefaultAsync(gt => gt.Name == "Unknown");
                    
                    if (unknownGameType == null)
                    {
                        unknownGameType = new GameType { Name = "Unknown" };
                        _context.GameTypes.Add(unknownGameType);
                        await _context.SaveChangesAsync(); 
                    }

                    await _context.Games
                        .Where(g => g.GameTypeId == id)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(g => g.GameTypeId, unknownGameType.Id));
                }

                var gameTypeToDelete = await _context.GameTypes
                    .AsNoTracking() 
                    .FirstOrDefaultAsync(gt => gt.Id == id);
                
                if (gameTypeToDelete != null)
                {
                    _context.GameTypes.Attach(gameTypeToDelete);
                    _context.GameTypes.Remove(gameTypeToDelete);
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.GameTypes.AnyAsync(gt => gt.Id == id);
        }

        public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
        {
            return await _context.GameTypes.AnyAsync(gt =>
                gt.Name.ToLower() == name.ToLower() &&
                (!excludeId.HasValue || gt.Id != excludeId.Value));
        }

        public async Task<IEnumerable<GameType>> GetGameTypesWithCountAsync()
        {
            return await _context.GameTypes
                .Include(gt => gt.Games)
                .OrderBy(gt => gt.Name)
                .ToListAsync();
        }

        public async Task<GameType?> GetGameTypeWithGamesAsync(int id)
        {
            return await _context.GameTypes
                .Include(gt => gt.Games)
                .FirstOrDefaultAsync(gt => gt.Id == id);
        }

        public async Task<(bool Success, int MovedGamesCount, List<string> MovedGameNames)> SafeDeleteAsync(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var gameNamesToMove = await _context.Games
                    .Where(g => g.GameTypeId == id)
                    .Select(g => g.Name)
                    .ToListAsync();

                var movedGamesCount = gameNamesToMove.Count;

                if (movedGamesCount > 0)
                {
                    var unknownGameType = await _context.GameTypes
                        .FirstOrDefaultAsync(gt => gt.Name == "Unknown");
                    
                    if (unknownGameType == null)
                    {
                        unknownGameType = new GameType { Name = "Unknown" };
                        _context.GameTypes.Add(unknownGameType);
                        await _context.SaveChangesAsync();
                    }

                    var updatedRows = await _context.Games
                        .Where(g => g.GameTypeId == id)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(g => g.GameTypeId, unknownGameType.Id));

                    if (updatedRows != movedGamesCount)
                    {
                        await transaction.RollbackAsync();
                        return (false, 0, new List<string>());
                    }
                }

                var remainingGames = await _context.Games.CountAsync(g => g.GameTypeId == id);
                if (remainingGames > 0)
                {
                    await transaction.RollbackAsync();
                    return (false, 0, new List<string>());
                }

                var deletedRows = await _context.Database.ExecuteSqlRawAsync(
                    "DELETE FROM [GameType] WHERE [Id] = {0}", id);

                if (deletedRows != 1)
                {
                    await transaction.RollbackAsync();
                    return (false, 0, new List<string>());
                }

                await transaction.CommitAsync();
                return (true, movedGamesCount, gameNamesToMove);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<(bool Success, int MovedGamesCount, List<string> MovedGameNames)> SafeDeleteWithRawSqlAsync(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
                var gameNamesToMove = await _context.Games
                    .Where(g => g.GameTypeId == id)
                    .Select(g => g.Name)
                    .ToListAsync();

                var movedGamesCount = gameNamesToMove.Count;

                if (movedGamesCount > 0)
                {
                    var unknownGameType = await _context.GameTypes
                        .FirstOrDefaultAsync(gt => gt.Name == "Unknown");
                    
                    if (unknownGameType == null)
                    {
                        unknownGameType = new GameType { Name = "Unknown" };
                        _context.GameTypes.Add(unknownGameType);
                        await _context.SaveChangesAsync();
                    }

                    var updatedRows = await _context.Database.ExecuteSqlRawAsync(
                        "UPDATE [Game] SET [GameTypeId] = {0} WHERE [GameTypeId] = {1}",
                        unknownGameType.Id, id);

                    if (updatedRows != movedGamesCount)
                    {
                        await transaction.RollbackAsync();
                        return (false, 0, new List<string>());
                    }
                }

                var deletedRows = await _context.Database.ExecuteSqlRawAsync(
                    "DELETE FROM [GameType] WHERE [Id] = {0}", id);

                if (deletedRows != 1)
                {
                    await transaction.RollbackAsync();
                    return (false, 0, new List<string>());
                }

                await transaction.CommitAsync();
                return (true, movedGamesCount, gameNamesToMove);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}