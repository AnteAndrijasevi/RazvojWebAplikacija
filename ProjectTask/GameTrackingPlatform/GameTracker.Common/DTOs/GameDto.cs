using System.ComponentModel.DataAnnotations;

namespace GameTracker.Common.DTOs
{

    public class GameDto
    {
        public int Id { get; set; }

        [Display(Name = "Naziv igre")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Opis igre")]
        public string? Description { get; set; }

        [Display(Name = "Datum izlaska")]
        [DataType(DataType.Date)]
        public DateTime? ReleaseDate { get; set; }

        [Display(Name = "Izdavač")]
        public string? Publisher { get; set; }

        public int GameTypeId { get; set; }

        [Display(Name = "Tip igre")]
        public string GameTypeName { get; set; } = string.Empty;

        [Display(Name = "Žanrovi")]
        public List<GenreDto> Genres { get; set; } = new List<GenreDto>();
        
              [Display(Name = "Broj recenzija")]
        public int ReviewCount { get; set; }
    }
}
