using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using GameTracker.DataAccess.Data;
using GameTracker.Common.Interfaces;
using GameTracker.Common.DTOs;
using GameTracker.Business.Interfaces;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILoggingService _loggingService;

        public AuthController(IAuthService authService, ILoggingService loggingService)
        {
            _authService = authService;
            _loggingService = loggingService;
        }

     
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto registerDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await _loggingService.LogWarningAsync("Neispravni podaci za registraciju korisnika.");
                    return BadRequest(ModelState);
                }

                var result = await _authService.RegisterAsync(registerDto);

                if (result == null)
                {
                    await _loggingService.LogWarningAsync($"Neuspješna registracija - korisničko ime ili email već postoji: {registerDto.Username}");
                    return BadRequest("Korisničko ime ili email već postoji.");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri registraciji: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom registracije.");
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await _loggingService.LogWarningAsync("Neispravni podaci za prijavu korisnika.");
                    return BadRequest(ModelState);
                }

                var result = await _authService.LoginAsync(loginDto);

                if (result == null)
                {
                    return Unauthorized("Neispravno korisničko ime ili lozinka.");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri prijavi: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom prijave.");
            }
        }


        [HttpPost("changepassword")]
        [Authorize]
        public async Task<ActionResult> ChangePassword(ChangePasswordDto changePasswordDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await _loggingService.LogWarningAsync("Neispravni podaci za promjenu lozinke.");
                    return BadRequest(ModelState);
                }

                var userIdClaim = User.FindFirst("userId")?.Value;
                if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
                {
                    await _loggingService.LogWarningAsync("Neispravni korisnik za promjenu lozinke.");
                    return Unauthorized("Neispravni korisnik.");
                }

                var result = await _authService.ChangePasswordAsync(userId, changePasswordDto);

                if (!result)
                {
                    return BadRequest("Neispravna trenutna lozinka ili greška pri promjeni.");
                }

                return Ok(new { message = "Lozinka je uspješno promijenjena." });
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri promjeni lozinke: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom promjene lozinke.");
            }
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            try
            {
                var userIdClaim = User.FindFirst("userId")?.Value;
                if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
                {
                    return Unauthorized("Neispravni korisnik.");
                }

                var user = await _authService.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return NotFound("Korisnik nije pronađen.");
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju korisničkih informacija: {ex.Message}");
                return StatusCode(500, "Došlo je do greške prilikom dohvaćanja korisničkih informacija.");
            }
        }

        [HttpGet("test")]
        [Authorize]
        public async Task<ActionResult> TestAuth()
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value;
            var userId = User.FindFirst("userId")?.Value;

            await _loggingService.LogInfoAsync($"Test autentifikacije za korisnika: {username} (ID: {userId})");

            return Ok(new
            {
                message = "Autentifikacija uspješna!",
                username = username,
                userId = userId,
                timestamp = DateTime.Now
            });
        }

        [HttpGet("debug-token")]
        [Authorize]
        public ActionResult DebugToken()
        {
            try
            {
                var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
                var authHeader = Request.Headers["Authorization"].FirstOrDefault();

                return Ok(new
                {
                    message = "JWT token je valjan!",
                    authorizationHeader = authHeader,
                    claims = claims,
                    userIdentity = User.Identity?.Name,
                    isAuthenticated = User.Identity?.IsAuthenticated ?? false,
                    timestamp = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}