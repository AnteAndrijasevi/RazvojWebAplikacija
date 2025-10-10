namespace GameTracker.Common.DTOs
{
    public class DeleteResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int AffectedCount { get; set; }
        public List<string> AffectedItems { get; set; } = new List<string>();
    }
}
