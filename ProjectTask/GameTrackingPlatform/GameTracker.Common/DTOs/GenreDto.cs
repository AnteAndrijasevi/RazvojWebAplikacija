namespace GameTracker.Common.DTOs
{
    public class GenreDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int GameCount { get; set; } 
        public List<SimpleGameDto> Games { get; set; } = new List<SimpleGameDto>();
    }
}
 