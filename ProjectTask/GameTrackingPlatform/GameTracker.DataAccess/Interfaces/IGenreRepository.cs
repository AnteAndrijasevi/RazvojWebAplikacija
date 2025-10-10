using GameTracker.Common.Interfaces;   
using GameTracker.DataAccess.Models;

namespace GameTracker.DataAccess.Interfaces
{
    public interface IGenreRepository : IRepository<Genre>
    {
        Task<bool> NameExistsAsync(string name, int? excludeId = null);
        Task<IEnumerable<Genre>> GetGenresWithCountAsync();
        Task<Genre?> GetGenreWithGamesAsync(int id);
    }
}