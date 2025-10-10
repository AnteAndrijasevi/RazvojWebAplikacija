using System.ComponentModel.DataAnnotations;
using GameTrackerWeb.Validation;



namespace GameTrackerWeb.Models
{
    public class GameCreateViewModel
    {
        [Required(ErrorMessage = "Naziv igre je obavezan")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Naziv mora biti između 2 i 200 znakova")]
        [UniqueGameName]
        [Display(Name = "Naziv igre")]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Opis ne može biti duži od 1000 znakova")]
        [Display(Name = "Opis igre")]
        public string? Description { get; set; }

        [Display(Name = "Datum izlaska")]
        [DataType(DataType.Date)]
        public DateTime? ReleaseDate { get; set; }

        [StringLength(200, ErrorMessage = "Naziv izdavača ne može biti duži od 200 znakova")]
        [Display(Name = "Izdavač")]
        public string? Publisher { get; set; }

        [Required(ErrorMessage = "Tip igre je obavezan")]
        [Display(Name = "Tip igre")]
        public int GameTypeId { get; set; }

        [Display(Name = "Žanrovi")]
        public List<int> SelectedGenreIds { get; set; } = new List<int>();
    }


}