using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GameTracker.Common.Interfaces;
using GameTracker.Common.DTOs;
using GameTracker.Business.Interfaces;
using GameTracker.DataAccess.Data;
using GameTrackerWeb.Models;

namespace GameTrackerWeb.Controllers
{
    public class AccountController : BaseController
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService, ILoggingService loggingService)
            : base(loggingService)
        {
            _authService = authService;
        }

        public IActionResult Login()
        {
            if (IsUserLoggedIn())
            {
                return RedirectBasedOnRole();
            }

            return View(new LoginViewModel()); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model) 
        {
            if (!ModelState.IsValid)
            {
                return View(model); 
            }

            try
            {
                var loginDto = new LoginDto
                {
                    Username = model.Username,
                    Password = model.Password
                };

                var result = await _authService.LoginAsync(loginDto);

                if (result != null)
                {
                    var userDetails = await _authService.GetUserByIdAsync(await GetUserIdByUsername(model.Username));
                    
                    if (userDetails != null)
                    {
                        SetUserSession(userDetails.Id, userDetails.Username, userDetails.Role);

                        await _loggingService.LogInfoAsync($"Uspješna MVC prijava korisnika: {userDetails.Username} (Role: {userDetails.Role})");

                        TempData["SuccessMessage"] = $"Dobrodošli, {userDetails.Username}!";
                        
                        return RedirectBasedOnRole();
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Neispravno korisničko ime ili lozinka.");
                    await _loggingService.LogWarningAsync($"Neuspješan pokušaj MVC prijave: {model.Username}");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Došlo je do greške prilikom prijave.");
                await _loggingService.LogErrorAsync($"Greška pri MVC prijavi: {ex.Message}");
            }

            return View(model); 
        }

        public IActionResult Register()
        {
            if (IsUserLoggedIn())
            {
                return RedirectBasedOnRole();
            }

            return View(new RegisterViewModel()); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var registerDto = new RegisterDto
                {
                    Username = model.Username,
                    Email = model.Email,
                    Password = model.Password,
                    ConfirmPassword = model.ConfirmPassword,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    PhoneNumber = model.PhoneNumber
                };

                var result = await _authService.RegisterAsync(registerDto);

                if (result != null)
                {
                    var userDetails = await _authService.GetUserByIdAsync(await GetUserIdByUsername(result.Username));
                    
                    if (userDetails != null)
                    {
                        SetUserSession(userDetails.Id, userDetails.Username, userDetails.Role);

                        await _loggingService.LogInfoAsync($"Uspješna registracija i prijava korisnika: {userDetails.Username} (Role: {userDetails.Role})");

                        TempData["SuccessMessage"] = "Uspješno ste se registrirali i prijavili!";
                        
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Korisničko ime ili email već postoji.");
                    await _loggingService.LogWarningAsync($"Neuspješna registracija: {model.Username}");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Došlo je do greške prilikom registracije.");
                await _loggingService.LogErrorAsync($"Greška pri registraciji: {ex.Message}");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var username = GetCurrentUsername();
            var role = GetCurrentUserRole();
            
            ClearUserSession();

            if (!string.IsNullOrEmpty(username))
            {
                await _loggingService.LogInfoAsync($"MVC odjava korisnika: {username} (Role: {role})");
            }

            TempData["InfoMessage"] = "Uspješno ste se odjavili.";
            return RedirectToAction("Index", "Home");
        }

        private IActionResult RedirectBasedOnRole()
        {
            var userRole = GetCurrentUserRole();
            
            return userRole switch
            {
                "Admin" => RedirectToAction("Index", "Game"), 
                "User" => RedirectToAction("Games", "Home"),  
                _ => RedirectToAction("Index", "Home")       
            };
        }

        private async Task<int> GetUserIdByUsername(string username)
        {
            using var scope = HttpContext.RequestServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<GamePlatformContext>();

            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == username);
            return user?.Id ?? 0;
        }
    }
}