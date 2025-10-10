using AutoMapper;
using GameTracker.Common.Interfaces;
using GameTracker.Common.DTOs;
using GameTracker.DataAccess.Models;
using GameTracker.DataAccess.Interfaces;
using GameTracker.Business.Interfaces;

namespace GameTracker.Business.Services
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _gameRepository;
        private readonly IGameTypeRepository _gameTypeRepository;
        private readonly IGenreRepository _genreRepository;
        private readonly IMapper _mapper;
        private readonly ILoggingService _loggingService;

        public GameService(
            IGameRepository gameRepository,
            IGameTypeRepository gameTypeRepository,
            IGenreRepository genreRepository,
            IMapper mapper,
            ILoggingService loggingService)
        {
            _gameRepository = gameRepository;
            _gameTypeRepository = gameTypeRepository;
            _genreRepository = genreRepository;
            _mapper = mapper;
            _loggingService = loggingService;
        }

        public async Task<IEnumerable<GameDto>> GetAllGamesAsync()
        {
            var games = await _gameRepository.GetGamesWithDetailsAsync();
            return _mapper.Map<IEnumerable<GameDto>>(games);
        }

        public async Task<GameDto?> GetGameByIdAsync(int id)
        {
            var game = await _gameRepository.GetGameWithDetailsAsync(id);
            return game != null ? _mapper.Map<GameDto>(game) : null;
        }

        public async Task<IEnumerable<GameDto>> SearchGamesAsync(string? name, int? gameTypeId)
        {
            var games = await _gameRepository.SearchGamesAsync(name, gameTypeId);
            return _mapper.Map<IEnumerable<GameDto>>(games);
        }

        public async Task<PagedResult<GameDto>> GetPagedGamesAsync(int page, int pageSize, string? searchName = null, int? gameTypeFilter = null)
        {
            var pagedResult = await _gameRepository.GetPagedGamesAsync(page, pageSize, searchName, gameTypeFilter);
            
            return new PagedResult<GameDto>
            {
                Items = _mapper.Map<List<GameDto>>(pagedResult.Items),
                TotalCount = pagedResult.TotalCount,
                Page = pagedResult.Page,
                PageSize = pagedResult.PageSize
            };
        }

public async Task<GameDto> CreateGameAsync(GameCreateDto gameCreateDto)
{
    if (await _gameRepository.GameNameExistsAsync(gameCreateDto.Name))
    {
        throw new InvalidOperationException($"Igra s nazivom '{gameCreateDto.Name}' već postoji.");
    }

    if (!await _gameTypeRepository.ExistsAsync(gameCreateDto.GameTypeId))
    {
        throw new InvalidOperationException($"GameType s id={gameCreateDto.GameTypeId} ne postoji.");
    }

    if (gameCreateDto.GenreIds != null && gameCreateDto.GenreIds.Any())
    {
        foreach (var genreId in gameCreateDto.GenreIds)
        {
            if (!await _genreRepository.ExistsAsync(genreId))
            {
                throw new InvalidOperationException($"Žanr s id={genreId} ne postoji.");
            }
        }
    }

    var game = _mapper.Map<Game>(gameCreateDto);
    
    var createdGame = await _gameRepository.AddGameWithGenresAsync(game, gameCreateDto.GenreIds ?? new List<int>());

    await _loggingService.LogInfoAsync($"Kreirana igra putem servisa: {createdGame.Name} s {gameCreateDto.GenreIds?.Count ?? 0} žanrova");
    
    return _mapper.Map<GameDto>(createdGame) ?? throw new InvalidOperationException("Greška pri dohvaćanju kreirane igre.");
}


public async Task<bool> UpdateGameAsync(GameUpdateDto gameUpdateDto)
{
    if (await _gameRepository.GameNameExistsAsync(gameUpdateDto.Name, gameUpdateDto.Id))
    {
        throw new InvalidOperationException($"Igra s nazivom '{gameUpdateDto.Name}' već postoji.");
    }

    var existingGame = await _gameRepository.GetByIdAsync(gameUpdateDto.Id);
    if (existingGame == null) return false;

    if (!await _gameTypeRepository.ExistsAsync(gameUpdateDto.GameTypeId))
    {
        throw new InvalidOperationException($"GameType s id={gameUpdateDto.GameTypeId} ne postoji.");
    }

    if (gameUpdateDto.GenreIds != null && gameUpdateDto.GenreIds.Any())
    {
        foreach (var genreId in gameUpdateDto.GenreIds)
        {
            if (!await _genreRepository.ExistsAsync(genreId))
            {
                throw new InvalidOperationException($"Žanr s id={genreId} ne postoji.");
            }
        }
    }

    _mapper.Map(gameUpdateDto, existingGame);
    await _gameRepository.UpdateAsync(existingGame);

    await _gameRepository.UpdateGameGenresAsync(gameUpdateDto.Id, gameUpdateDto.GenreIds ?? new List<int>());
    
    await _loggingService.LogInfoAsync($"Ažurirana igra putem servisa: {existingGame.Name} s {gameUpdateDto.GenreIds?.Count ?? 0} žanrova");
    return true;
}

        public async Task<bool> DeleteGameAsync(int id)
        {
            var game = await _gameRepository.GetByIdAsync(id);
            if (game == null) return false;

            var gameName = game.Name;
            await _gameRepository.DeleteAsync(id);

            await _loggingService.LogInfoAsync($"Obrisana igra putem servisa: {gameName}");
            return true;
        }

        public async Task<bool> GameNameExistsAsync(string name, int? excludeId = null)
        {
            return await _gameRepository.GameNameExistsAsync(name, excludeId);
        }
    }
}
