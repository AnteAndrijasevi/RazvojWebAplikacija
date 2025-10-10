using AutoMapper;
using GameTracker.DataAccess.Interfaces;
using GameTracker.Common.Interfaces;
using GameTracker.Common.DTOs;
using GameTracker.DataAccess.Models;
using GameTracker.Business.Interfaces;

namespace GameTracker.Business.Services
{
    public class GameTypeService : IGameTypeService
    {
        private readonly IGameTypeRepository _gameTypeRepository;
        private readonly IMapper _mapper;
        private readonly ILoggingService _loggingService;

        public GameTypeService(
            IGameTypeRepository gameTypeRepository,
            IMapper mapper,
            ILoggingService loggingService)
        {
            _gameTypeRepository = gameTypeRepository;
            _mapper = mapper;
            _loggingService = loggingService;
        }

        public async Task<IEnumerable<GameTypeDto>> GetAllGameTypesAsync()
        {
            try
            {
                var gameTypes = await _gameTypeRepository.GetGameTypesWithCountAsync();
                return _mapper.Map<IEnumerable<GameTypeDto>>(gameTypes);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju tipova igara: {ex.Message}");
                throw;
            }
        }

        public async Task<GameTypeDto?> GetGameTypeByIdAsync(int id)
        {
            try
            {
                var gameType = await _gameTypeRepository.GetGameTypeWithGamesAsync(id);
                return gameType != null ? _mapper.Map<GameTypeDto>(gameType) : null;
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju tipa igre s ID {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<GameTypeDto> CreateGameTypeAsync(GameTypeCreateDto gameTypeCreateDto)
        {
            try
            {
                if (await _gameTypeRepository.NameExistsAsync(gameTypeCreateDto.Name))
                {
                    throw new InvalidOperationException($"Tip igre s nazivom '{gameTypeCreateDto.Name}' već postoji.");
                }

                var gameType = _mapper.Map<GameType>(gameTypeCreateDto);
                var createdGameType = await _gameTypeRepository.AddAsync(gameType);

                await _loggingService.LogInfoAsync($"Kreiran tip igre putem servisa: {createdGameType.Name}");

                return _mapper.Map<GameTypeDto>(createdGameType);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri kreiranju tipa igre: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateGameTypeAsync(GameTypeUpdateDto gameTypeUpdateDto)
        {
            try
            {
                if (await _gameTypeRepository.NameExistsAsync(gameTypeUpdateDto.Name, gameTypeUpdateDto.Id))
                {
                    throw new InvalidOperationException($"Tip igre s nazivom '{gameTypeUpdateDto.Name}' već postoji.");
                }

                var existingGameType = await _gameTypeRepository.GetByIdAsync(gameTypeUpdateDto.Id);
                if (existingGameType == null) return false;

                _mapper.Map(gameTypeUpdateDto, existingGameType);
                await _gameTypeRepository.UpdateAsync(existingGameType);

                await _loggingService.LogInfoAsync($"Ažuriran tip igre putem servisa: {existingGameType.Name}");
                return true;
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri ažuriranju tipa igre: {ex.Message}");
                throw;
            }
        }

public async Task<DeleteResponseDto> DeleteGameTypeAsync(int id, bool force = false)
{
    try
    {
        var (success, movedCount, movedNames) = await _gameTypeRepository.SafeDeleteAsync(id);

        if (!success)
        {
            return new DeleteResponseDto
            {
                Success = false,
                Message = $"Tip igre s ID {id} nije pronađen ili se dogodila greška prilikom brisanja.",
                AffectedCount = 0,
                AffectedItems = new List<string>()
            };
        }

        if (movedCount > 0)
        {
            await _loggingService.LogInfoAsync($"Premješteno je {movedCount} igara na 'Unknown' GameType prije brisanja ID: {id}");
        }

        await _loggingService.LogInfoAsync($"Obrisan tip igre putem servisa: ID {id}");

        return new DeleteResponseDto
        {
            Success = true,
            Message = movedCount > 0 
                ? $"Tip igre je uspješno obrisan. {movedCount} igara je premješteno na 'Unknown' tip."
                : "Tip igre je uspješno obrisan.",
            AffectedCount = movedCount,
            AffectedItems = movedNames
        };
    }
    catch (Exception ex)
    {
        await _loggingService.LogErrorAsync($"Greška pri brisanju tipa igre: {ex.Message}");
        throw;
    }
}

        public async Task<bool> GameTypeNameExistsAsync(string name, int? excludeId = null)
        {
            return await _gameTypeRepository.NameExistsAsync(name, excludeId);
        }
    }
}