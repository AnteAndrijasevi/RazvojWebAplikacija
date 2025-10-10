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
    public class GenreController : BaseController
    {
        private readonly IGenreService _genreService;
        private readonly IMapper _mapper;

        public GenreController(
            IGenreService genreService,
            IMapper mapper,
            ILoggingService loggingService) 
            : base(loggingService)
        {
            _genreService = genreService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(string? searchName, int page = 1)
        {
            const int pageSize = 10;

            try
            {
                var allGenreDtos = await _genreService.GetAllGenresAsync();
                
                var filteredDtos = allGenreDtos.AsEnumerable();
                if (!string.IsNullOrWhiteSpace(searchName))
                {
                    filteredDtos = filteredDtos.Where(g => g.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase));
                }

                var totalCount = filteredDtos.Count();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                if (page < 1) page = 1;
                if (page > totalPages && totalPages > 0) page = totalPages;

                var pagedDtos = filteredDtos
                    .OrderBy(g => g.Name)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var genreViewModels = _mapper.Map<List<GenreViewModel>>(pagedDtos);

                ViewBag.SearchName = searchName;
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.TotalCount = totalCount;

                await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} pristupao upravljanju žanrovima - stranica {page}");

                return View(genreViewModels);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju žanrova u Admin MVC: {ex.Message}");
                return View(new List<GenreViewModel>());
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
                var genreDto = await _genreService.GetGenreByIdAsync(id.Value);
                if (genreDto == null)
                {
                    await _loggingService.LogWarningAsync($"Admin {GetCurrentUsername()} pokušao pristupiti nepostojećem žanru ID: {id}");
                    return NotFound();
                }

                var viewModel = _mapper.Map<GenreViewModel>(genreDto);

                await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} pristupao detaljima žanra: {genreDto.Name}");
                return View(viewModel);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju detalja žanra {id}: {ex.Message}");
                return NotFound();
            }
        }

        public async Task<IActionResult> Create()
        {
            await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} pristupao stranici za kreiranje žanra");
            return View(new GenreCreateViewModel());
        }

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(GenreCreateViewModel viewModel)
{
    if (ModelState.IsValid)
    {
        try
        {
            var existingGenres = await _genreService.GetAllGenresAsync();
            if (existingGenres.Any(g => g.Name.Equals(viewModel.Name, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError("Name", $"Žanr s nazivom '{viewModel.Name}' već postoji. Molimo odaberite drugi naziv.");
                await _loggingService.LogWarningAsync($"Pokušaj kreiranja duplikata žanra: {viewModel.Name}");
                return View(viewModel);
            }

            var genreCreateDto = _mapper.Map<GenreCreateDto>(viewModel);

            var createdGenreDto = await _genreService.CreateGenreAsync(genreCreateDto);

            await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} kreirao novi žanr: {createdGenreDto.Name}");
            TempData["SuccessMessage"] = $"Žanr '{createdGenreDto.Name}' je uspješno kreiran.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("Name", ex.Message);
            await _loggingService.LogWarningAsync($"Business logic greška pri kreiranju žanra: {ex.Message}");
        }
        catch (Exception ex)
        {
            await _loggingService.LogErrorAsync($"Greška pri kreiranju žanra: {ex.Message}");
            ModelState.AddModelError("", "Došlo je do greške prilikom spremanja žanra.");
            TempData["ErrorMessage"] = "Došlo je do greške prilikom kreiranja žanra.";
        }
    }
    else
    {
        await _loggingService.LogWarningAsync($"Neispravni podaci za kreiranje žanra: {string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))}");
    }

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
                var genreDto = await _genreService.GetGenreByIdAsync(id.Value);
                if (genreDto == null)
                {
                    return NotFound();
                }

                var viewModel = _mapper.Map<GenreEditViewModel>(genreDto);

                await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} pristupao uređivanju žanra: {genreDto.Name}");
                return View(viewModel);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju žanra za uređivanje {id}: {ex.Message}");
                return NotFound();
            }
        }

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, GenreEditViewModel viewModel)
{
    if (id != viewModel.Id)
    {
        return NotFound();
    }

    if (ModelState.IsValid)
    {
        try
        {
            var existingGenres = await _genreService.GetAllGenresAsync();
            if (existingGenres.Any(g => g.Name.Equals(viewModel.Name, StringComparison.OrdinalIgnoreCase) && g.Id != viewModel.Id))
            {
                ModelState.AddModelError("Name", $"Žanr s nazivom '{viewModel.Name}' već postoji. Molimo odaberite drugi naziv.");
                await _loggingService.LogWarningAsync($"Pokušaj uređivanja žanra u duplikat: {viewModel.Name}");
                return View(viewModel);
            }

            var genreUpdateDto = _mapper.Map<GenreUpdateDto>(viewModel);

            var success = await _genreService.UpdateGenreAsync(genreUpdateDto);
            if (!success)
            {
                return NotFound();
            }

            await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} ažurirao žanr: {viewModel.Name}");
            TempData["SuccessMessage"] = $"Žanr '{viewModel.Name}' je uspješno ažuriran.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("Name", ex.Message);
            await _loggingService.LogWarningAsync($"Business logic greška pri ažuriranju žanra: {ex.Message}");
        }
        catch (Exception ex)
        {
            await _loggingService.LogErrorAsync($"Greška pri ažuriranju žanra: {ex.Message}");
            ModelState.AddModelError("", "Došlo je do greške prilikom ažuriranja žanra.");
            TempData["ErrorMessage"] = "Došlo je do greške prilikom ažuriranja žanra.";
        }
    }
    else
    {
        await _loggingService.LogWarningAsync($"Neispravni podaci za ažuriranje žanra: {string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))}");
    }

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
                var genreDto = await _genreService.GetGenreByIdAsync(id.Value);
                if (genreDto == null)
                {
                    return NotFound();
                }

                var viewModel = _mapper.Map<GenreDeleteViewModel>(genreDto);

                await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} pristupao brisanju žanra: {genreDto.Name}");
                return View(viewModel);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju žanra za brisanje {id}: {ex.Message}");
                return NotFound();
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var genreDto = await _genreService.GetGenreByIdAsync(id);
                var genreName = genreDto?.Name ?? $"ID {id}";

                var result = await _genreService.DeleteGenreAsync(id);
                
                if (result.Success)
                {
                    await _loggingService.LogInfoAsync($"Admin {GetCurrentUsername()} obrisao žanr: {genreName}");
                    TempData["SuccessMessage"] = result.Message ?? "Žanr je uspješno obrisan.";
                }
                else
                {
                    await _loggingService.LogWarningAsync($"Admin {GetCurrentUsername()} pokušao obrisati žanr {genreName}: {result.Message}");
                    TempData["ErrorMessage"] = result.Message ?? "Žanr se ne može obrisati jer je povezan s igrama.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri brisanju žanra: {ex.Message}");
                TempData["ErrorMessage"] = "Došlo je do greške prilikom brisanja žanra.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}