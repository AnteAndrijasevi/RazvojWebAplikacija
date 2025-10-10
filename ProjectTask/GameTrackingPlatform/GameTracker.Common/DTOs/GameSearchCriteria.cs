using System.ComponentModel.DataAnnotations;

namespace GameTracker.Common.DTOs
{

    public class GameSearchCriteria
    {
        [Display(Name = "Pretraži po nazivu")]
        public string? SearchName { get; set; }

        [Display(Name = "Tip igre")]
        public int? GameTypeFilter { get; set; }

        [Display(Name = "Žanr")]
        public int? GenreFilter { get; set; }

        [Display(Name = "Izdavač")]
        public string? Publisher { get; set; }

        [Display(Name = "Datum izlaska od")]
        [DataType(DataType.Date)]
        public DateTime? ReleaseDateFrom { get; set; }

        [Display(Name = "Datum izlaska do")]
        [DataType(DataType.Date)]
        public DateTime? ReleaseDateTo { get; set; }

        [Display(Name = "Minimalna ocjena")]
        [Range(1, 10, ErrorMessage = "Ocjena mora biti između 1 i 10")]
        public double? MinRating { get; set; }

        [Display(Name = "Stranica")]
        [Range(1, int.MaxValue, ErrorMessage = "Stranica mora biti veća od 0")]
        public int Page { get; set; } = 1;

        [Display(Name = "Broj rezultata po stranici")]
        [Range(1, 100, ErrorMessage = "Broj rezultata mora biti između 1 i 100")]
        public int PageSize { get; set; } = 10;

        [Display(Name = "Sortiranje")]
        public GameSortOrder SortOrder { get; set; } = GameSortOrder.NameAsc;
    }

    /// <summary>
    /// Opcije sortiranja za igre
    /// </summary>
    public enum GameSortOrder
    {
        [Display(Name = "Naziv (A-Z)")]
        NameAsc,
        
        [Display(Name = "Naziv (Z-A)")]
        NameDesc,
        
        [Display(Name = "Datum izlaska (najnoviji)")]
        ReleaseDateDesc,
        
        [Display(Name = "Datum izlaska (najstariji)")]
        ReleaseDateAsc,
        
        [Display(Name = "Ocjena (najveća)")]
        RatingDesc,
        
        [Display(Name = "Ocjena (najmanja)")]
        RatingAsc,
        
        [Display(Name = "Broj recenzija (najviše)")]
        ReviewCountDesc
    }
}

// ===== ALTERNATIVNO: Jednostavnija verzija =====
/*
namespace GameTracker.Common.DTOs
{
    public class GameSearchCriteria
    {
        public string? SearchName { get; set; }
        public int? GameTypeFilter { get; set; }
        public int? GenreFilter { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
*/