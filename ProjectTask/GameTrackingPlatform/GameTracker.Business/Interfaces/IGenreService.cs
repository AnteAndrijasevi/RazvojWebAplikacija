
using GameTracker.Common.DTOs;

namespace GameTracker.Business.Interfaces
{
    

    public interface IGenreService
    {
        Task<IEnumerable<GenreDto>> GetAllGenresAsync();
        Task<GenreDto?> GetGenreByIdAsync(int id);
        Task<GenreDto> CreateGenreAsync(GenreCreateDto genreCreateDto);
        Task<bool> UpdateGenreAsync(GenreUpdateDto genreUpdateDto);
        Task<DeleteResponseDto> DeleteGenreAsync(int id, bool force = false);
        Task<bool> GenreNameExistsAsync(string name, int? excludeId = null);
    }
}