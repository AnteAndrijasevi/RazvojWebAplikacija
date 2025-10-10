using GameTracker.Common.Interfaces;    
using GameTracker.DataAccess.Models;


namespace GameTracker.DataAccess.Interfaces
{
    public interface IReviewRepository : IRepository<UserGameReview>
    {
        Task<IEnumerable<UserGameReview>> GetReviewsByGameIdAsync(int gameId);
        Task<IEnumerable<UserGameReview>> GetReviewsByUserIdAsync(int userId);
        Task<UserGameReview?> GetUserReviewForGameAsync(int userId, int gameId);
        Task<IEnumerable<UserGameReview>> GetPendingReviewsAsync();
    }
}
