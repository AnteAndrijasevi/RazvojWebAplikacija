using System.ComponentModel.DataAnnotations;
namespace GameTracker.Common.DTOs
{
    public class AddReviewDto
    {
        [Required(ErrorMessage = "Igra je obavezna")]
        public int GameId { get; set; }

        [Required(ErrorMessage = "Ocjena je obavezna")]
        [Range(1, 10, ErrorMessage = "Ocjena mora biti između 1 i 10")]
        [Display(Name = "Ocjena (1-10)")]
        public int? Rating { get; set; }

        [StringLength(2000, ErrorMessage = "Recenzija ne može biti duža od 2000 znakova")]
        [Display(Name = "Vaša recenzija")]
        public string? Review { get; set; }
    }
}