using Microsoft.EntityFrameworkCore;
using GameTracker.DataAccess.Models;
using GameTracker.DataAccess.Interfaces;
using GameTracker.DataAccess.Data;

namespace GameTracker.DataAccess.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly GamePlatformContext _context;

        public ReviewRepository(GamePlatformContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserGameReview>> GetAllAsync()
        {
            return await _context.UserGameReviews
                .Include(r => r.User)
                .Include(r => r.Game)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();
        }

        public async Task<UserGameReview?> GetByIdAsync(int id)
        {
            return await _context.UserGameReviews
                .Include(r => r.User)
                .Include(r => r.Game)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<UserGameReview> AddAsync(UserGameReview entity)
        {
            _context.UserGameReviews.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(UserGameReview entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var review = await _context.UserGameReviews.FindAsync(id);
            if (review != null)
            {
                _context.UserGameReviews.Remove(review);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.UserGameReviews.AnyAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<UserGameReview>> GetReviewsByGameIdAsync(int gameId)
        {
            return await _context.UserGameReviews
                .Include(r => r.User)
                .Include(r => r.Game)
                .Where(r => r.GameId == gameId)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<UserGameReview>> GetReviewsByUserIdAsync(int userId)
        {
            return await _context.UserGameReviews
                .Include(r => r.User)
                .Include(r => r.Game)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();
        }

        public async Task<UserGameReview?> GetUserReviewForGameAsync(int userId, int gameId)
        {
            return await _context.UserGameReviews
                .Include(r => r.User)
                .Include(r => r.Game)
                .FirstOrDefaultAsync(r => r.UserId == userId && r.GameId == gameId);
        }

        public async Task<IEnumerable<UserGameReview>> GetPendingReviewsAsync()
        {
            return await _context.UserGameReviews
                .Include(r => r.User)
                .Include(r => r.Game)
                .Where(r => r.IsApproved == true)
                .OrderBy(r => r.CreatedDate)
                .ToListAsync();
        }
    }
}