using System.ComponentModel.DataAnnotations;

namespace GameTrackerWeb.Models
{
    public class GameTypeDeleteViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Naziv tipa igre")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Broj povezanih igara")]
        public int GameCount { get; set; }

        [Display(Name = "Povezane igre")]
        public List<string> GameNames { get; set; } = new List<string>();

        public bool HasGames => GameCount > 0;
    }
}