using Microsoft.AspNetCore.Mvc;
using GameTracker.Common.Interfaces;
using GameTracker.Business.Interfaces;
using GameTrackerWeb.Models;
using AutoMapper;

namespace GameTrackerWeb.Controllers
{
    [RequireLogin]
    public class ProfileController : BaseController
    {
        private readonly IAuthService _authService;
        private readonly IMapper _mapper;

        public ProfileController(
            IAuthService authService,
            IMapper mapper,
            ILoggingService loggingService)
            : base(loggingService)
        {
            _authService = authService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (!currentUserId.HasValue)
                {
                    return RedirectToAction("Login", "Account");
                }

                var userDto = await _authService.GetUserByIdAsync(currentUserId.Value);
                if (userDto == null)
                {
                    await _loggingService.LogWarningAsync($"Korisnik s ID {currentUserId} nije pronađen");
                    return RedirectToAction("Login", "Account");
                }

                var viewModel = new UserProfileViewModel
                {
                    Id = userDto.Id,
                    Username = userDto.Username,
                    Email = userDto.Email,
                    FirstName = userDto.FirstName,
                    LastName = userDto.LastName,
                    PhoneNumber = userDto.PhoneNumber,
                    CreatedDate = userDto.CreatedDate
                };

                await _loggingService.LogInfoAsync($"Korisnik {userDto.Username} je pristupio svojem profilu");
                return View(viewModel);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju profila: {ex.Message}");
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] UpdateProfileDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(x => x.Value != null && x.Value.Errors.Count > 0) // Null check dodany
                        .ToDictionary(
                            kvp => kvp.Key,
                            kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray() // Null-forgiving operator
                        );

                    return Json(new { success = false, message = "Podaci nisu valjani", errors = errors });
                }

                var currentUserId = GetCurrentUserId();
                if (!currentUserId.HasValue)
                {
                    return Json(new { success = false, message = "Korisnik nije prijavljen" });
                }

                var updateDto = new UpdateUserProfileDto
                {
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    PhoneNumber = model.PhoneNumber
                };

                var success = await _authService.UpdateUserProfileAsync(currentUserId.Value, updateDto);

                if (success)
                {
                    await _loggingService.LogInfoAsync($"Korisnik ID {currentUserId} je uspješno ažurirao svoj profil");
                    return Json(new { success = true, message = "Profil je uspješno ažuriran" });
                }
                else
                {
                    return Json(new { success = false, message = "Email adresa već postoji ili je došlo do greške" });
                }
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri ažuriranju profila: {ex.Message}");
                return Json(new { success = false, message = "Došlo je do greške prilikom ažuriranja profila" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetData()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (!currentUserId.HasValue)
                {
                    return Json(new { success = false, message = "Korisnik nije prijavljen" });
                }

                var userDto = await _authService.GetUserByIdAsync(currentUserId.Value);
                if (userDto == null)
                {
                    return Json(new { success = false, message = "Korisnik nije pronađen" });
                }

                var data = new
                {
                    success = true,
                    data = new
                    {
                        email = userDto.Email,
                        firstName = userDto.FirstName,
                        lastName = userDto.LastName,
                        phoneNumber = userDto.PhoneNumber
                    }
                };

                return Json(data);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju podataka profila: {ex.Message}");
                return Json(new { success = false, message = "Došlo je do greške" });
            }
        }
    }
}