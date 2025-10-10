using GameTracker.Common.DTOs;

namespace GameTracker.Business.Interfaces
{
    public interface IReviewService
    {
        Task<UserReviewDto?> GetUserReviewAsync(int userId, int gameId);
        Task<IEnumerable<UserReviewDto>> GetUserReviewsAsync(int userId);
        Task<IEnumerable<UserReviewDto>> GetGameReviewsAsync(int gameId, bool approvedOnly = true);
        Task<IEnumerable<UserReviewDto>> GetPendingReviewsAsync();
        Task<UserReviewDto> AddReviewAsync(int userId, AddReviewDto addReviewDto);
        Task<bool> UpdateReviewAsync(int userId, UpdateReviewDto updateReviewDto);
        Task<bool> DeleteReviewAsync(int userId, int gameId);
        Task<bool> ApproveReviewAsync(int reviewId);
        Task<bool> RejectReviewAsync(int reviewId);
    }
}