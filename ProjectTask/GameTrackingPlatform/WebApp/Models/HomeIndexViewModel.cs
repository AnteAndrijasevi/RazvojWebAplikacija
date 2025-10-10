using System.ComponentModel.DataAnnotations;

namespace GameTrackerWeb.Models
{
    public class HomeIndexViewModel
    {
        [Display(Name = "Popularne igre")]
        public List<SimpleGameDisplayViewModel> PopularGames { get; set; } = new List<SimpleGameDisplayViewModel>();

        [Display(Name = "Najnovije igre")]
        public List<SimpleGameDisplayViewModel> LatestGames { get; set; } = new List<SimpleGameDisplayViewModel>();

        [Display(Name = "Statistike platforme")]
        public PlatformStatsViewModel Stats { get; set; } = new PlatformStatsViewModel();
    }

       public class SimpleGameDisplayViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Naziv igre")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Tip igre")]
        public string GameTypeName { get; set; } = string.Empty;

        [Display(Name = "Prosječna ocjena")]
        public double AverageRating { get; set; }

        [Display(Name = "Broj recenzija")]
        public int ReviewCount { get; set; }

        [Display(Name = "Datum izlaska")]
        [DataType(DataType.Date)]
        public DateTime? ReleaseDate { get; set; }

        [Display(Name = "Žanrovi")]
        public string GenreNames { get; set; } = string.Empty;
    }

    public class GameDisplayViewModel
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
    }

    public class PlatformStatsViewModel
    {
        [Display(Name = "Ukupno igara")]
        public int TotalGames { get; set; }

        [Display(Name = "Ukupno recenzija")]
        public int TotalReviews { get; set; }

        [Display(Name = "Ukupno žanrova")]
        public int TotalGenres { get; set; }

        [Display(Name = "Prosječna ocjena")]
        public double AverageRating { get; set; }
    }

}