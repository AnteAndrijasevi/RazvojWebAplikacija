namespace GameTracker.Common.DTOs

{
    public class LogDto
    {
        public int Id { get; set; }
        public DateTime? Timestamp { get; set; }
        public string Level { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
