using System.ComponentModel.DataAnnotations;
using GameTrackerWeb.Validation;



namespace GameTrackerWeb.Models
{
    public class GameTypeViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Naziv tipa igre")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Broj igara")]
        public int GameCount { get; set; }

        [Display(Name = "Igre")]
        public virtual ICollection<SimpleGameViewModel> Games { get; set; } = new List<SimpleGameViewModel>();
    }
}      