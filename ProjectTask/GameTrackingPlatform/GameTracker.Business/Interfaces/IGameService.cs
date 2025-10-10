using GameTracker.Common.DTOs;

namespace GameTracker.Business.Interfaces
{
    public interface IGameService
    {
        Task<IEnumerable<GameDto>> GetAllGamesAsync();
        Task<GameDto?> GetGameByIdAsync(int id);
        Task<IEnumerable<GameDto>> SearchGamesAsync(string? name, int? gameTypeId);
        Task<GameDto> CreateGameAsync(GameCreateDto gameCreateDto);
        Task<bool> UpdateGameAsync(GameUpdateDto gameUpdateDto);
        Task<bool> DeleteGameAsync(int id);
        Task<bool> GameNameExistsAsync(string name, int? excludeId = null);
        Task<PagedResult<GameDto>> GetPagedGamesAsync(int page, int pageSize, string? searchName = null, int? gameTypeFilter = null);
    }

    public interface IGameTypeService
    {
        Task<IEnumerable<GameTypeDto>> GetAllGameTypesAsync();
        Task<GameTypeDto?> GetGameTypeByIdAsync(int id);
        Task<GameTypeDto> CreateGameTypeAsync(GameTypeCreateDto gameTypeCreateDto);
        Task<bool> UpdateGameTypeAsync(GameTypeUpdateDto gameTypeUpdateDto);
        Task<DeleteResponseDto> DeleteGameTypeAsync(int id, bool force = false);
        Task<bool> GameTypeNameExistsAsync(string name, int? excludeId = null);
    }


}