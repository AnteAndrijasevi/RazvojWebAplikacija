using AutoMapper;
using GameTracker.DataAccess.Interfaces;
using GameTracker.Common.Interfaces;
using GameTracker.Common.DTOs;
using GameTracker.DataAccess.Models;
using GameTracker.Business.Interfaces;

namespace GameTracker.Business.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IUserRepository _userRepository;
        private readonly IGameRepository _gameRepository;
        private readonly IMapper _mapper;
        private readonly ILoggingService _loggingService;

        public ReviewService(
            IReviewRepository reviewRepository,
            IUserRepository userRepository,
            IGameRepository gameRepository,
            IMapper mapper,
            ILoggingService loggingService)
        {
            _reviewRepository = reviewRepository;
            _userRepository = userRepository;
            _gameRepository = gameRepository;
            _mapper = mapper;
            _loggingService = loggingService;
        }

        public async Task<UserReviewDto?> GetUserReviewAsync(int userId, int gameId)
        {
            try
            {
                var review = await _reviewRepository.GetUserReviewForGameAsync(userId, gameId);
                return review != null ? _mapper.Map<UserReviewDto>(review) : null;
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju recenzije korisnika {userId} za igru {gameId}: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<UserReviewDto>> GetUserReviewsAsync(int userId)
        {
            try
            {
                var reviews = await _reviewRepository.GetReviewsByUserIdAsync(userId);
                return _mapper.Map<IEnumerable<UserReviewDto>>(reviews);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju recenzija korisnika {userId}: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<UserReviewDto>> GetGameReviewsAsync(int gameId, bool approvedOnly = true)
        {
            try
            {
                var reviews = await _reviewRepository.GetReviewsByGameIdAsync(gameId);
                
                if (approvedOnly)
                {
                    reviews = reviews.Where(r => r.IsApproved == true);
                }

                return _mapper.Map<IEnumerable<UserReviewDto>>(reviews.OrderByDescending(r => r.CreatedDate));
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju recenzija za igru {gameId}: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<UserReviewDto>> GetPendingReviewsAsync()
        {
            try
            {
                var reviews = await _reviewRepository.GetPendingReviewsAsync();
                return _mapper.Map<IEnumerable<UserReviewDto>>(reviews);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju recenzija na čekanju: {ex.Message}");
                throw;
            }
        }

        public async Task<UserReviewDto> AddReviewAsync(int userId, AddReviewDto addReviewDto)
        {
            try
            {
                var existingReview = await _reviewRepository.GetUserReviewForGameAsync(userId, addReviewDto.GameId);

                if (existingReview != null)
                {
                    throw new InvalidOperationException("Već ste recenzirali ovu igru. Možete ažurirati postojeću recenziju.");
                }

                if (!await _gameRepository.ExistsAsync(addReviewDto.GameId))
                {
                    throw new InvalidOperationException($"Igra s ID {addReviewDto.GameId} ne postoji.");
                }

                if (!await _userRepository.ExistsAsync(userId))
                {
                    throw new InvalidOperationException($"Korisnik s ID {userId} ne postoji.");
                }

                var review = _mapper.Map<UserGameReview>(addReviewDto);
                review.UserId = userId;
                review.IsApproved = false;
                review.CreatedDate = DateTime.Now;

                var createdReview = await _reviewRepository.AddAsync(review);

                await _loggingService.LogInfoAsync($"Dodana nova recenzija putem servisa: korisnik {userId}, igra {addReviewDto.GameId}");

                var reviewWithDetails = await _reviewRepository.GetByIdAsync(createdReview.Id);
                return _mapper.Map<UserReviewDto>(reviewWithDetails) ?? throw new InvalidOperationException("Greška pri dohvaćanju kreirane recenzije.");
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dodavanju recenzije: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateReviewAsync(int userId, UpdateReviewDto updateReviewDto)
        {
            try
            {
                var existingReview = await _reviewRepository.GetByIdAsync(updateReviewDto.Id);

                if (existingReview == null || existingReview.UserId != userId) 
                    return false;

                existingReview.Rating = updateReviewDto.Rating;
                existingReview.Review = updateReviewDto.Review?.Trim();
                existingReview.IsApproved = false; 
                await _reviewRepository.UpdateAsync(existingReview);

                await _loggingService.LogInfoAsync($"Ažurirana recenzija putem servisa: ID {updateReviewDto.Id}");
                return true;
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri ažuriranju recenzije: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteReviewAsync(int userId, int gameId)
        {
            try
            {
                var review = await _reviewRepository.GetUserReviewForGameAsync(userId, gameId);

                if (review == null) return false;

                await _reviewRepository.DeleteAsync(review.Id);

                await _loggingService.LogInfoAsync($"Obrisana recenzija putem servisa: korisnik {userId}, igra {gameId}");
                return true;
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri brisanju recenzije: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> ApproveReviewAsync(int reviewId)
        {
            try
            {
                var review = await _reviewRepository.GetByIdAsync(reviewId);
                if (review == null) return false;

                review.IsApproved = true;
                await _reviewRepository.UpdateAsync(review);

                await _loggingService.LogInfoAsync($"Odobrena recenzija putem servisa: ID {reviewId}");
                return true;
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri odobravanju recenzije: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> RejectReviewAsync(int reviewId)
        {
            try
            {
                var review = await _reviewRepository.GetByIdAsync(reviewId);
                if (review == null) return false;

                review.IsApproved = false;
                await _reviewRepository.UpdateAsync(review);

                await _loggingService.LogInfoAsync($"Odbačena recenzija putem servisa: ID {reviewId}");
                return true;
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri odbacivanju recenzije: {ex.Message}");
                throw;
            }
        }
    }
}