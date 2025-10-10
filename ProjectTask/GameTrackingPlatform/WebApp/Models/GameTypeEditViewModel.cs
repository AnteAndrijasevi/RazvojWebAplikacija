using System.ComponentModel.DataAnnotations;
using GameTrackerWeb.Validation;

namespace GameTrackerWeb.Models
{
    public class GameTypeEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Naziv tipa igre je obavezan")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Naziv mora biti između 2 i 100 znakova")]
        [UniqueGameTypeName]
        [Display(Name = "Naziv tipa igre")]
        public string Name { get; set; } = string.Empty;
    }
}
