using AutoMapper;
using GameTracker.DataAccess.Interfaces;
using GameTracker.Common.Interfaces;
using GameTracker.Common.DTOs;
using GameTracker.DataAccess.Models;
using GameTracker.Business.Interfaces;

namespace GameTracker.Business.Services
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepository _genreRepository;
        private readonly IMapper _mapper;
        private readonly ILoggingService _loggingService;

        public GenreService(
            IGenreRepository genreRepository,
            IMapper mapper,
            ILoggingService loggingService)
        {
            _genreRepository = genreRepository;
            _mapper = mapper;
            _loggingService = loggingService;
        }

        public async Task<IEnumerable<GenreDto>> GetAllGenresAsync()
        {
            try
            {
                var genres = await _genreRepository.GetGenresWithCountAsync();
                return _mapper.Map<IEnumerable<GenreDto>>(genres);
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju žanrova: {ex.Message}");
                throw;
            }
        }

        public async Task<GenreDto?> GetGenreByIdAsync(int id)
        {
            try
            {
                var genre = await _genreRepository.GetGenreWithGamesAsync(id);
                return genre != null ? _mapper.Map<GenreDto>(genre) : null;
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri dohvaćanju žanra s ID {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<GenreDto> CreateGenreAsync(GenreCreateDto genreCreateDto)
        {
            try
            {
                if (await _genreRepository.NameExistsAsync(genreCreateDto.Name))
                {
                    throw new InvalidOperationException($"Žanr s nazivom '{genreCreateDto.Name}' već postoji.");
                }

                var genre = _mapper.Map<Genre>(genreCreateDto);
                var createdGenre = await _genreRepository.AddAsync(genre);

                await _loggingService.LogInfoAsync($"Kreiran žanr putem servisa: {createdGenre.Name}");

                var genreWithDetails = await _genreRepository.GetGenreWithGamesAsync(createdGenre.Id);
                return _mapper.Map<GenreDto>(genreWithDetails) ?? throw new InvalidOperationException("Greška pri dohvaćanju kreiranog žanra.");
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri kreiranju žanra: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateGenreAsync(GenreUpdateDto genreUpdateDto)
        {
            try
            {
                if (await _genreRepository.NameExistsAsync(genreUpdateDto.Name, genreUpdateDto.Id))
                {
                    throw new InvalidOperationException($"Žanr s nazivom '{genreUpdateDto.Name}' već postoji.");
                }

                var existingGenre = await _genreRepository.GetByIdAsync(genreUpdateDto.Id);
                if (existingGenre == null) return false;

                _mapper.Map(genreUpdateDto, existingGenre);
                await _genreRepository.UpdateAsync(existingGenre);

                await _loggingService.LogInfoAsync($"Ažuriran žanr putem servisa: {existingGenre.Name}");
                return true;
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri ažuriranju žanra: {ex.Message}");
                throw;
            }
        }

        public async Task<DeleteResponseDto> DeleteGenreAsync(int id, bool force = false)
        {
            try
            {
                var genre = await _genreRepository.GetGenreWithGamesAsync(id);

                if (genre == null)
                {
                    return new DeleteResponseDto
                    {
                        Success = false,
                        Message = $"Žanr s ID {id} nije pronađen.",
                        AffectedCount = 0,
                        AffectedItems = new List<string>()
                    };
                }

                var affectedGames = genre.Games.ToList();
                var affectedGameNames = affectedGames.Select(g => g.Name).ToList();

                if (affectedGames.Any() && !force)
                {
                    return new DeleteResponseDto
                    {
                        Success = false,
                        Message = $"Ne možete obrisati žanr '{genre.Name}' jer ima {affectedGames.Count} povezanih igara. Koristite 'force=true' za prisilno brisanje.",
                        AffectedCount = affectedGames.Count,
                        AffectedItems = affectedGameNames
                    };
                }



                var genreName = genre.Name;
                await _genreRepository.DeleteAsync(id);

                await _loggingService.LogInfoAsync($"Obrisan žanr putem servisa: {genreName}");

                return new DeleteResponseDto
                {
                    Success = true,
                    Message = $"Žanr '{genreName}' je uspješno obrisan.",
                    AffectedCount = affectedGames.Count,
                    AffectedItems = affectedGameNames
                };
            }
            catch (Exception ex)
            {
                await _loggingService.LogErrorAsync($"Greška pri brisanju žanra: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> GenreNameExistsAsync(string name, int? excludeId = null)
        {
            return await _genreRepository.NameExistsAsync(name, excludeId);
        }
    }
}