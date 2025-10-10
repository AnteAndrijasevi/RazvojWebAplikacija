using System.ComponentModel.DataAnnotations;

namespace GameTracker.Common.DTOs
{
    public class GameTypeDto
    {
        public int Id { get; set; }

        [Display(Name = "Naziv tipa igre")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Broj igara")]
        public int GameCount { get; set; }

        public List<SimpleGameDto> Games { get; set; } = new List<SimpleGameDto>();
    }
}
        