using GameTracker.DataAccess.Interfaces;
using GameTracker.DataAccess.Data;
using GameTracker.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace GameTracker.DataAccess.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly GamePlatformContext _context;

        public GenreRepository(GamePlatformContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Genre>> GetAllAsync()
        {
            return await _context.Genres
                .OrderBy(g => g.Name)
                .ToListAsync();
        }

        public async Task<Genre?> GetByIdAsync(int id)
        {
            return await _context.Genres.FindAsync(id);
        }

        public async Task<Genre> AddAsync(Genre entity)
        {
            _context.Genres.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(Genre entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var genre = await _context.Genres.FindAsync(id);
            if (genre != null)
            {
                _context.Genres.Remove(genre);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Genres.AnyAsync(g => g.Id == id);
        }

        public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
        {
            return await _context.Genres.AnyAsync(g =>
                g.Name.ToLower() == name.ToLower() &&
                (!excludeId.HasValue || g.Id != excludeId.Value));
        }

        public async Task<IEnumerable<Genre>> GetGenresWithCountAsync()
        {
            return await _context.Genres
                .Include(g => g.Games) 
                .OrderBy(g => g.Name)
                .ToListAsync();
        }

        public async Task<Genre?> GetGenreWithGamesAsync(int id)
        {
            return await _context.Genres
                .Include(g => g.Games) 
                .FirstOrDefaultAsync(g => g.Id == id);
        }
    }
}