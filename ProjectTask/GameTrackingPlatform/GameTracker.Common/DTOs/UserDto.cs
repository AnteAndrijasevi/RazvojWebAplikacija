namespace GameTracker.Common.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string Role { get; set; } = "User";

        public DateTime CreatedDate { get; set; }
        
        public bool IsAdmin => Role == "Admin";
        public bool IsUser => Role == "User";
    }
}
