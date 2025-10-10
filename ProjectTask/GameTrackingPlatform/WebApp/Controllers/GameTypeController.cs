using AutoMapper;
using GameTrackerWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using GameTracker.Common.Interfaces;
using GameTracker.Common.DTOs;
using GameTracker.Business.Interfaces;

namespace GameTrackerWeb.Controllers
{
    [RequireAdmin]
    public class GameTypeController : BaseController
    {
        private readonly IGameTypeService _gameTypeService;
        private readonly IMapper _mapper;

        public GameTypeController(
            IGameTypeService gameTypeService,
            IMapper mapper,
            ILoggingService loggingService) 
            : base(loggingService)
        {
            _gameTypeService = gameTypeService;
            _mapper = mapper;
        }

public async Task<IActionResult> Index(string? searchName, int page = 1)
{
    const int pageSize = 10;

    try
    {
        await _loggingService.LogInfoAsync($"GameType Index: Početak dohvaćanja tipova igara");

        var allGameTypeDtos = await _gameTypeService.GetAllGameTypesAsync();
        
        await _loggingService.LogInfoAsync($"GameType Index: Dohvaćeno {allGameTypeDtos.Count()} tipova igara iz servisa");
        
        var filteredDtos = allGameTypeDtos.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(searchName))
        {
            filteredDtos = filteredDtos.Where(gt => gt.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = filteredDtos.Count();
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

        if (page < 1) page = 1;
        if (page > totalPages && totalPages > 0) page = totalPages;

        var pagedDtos = filteredDtos
            .OrderBy(gt => gt.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        await _loggingService.LogInfoAsync($"GameType Index: Nakon filtriranja i paginacije: {pagedDtos.Count} tipova");

        var gameTypeViewModels = _mapper.Map<List<GameTypeViewModel>>(pagedDtos);

        await _loggingService.LogInfoAsync($"GameType Index: Nakon mapiranja: {gameTypeViewModels.Count} ViewModela");

        ViewBag.SearchName = searchName;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalCount = totalCount;

        await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} pristupao upravljanju tipovima igara - stranica {page}, ukupno: {totalCount}");

        return View(gameTypeViewModels);
    }
    catch (Exception ex)
    {
        await _loggingService.LogErrorAsync($"Greška pri dohvaćanju tipova igara u Admin MVC: {ex.Message}");
        await _loggingService.LogErrorAsync($"StackTrace: {ex.StackTrace}");
        return View(new List<GameTypeViewModel>());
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
                var gameTypeDto = await _gameTypeService.GetGameTypeByIdAsync(id.Value);

                if (gameTypeDto == null)
                {
                    await _loggingService.LogWarningAsync($"Admin {GetCurrentUsername()} pokušao pristupiti nepostojećem tipu igre ID: {id}");
                    return NotFound();
                }

                var viewModel = _mapper.Map<GameTypeViewModel>(gameTypeDto);

                return View(viewModel);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju detalja tipa igre {id} u Admin MVC: {ex.Message}");
                return NotFound();
            }
        }

        public IActionResult Create()
        {
            return View(new GameTypeCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GameTypeCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var createDto = _mapper.Map<GameTypeCreateDto>(model);

                    var createdGameTypeDto = await _gameTypeService.CreateGameTypeAsync(createDto);

                    await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} kreirao novi tip igre: {createdGameTypeDto.Name}");
                    TempData["SuccessMessage"] = $"Tip igre '{createdGameTypeDto.Name}' je uspješno kreiran.";
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("Name", ex.Message);
                    await _loggingService.LogWarningAsync($"Business logic greška pri kreiranju tipa igre: {ex.Message}");
                }
                catch (Exception ex)
                {
                    await _loggingService.LogErrorAsync($"Greška pri kreiranju tipa igre u Admin MVC: {ex.Message}");
                    ModelState.AddModelError("", "Došlo je do greške prilikom spremanja tipa igre.");
                }
            }

            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var gameTypeDto = await _gameTypeService.GetGameTypeByIdAsync(id.Value);
                if (gameTypeDto == null)
                {
                    return NotFound();
                }

                var model = new GameTypeEditViewModel
                {
                    Id = gameTypeDto.Id,
                    Name = gameTypeDto.Name
                };

                await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} pristupao uređivanju tipa igre: {gameTypeDto.Name}");
                return View(model);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju tipa igre za uređivanje {id} u Admin MVC: {ex.Message}");
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GameTypeEditViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var updateDto = _mapper.Map<GameTypeUpdateDto>(model);

                    var success = await _gameTypeService.UpdateGameTypeAsync(updateDto);
                    if (!success)
                    {
                        return NotFound();
                    }

                    await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} ažurirao tip igre: {model.Name}");
                    TempData["SuccessMessage"] = $"Tip igre '{model.Name}' je uspješno ažuriran.";
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("Name", ex.Message);
                    await _loggingService.LogWarningAsync($"Business logic greška pri ažuriranju tipa igre: {ex.Message}");
                }
                catch (Exception ex)
                {
                    await _loggingService.LogErrorAsync($"Greška pri ažuriranju tipa igre u Admin MVC: {ex.Message}");
                    ModelState.AddModelError("", "Došlo je do greške prilikom ažuriranja tipa igre.");
                }
            }

            return View(model);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var gameTypeDto = await _gameTypeService.GetGameTypeByIdAsync(id.Value);

                if (gameTypeDto == null)
                {
                    return NotFound();
                }

                var viewModel = new GameTypeDeleteViewModel
                {
                    Id = gameTypeDto.Id,
                    Name = gameTypeDto.Name,
                    GameCount = gameTypeDto.GameCount,
                    GameNames = gameTypeDto.Games?.Select(g => g.Name).ToList() ?? new List<string>()
                };

                await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} pristupao brisanju tipa igre: {gameTypeDto.Name}");
                return View(viewModel);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju tipa igre za brisanje {id} u Admin MVC: {ex.Message}");
                return NotFound();
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, bool force = false)
        {
            try
            {
                var deleteResponse = await _gameTypeService.DeleteGameTypeAsync(id, force);

                if (deleteResponse.Success)
                {
                    await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} obrisao tip igre ID: {id}");
                    TempData["SuccessMessage"] = deleteResponse.Message;
                }
                else
                {
                    TempData["ErrorMessage"] = deleteResponse.Message;
                    if (deleteResponse.AffectedCount > 0)
                    {
                        return RedirectToAction(nameof(Delete), new { id });
                    }
                }
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri brisanju tipa igre u Admin MVC: {ex.Message}");
                TempData["ErrorMessage"] = "Došlo je do greške prilikom brisanja tipa igre.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}