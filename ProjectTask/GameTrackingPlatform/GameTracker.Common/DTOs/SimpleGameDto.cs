namespace GameTracker.Common.DTOs
{
    public class SimpleGameDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Publisher { get; set; }
        public DateTime? ReleaseDate { get; set; }
    }
}
 