using System.ComponentModel.DataAnnotations;

namespace GameTracker.Common.DTOs
{
    public class GenreCreateDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
    }
}
