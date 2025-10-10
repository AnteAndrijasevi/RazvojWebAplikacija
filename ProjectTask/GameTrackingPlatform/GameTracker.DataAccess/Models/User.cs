using System;
using System.Collections.Generic;

namespace GameTracker.DataAccess.Models;

public partial class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? PhoneNumber { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string Role { get; set; } = "User";

    public virtual ICollection<UserGameReview> UserGameReviews { get; set; } = new List<UserGameReview>();
    
    public bool IsAdmin => Role == "Admin";
    public bool IsUser => Role == "User";
}
