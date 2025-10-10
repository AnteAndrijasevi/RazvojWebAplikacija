using System.ComponentModel.DataAnnotations;

namespace GameTracker.Common.DTOs
{
    public class GameTypeCreateDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
    }

}
