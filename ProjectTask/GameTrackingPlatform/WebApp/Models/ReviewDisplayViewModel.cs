using System.ComponentModel.DataAnnotations;

namespace GameTrackerWeb.Models
{
    public class ReviewDisplayViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Korisnik")]
        public string Username { get; set; } = string.Empty;

        [Display(Name = "Ocjena")]
        public int? Rating { get; set; }

        [Display(Name = "Recenzija")]
        public string? Review { get; set; }

        [Display(Name = "Odobreno")]
        public bool? IsApproved { get; set; }

        [Display(Name = "Datum")]
        [DataType(DataType.DateTime)]
        public DateTime CreatedDate { get; set; }
    }

}