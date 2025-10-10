using System.ComponentModel.DataAnnotations;

namespace GameTrackerWeb.Models
{
    public class AdminReviewViewModel
    {
        public int Id { get; set; }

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
        [DataType(DataType.DateTime)]
        public DateTime CreatedDate { get; set; }

        public bool CanApprove => !IsApproved;
        public bool CanReject => IsApproved;
        public string StatusText => IsApproved ? "Odobreno" : "Na čekanju";
    }
}