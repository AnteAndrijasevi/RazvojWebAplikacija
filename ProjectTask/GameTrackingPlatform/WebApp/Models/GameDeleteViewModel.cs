using System.ComponentModel.DataAnnotations;

namespace GameTrackerWeb.Models
{
    public class GameDeleteViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Naziv igre")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Opis")]
        public string? Description { get; set; }

        [Display(Name = "Datum izlaska")]
        [DataType(DataType.Date)]
        public DateTime? ReleaseDate { get; set; }

        [Display(Name = "Izdavač")]
        public string? Publisher { get; set; }

        [Display(Name = "Tip igre")]
        public string GameTypeName { get; set; } = string.Empty;

        [Display(Name = "Žanrovi")]
        public List<string> GenreNames { get; set; } = new List<string>();

        [Display(Name = "Broj recenzija")]
        public int ReviewCount { get; set; }

        public bool HasReviews => ReviewCount > 0;
    }
}
