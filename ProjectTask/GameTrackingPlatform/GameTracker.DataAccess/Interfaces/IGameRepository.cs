using GameTracker.Common.DTOs;
using GameTracker.DataAccess.Models;
using GameTracker.Common.Interfaces;     


namespace GameTracker.DataAccess.Interfaces
{
    public interface IGameRepository : IRepository<Game>
    {
        Task<IEnumerable<Game>> GetGamesWithDetailsAsync();
        Task<Game?> GetGameWithDetailsAsync(int id);
        Task<IEnumerable<Game>> SearchGamesAsync(string? name, int? gameTypeId);
        Task<bool> GameNameExistsAsync(string name, int? excludeId = null);
        Task<PagedResult<Game>> GetPagedGamesAsync(int page, int pageSize, string? searchName = null, int? gameTypeFilter = null);


        Task<Game> AddGameWithGenresAsync(Game game, List<int> genreIds);
        Task UpdateGameGenresAsync(int gameId, List<int> genreIds);
        Task<bool> AddGenreToGameAsync(int gameId, int genreId);
        Task<bool> RemoveGenreFromGameAsync(int gameId, int genreId);
        Task ClearGameGenresAsync(int gameId);
    }
}