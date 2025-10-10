using System.ComponentModel.DataAnnotations;

namespace GameTracker.Common.DTOs
{
    public class UserReviewDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int GameId { get; set; }

        [Display(Name = "Korisnik")]
        public string Username { get; set; } = string.Empty;

        [Display(Name = "Igra")]
        public string GameName { get; set; } = string.Empty;

        [Display(Name = "Ocjena")]
        public int? Rating { get; set; }

        [Display(Name = "Recenzija")]
        public string? Review { get; set; }

        [Display(Name = "Status")]
        public bool IsApproved { get; set; }

        [Display(Name = "Datum kreiranja")]
        public DateTime CreatedDate { get; set; }
    }
}