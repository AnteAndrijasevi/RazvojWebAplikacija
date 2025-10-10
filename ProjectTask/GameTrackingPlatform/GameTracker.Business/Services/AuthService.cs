using GameTracker.DataAccess.Interfaces;
using GameTracker.Common.Interfaces;
using GameTracker.Common.DTOs;
using GameTracker.DataAccess.Models;
using GameTracker.Business.Interfaces;
using AutoMapper;

namespace GameTracker.Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly ILoggingService _loggingService;
        private readonly IMapper _mapper;

        public AuthService(
            IUserRepository userRepository,
            IJwtService jwtService,
            ILoggingService loggingService,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _loggingService = loggingService;
            _mapper = mapper;
        }

        public async Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto)
        {
            try
            {
                if (await _userRepository.UsernameExistsAsync(registerDto.Username))
                {
                    return null;
                }

                if (await _userRepository.EmailExistsAsync(registerDto.Email))
                {
                    return null;
                }

                var userEntity = _mapper.Map<User>(registerDto);
                userEntity.PasswordHash = HashPassword(registerDto.Password);
                userEntity.CreatedDate = DateTime.Now;

                var createdUser = await _userRepository.AddAsync(userEntity);
                var userDto = _mapper.Map<UserDto>(createdUser);
                var token = _jwtService.GenerateToken(userDto);

                await _loggingService.LogInfoAsync($"Registriran novi korisnik: {createdUser.Username}");

                return new AuthResponseDto
                {
                    Token = token,
                    Username = createdUser.Username,
                    Email = createdUser.Email,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(60)
                };
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri registraciji: {ex.Message}");
                return null;
            }
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
        {
            try
            {
                var userEntity = await _userRepository.GetByUsernameAsync(loginDto.Username);

                if (userEntity == null)
                {
                    await _loggingService.LogWarningAsync($"Korisnik '{loginDto.Username}' nije pronađen");
                    return null;
                }

                var passwordValid = VerifyPassword(loginDto.Password, userEntity.PasswordHash);

                if (!passwordValid)
                {
                    await _loggingService.LogWarningAsync($"Neispravna lozinka za korisnika: {loginDto.Username}");
                    return null;
                }

                var userDto = _mapper.Map<UserDto>(userEntity);
                var token = _jwtService.GenerateToken(userDto);

                await _loggingService.LogInfoAsync($"Uspješna prijava korisnika: {userEntity.Username}");

                return new AuthResponseDto
                {
                    Token = token,
                    Username = userEntity.Username,
                    Email = userEntity.Email,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(60)
                };
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri prijavi korisnika {loginDto.Username}: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    await _loggingService.LogWarningAsync($"Pokušaj promjene lozinke za nepostojećeg korisnika ID: {userId}");
                    return false;
                }

                if (!VerifyPassword(changePasswordDto.CurrentPassword, user.PasswordHash))
                {
                    await _loggingService.LogWarningAsync($"Neispravna trenutna lozinka za korisnika: {user.Username}");
                    return false;
                }

                user.PasswordHash = HashPassword(changePasswordDto.NewPassword);
                await _userRepository.UpdateAsync(user);

                await _loggingService.LogInfoAsync($"Promijenjena je lozinka za korisnika: {user.Username} (ID: {user.Id})");
                return true;
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri promjeni lozinke za korisnika ID {userId}: {ex.Message}");
                return false;
            }
        }

        public async Task<UserDto?> GetUserByIdAsync(int userId)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(userId);
                return user != null ? _mapper.Map<UserDto>(user) : null;
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju korisnika ID {userId}: {ex.Message}");
                return null;
            }
        }

        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, BCrypt.Net.BCrypt.GenerateSalt());
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }

        public async Task<bool> UpdateUserProfileAsync(int userId, UpdateUserProfileDto updateDto)
{
    try
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            await _loggingService.LogWarningAsync($"Pokušaj ažuriranja profila za nepostojećeg korisnika ID: {userId}");
            return false;
        }

        if (await _userRepository.EmailExistsAsync(updateDto.Email, userId))
        {
            await _loggingService.LogWarningAsync($"Pokušaj ažuriranja profila s postojećim emailom: {updateDto.Email}");
            return false;
        }

        user.Email = updateDto.Email;
        user.FirstName = updateDto.FirstName?.Trim();
        user.LastName = updateDto.LastName?.Trim();
        user.PhoneNumber = updateDto.PhoneNumber?.Trim();

        await _userRepository.UpdateAsync(user);

        await _loggingService.LogInfoAsync($"Ažuriran profil korisnika: {user.Username} (ID: {user.Id})");
        return true;
    }
    catch (Exception ex)
    {
        await _loggingService.LogErrorAsync($"Greška pri ažuriranju profila korisnika ID {userId}: {ex.Message}");
        return false;
    }
}
    }
}
