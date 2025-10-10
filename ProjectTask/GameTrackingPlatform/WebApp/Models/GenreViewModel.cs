using System.ComponentModel.DataAnnotations;
using GameTrackerWeb.Validation;

namespace GameTrackerWeb.Models
{
    public class GenreViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Naziv žanra")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Broj igara")]
        public int GameCount { get; set; }
    }

    public class GenreCreateViewModel
    {
        [Required(ErrorMessage = "Naziv žanra je obavezan")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Naziv mora biti između 2 i 100 znakova")]
        [UniqueGenreName]
        [Display(Name = "Naziv žanra")]
        public string Name { get; set; } = string.Empty;
    }

    public class GenreEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Naziv žanra je obavezan")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Naziv mora biti između 2 i 100 znakova")]
        [UniqueGenreName]
        [Display(Name = "Naziv žanra")]
        public string Name { get; set; } = string.Empty;
    }

    public class GenreDeleteViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Naziv žanra")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Broj igara")]
        public int GameCount { get; set; }

        public bool CanDelete => GameCount == 0;
    }

    public class GenreDisplayViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}