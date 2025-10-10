using AutoMapper;
using GameTrackerWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GameTracker.Common.Interfaces;
using GameTracker.Common.DTOs;
using GameTracker.Business.Interfaces;

namespace GameTrackerWeb.Controllers
{
    [RequireAdmin]
    public class GameController : BaseController
    {
        private readonly IGameService _gameService;
        private readonly IGameTypeService _gameTypeService;
        private readonly IGenreService _genreService;
        private readonly IMapper _mapper;

        public GameController(
            IGameService gameService,
            IGameTypeService gameTypeService,
            IGenreService genreService,
            IMapper mapper,
            ILoggingService loggingService)
            : base(loggingService)
        {
            _gameService = gameService;
            _gameTypeService = gameTypeService;
            _genreService = genreService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(string? searchName, int? gameTypeFilter, int page = 1)
        {
            const int pageSize = 10;

            try
            {
                var pagedResult = await _gameService.GetPagedGamesAsync(page, pageSize, searchName, gameTypeFilter);

                var gameViewModels = _mapper.Map<List<GameViewModel>>(pagedResult.Items);

                var gameTypes = await _gameTypeService.GetAllGameTypesAsync();
                ViewBag.GameTypes = new SelectList(gameTypes, "Id", "Name", gameTypeFilter);

                ViewBag.SearchName = searchName;
                ViewBag.GameTypeFilter = gameTypeFilter;
                ViewBag.CurrentPage = pagedResult.Page;
                ViewBag.TotalPages = pagedResult.TotalPages;
                ViewBag.TotalCount = pagedResult.TotalCount;

                await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} pristupao upravljanju igrama - stranica {page}");

                return View(gameViewModels);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju igara u Admin MVC: {ex.Message}");
                return View(new List<GameViewModel>());
            }
        }

            public async Task<IActionResult> Details(int? id)
            {
                if (id == null)
                {
                    return NotFound();
                }

                try
                {
                    var gameDto = await _gameService.GetGameByIdAsync(id.Value);
                    if (gameDto == null)
                    {
                        await _loggingService.LogWarningAsync($"Admin {GetCurrentUsername()} pokušao pristupiti nepostojećoj igri ID: {id}");
                        return NotFound();
                    }

                    var viewModel = _mapper.Map<GameDetailsViewModel>(gameDto);

                    viewModel.CanReview = false; 
                    viewModel.HasUserReview = false;
                    viewModel.UserRating = null;
                    viewModel.UserReviewText = null;
                    viewModel.Reviews = new List<SimpleReviewViewModel>(); 
                    viewModel.AverageRating = 0; 
                    viewModel.ReviewCount = gameDto.ReviewCount;

                    await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} pristupio detaljima igre: {gameDto.Name} (ID: {id})");

                    return View(viewModel);
                }
                catch (Exception ex)
                {
                    await _loggingService.LogErrorAsync($"Greška pri dohvaćanju detalja igre {id}: {ex.Message}");
                    return NotFound();
                }
            }

        public async Task<IActionResult> Create()
        {
            await PrepareViewBagForCreateEdit();
            await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} pristupao stranici za kreiranje igre");
            return View(new GameCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GameCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var gameCreateDto = _mapper.Map<GameCreateDto>(viewModel);

                    var createdGameDto = await _gameService.CreateGameAsync(gameCreateDto);

                    await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} kreirao novu igru: {createdGameDto.Name}");
                    TempData["SuccessMessage"] = $"Igra '{createdGameDto.Name}' je uspješno kreirana.";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("Name", ex.Message);
                    await _loggingService.LogWarningAsync($"Business logic greška pri kreiranju igre: {ex.Message}");
                }
                catch (Exception ex)
                {
                    await _loggingService.LogErrorAsync($"Greška pri kreiranju igre: {ex.Message}");
                    ModelState.AddModelError("", "Došlo je do greške prilikom spremanja igre.");
                }
            }

            await PrepareViewBagForCreateEdit();
            return View(viewModel);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var gameDto = await _gameService.GetGameByIdAsync(id.Value);
                if (gameDto == null)
                {
                    return NotFound();
                }

                var viewModel = _mapper.Map<GameEditViewModel>(gameDto);

                await PrepareViewBagForCreateEdit();
                await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} pristupao uređivanju igre: {gameDto.Name}");
                return View(viewModel);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju igre za uređivanje {id}: {ex.Message}");
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GameEditViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var gameUpdateDto = _mapper.Map<GameUpdateDto>(viewModel);

                    var success = await _gameService.UpdateGameAsync(gameUpdateDto);
                    if (!success)
                    {
                        return NotFound();
                    }

                    await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} ažurirao igru: {viewModel.Name}");
                    TempData["SuccessMessage"] = $"Igra '{viewModel.Name}' je uspješno ažurirana.";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("Name", ex.Message);
                    await _loggingService.LogWarningAsync($"Business logic greška pri ažuriranju igre: {ex.Message}");
                }
                catch (Exception ex)
                {
                    await _loggingService.LogErrorAsync($"Greška pri ažuriranju igre: {ex.Message}");
                    ModelState.AddModelError("", "Došlo je do greške prilikom ažuriranja igre.");
                }
            }

            await PrepareViewBagForCreateEdit();
            return View(viewModel);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var gameDto = await _gameService.GetGameByIdAsync(id.Value);
                if (gameDto == null)
                {
                    return NotFound();
                }

                var viewModel = _mapper.Map<GameDeleteViewModel>(gameDto);

                await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} pristupao brisanju igre: {gameDto.Name}");
                return View(viewModel);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju igre za brisanje {id}: {ex.Message}");
                return NotFound();
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var gameDto = await _gameService.GetGameByIdAsync(id);
                var gameName = gameDto?.Name ?? $"ID {id}";

                var success = await _gameService.DeleteGameAsync(id);
                if (success)
                {
                    await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} obrisao igru: {gameName}");
                    TempData["SuccessMessage"] = "Igra je uspješno obrisana.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri brisanju igre: {ex.Message}");
                TempData["ErrorMessage"] = "Došlo je do greške prilikom brisanja igre.";
                return RedirectToAction(nameof(Index));
            }
        }


private async Task PrepareViewBagForCreateEdit()
{
    var gameTypes = await _gameTypeService.GetAllGameTypesAsync();
    var genres = await _genreService.GetAllGenresAsync();

    ViewBag.GameTypes = new SelectList(gameTypes, "Id", "Name");
    
    var genreViewModels = _mapper.Map<List<GenreDisplayViewModel>>(genres.ToList());
    ViewBag.Genres = genreViewModels;
}
    }
}