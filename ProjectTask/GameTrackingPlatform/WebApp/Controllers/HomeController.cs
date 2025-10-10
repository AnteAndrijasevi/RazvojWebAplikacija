using Microsoft.AspNetCore.Mvc;
using GameTracker.Common.Interfaces;
using GameTracker.Common.DTOs;
using GameTracker.Business.Interfaces;
using GameTrackerWeb.Models;
using AutoMapper;

namespace GameTrackerWeb.Controllers
{
    public class HomeController : BaseController
    {
        private readonly IGameService _gameService;
        private readonly IReviewService _reviewService;
        private readonly IGameTypeService _gameTypeService;
        private readonly IGenreService _genreService;
        private readonly IMapper _mapper;

        public HomeController(
            IGameService gameService, 
            IReviewService reviewService,
            IGameTypeService gameTypeService,
            IGenreService genreService,
            ILoggingService loggingService, 
            IMapper mapper) 
            : base(loggingService)
        {
            _gameService = gameService;
            _reviewService = reviewService;
            _gameTypeService = gameTypeService;
            _genreService = genreService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Dohvati sve igre kroz service
                var allGames = await _gameService.GetAllGamesAsync();

                // ✅ KORISTI AutoMapper za mapiranje
                var allGameViewModels = _mapper.Map<List<SimpleGameDisplayViewModel>>(allGames.ToList());

                // Popularne igre (top 6 - sortirane po nazivu jer nema ReviewCount)
                var popularGames = allGameViewModels
                    .OrderBy(g => g.Name)
                    .Take(6)
                    .ToList();

                // Najnovije igre (top 4)
                var latestGames = allGameViewModels
                    .Where(g => g.ReleaseDate.HasValue)
                    .OrderByDescending(g => g.ReleaseDate)
                    .Take(4)
                    .ToList();

                // Statistike
                var gameTypes = await _gameTypeService.GetAllGameTypesAsync();
                var genres = await _genreService.GetAllGenresAsync();
                
                var stats = new PlatformStatsViewModel
                {
                    TotalGames = allGames.Count(),
                    TotalReviews = 0, // TODO: Dodati metodu u ReviewService
                    TotalGenres = genres.Count(),
                    AverageRating = 0 // TODO: Izračunati iz recenzija
                };

                var viewModel = new HomeIndexViewModel
                {
                    PopularGames = popularGames,
                    LatestGames = latestGames,
                    Stats = stats
                };

                await _loggingService.LogInfoAsync("Korisnik je pristupio landing stranici");
                return View(viewModel);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška na landing stranici: {ex.Message}");
                
                // Vrati prazan model u slučaju greške
                var emptyModel = new HomeIndexViewModel
                {
                    PopularGames = new List<SimpleGameDisplayViewModel>(),
                    LatestGames = new List<SimpleGameDisplayViewModel>(),
                    Stats = new PlatformStatsViewModel()
                };
                return View(emptyModel);
            }
        }

public async Task<IActionResult> Games(string? searchName, int? gameTypeFilter, int? genreFilter, int page = 1)
{
    const int pageSize = 12;

    try
    {
        var pagedResult = await _gameService.GetPagedGamesAsync(page, pageSize, searchName, gameTypeFilter);
        
        var filteredGames = pagedResult.Items.AsEnumerable();
        if (genreFilter.HasValue && genreFilter.Value > 0)
        {
            filteredGames = filteredGames.Where(g => g.Genres.Any(genre => genre.Id == genreFilter.Value));
        }

        var gamesDto = filteredGames.ToList();

        var gameViewModels = new List<GameViewModel>();
        
        foreach (var gameDto in gamesDto)
        {
            try
            {
                var gameViewModel = _mapper.Map<GameViewModel>(gameDto);
                gameViewModels.Add(gameViewModel);
            }
            catch (Exception mapperEx)
            {
                await _loggingService.LogErrorAsync($"AutoMapper greška za igru {gameDto.Id}: {mapperEx.Message}");
                
                var manualViewModel = new GameViewModel
                {
                    Id = gameDto.Id,
                    Name = gameDto.Name ?? "Nepoznata igra",
                    Description = gameDto.Description,
                    ReleaseDate = gameDto.ReleaseDate,
                    Publisher = gameDto.Publisher,
                    GameTypeName = gameDto.GameTypeName ?? "Nepoznat tip",
                    GenreNames = gameDto.Genres?.Select(g => g.Name).ToList() ?? new List<string>(),
                    AverageRating = 0, // TODO: Izračunaj iz reviews
                    ReviewCount = gameDto.ReviewCount
                };
                
                gameViewModels.Add(manualViewModel);
            }
        }

        var gameTypes = await _gameTypeService.GetAllGameTypesAsync();
        var genres = await _genreService.GetAllGenresAsync();
        
        ViewBag.GameTypes = gameTypes.ToList();
        ViewBag.Genres = genres.ToList();
        
        ViewBag.SearchName = searchName;
        ViewBag.GameTypeFilter = gameTypeFilter;
        ViewBag.GenreFilter = genreFilter;
        ViewBag.CurrentPage = pagedResult.Page;
        ViewBag.TotalPages = pagedResult.TotalPages;
        ViewBag.TotalCount = pagedResult.TotalCount;

        await _loggingService.LogInfoAsync($"Korisnik je pregledao igre - stranica {page}, {gameViewModels.Count} rezultata");

        return View(gameViewModels);
    }
    catch (Exception ex)
    {
        await _loggingService.LogErrorAsync($"Greška pri dohvaćanju igara za korisnika: {ex.Message}");
        return View(new List<GameViewModel>()); 
    }
}

        public async Task<IActionResult> GameDetails(int id)
        {
            try
            {
                var gameDto = await _gameService.GetGameByIdAsync(id);

                if (gameDto == null)
                {
                    await _loggingService.LogWarningAsync($"Korisnik je pokušao pristupiti nepostojećoj igri ID: {id}");
                    return NotFound();
                }

                var gameReviews = await _reviewService.GetGameReviewsAsync(id, approvedOnly: true);
                
                UserReviewDto? userReview = null;
                var currentUserId = GetCurrentUserId();
                if (currentUserId.HasValue)
                {
                    userReview = await _reviewService.GetUserReviewAsync(currentUserId.Value, id);
                }

                var viewModel = _mapper.Map<GameDetailsViewModel>(gameDto);
                
                viewModel.CanReview = IsUserLoggedIn() && userReview == null;
                viewModel.HasUserReview = userReview != null;
                viewModel.UserRating = userReview?.Rating;
                viewModel.UserReviewText = userReview?.Review;
                viewModel.Reviews = gameReviews.Select(r => new SimpleReviewViewModel
                {
                    Id = r.Id,
                    Username = r.Username,
                    Rating = r.Rating,
                    ReviewText = r.Review,
                    CreatedDate = r.CreatedDate
                }).ToList();

                var approvedReviewsList = gameReviews.Where(r => r.Rating.HasValue).ToList();
                viewModel.AverageRating = approvedReviewsList.Any() ? approvedReviewsList.Average(r => r.Rating!.Value) : 0;
                viewModel.ReviewCount = approvedReviewsList.Count;

                ViewBag.UserReview = userReview;
                ViewBag.CanReview = viewModel.CanReview;
                ViewBag.AverageRating = viewModel.AverageRating;
                ViewBag.ReviewCount = viewModel.ReviewCount;

                await _loggingService.LogInfoAsync($"Korisnik je pogledao detalje igre: {gameDto.Name} (ID: {id})");
                return View(viewModel);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju detalja igre {id}: {ex.Message}");
                return NotFound();
            }
        }


   

   
    }
}