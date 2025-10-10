using GameTracker.Common.Interfaces; 
using GameTracker.DataAccess.Models;

namespace GameTracker.DataAccess.Interfaces
{
    public interface IGameTypeRepository : IRepository<GameType>
    {
        Task<bool> NameExistsAsync(string name, int? excludeId = null);
        Task<IEnumerable<GameType>> GetGameTypesWithCountAsync();
        Task<GameType?> GetGameTypeWithGamesAsync(int id);
        
        Task<(bool Success, int MovedGamesCount, List<string> MovedGameNames)> SafeDeleteAsync(int id);
        Task<(bool Success, int MovedGamesCount, List<string> MovedGameNames)> SafeDeleteWithRawSqlAsync(int id);
    }
}