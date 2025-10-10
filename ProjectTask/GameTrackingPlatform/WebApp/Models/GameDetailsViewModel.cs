// GameTrackerWeb/Models/GameDetailsViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace GameTrackerWeb.Models
{
    public class GameDetailsViewModel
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

        [Display(Name = "Prosječna ocjena")]
        public double AverageRating { get; set; }

        [Display(Name = "Broj recenzija")]
        public int ReviewCount { get; set; }

        public bool CanReview { get; set; }
        public bool HasUserReview { get; set; }
        public int? UserRating { get; set; }
        public string? UserReviewText { get; set; }

        public List<SimpleReviewViewModel> Reviews { get; set; } = new List<SimpleReviewViewModel>();
    }
    public class SimpleReviewViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Korisnik")]
        public string Username { get; set; } = string.Empty;

        [Display(Name = "Ocjena")]
        public int? Rating { get; set; }

        [Display(Name = "Recenzija")]
        public string? ReviewText { get; set; }

        [Display(Name = "Datum")]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Odobreno")]
        public bool IsApproved { get; set; }
    }





    public class GameDetailsPageViewModel
    {
        public GameDetailsViewModel Game { get; set; } = new();

        public List<string> GenreList { get; set; } = new();

        public List<ReviewSummaryViewModel> RecentReviews { get; set; } = new();

        public string GameTypeName { get; set; } = string.Empty;
    }

        public class ReviewSummaryViewModel
    {
        public int Id { get; set; }
        
        [Display(Name = "Korisnik")]
        public string Username { get; set; } = string.Empty;
        
        [Display(Name = "Ocjena")]
        public int? Rating { get; set; }
        
        [Display(Name = "Kratka recenzija")]
        public string? ShortReviewText { get; set; }
        
        [Display(Name = "Datum")]
        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; }
        
        public bool IsApproved { get; set; }
    }

    public class GameTypeDisplayViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Naziv tipa igre")]
        public string Name { get; set; } = string.Empty;
    }

    public class GameGenreDisplayViewModel
    {
        public int Id { get; set; }
        
        [Display(Name = "Naziv žanra")]
        public string Name { get; set; } = string.Empty;
        
        public GenreDisplayViewModel Genre { get; set; } = new GenreDisplayViewModel();
    }





    public class UserDisplayViewModel
    {
        public int Id { get; set; }
        
        [Display(Name = "Korisničko ime")]
        public string Username { get; set; } = string.Empty;
    }
}