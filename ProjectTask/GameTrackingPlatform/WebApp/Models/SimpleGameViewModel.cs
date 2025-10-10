using System.ComponentModel.DataAnnotations;

namespace GameTrackerWeb.Models
{
    public class SimpleGameViewModel
    {
        public int Id { get; set; }

    [Display(Name = "Naziv")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Izdavač")]
    public string? Publisher { get; set; }

    [Display(Name = "Datum izlaska")]
    [DataType(DataType.Date)]
    public DateTime? ReleaseDate { get; set; }
}

}