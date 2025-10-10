using System;
using System.Collections.Generic;

namespace GameTracker.DataAccess.Models;

public partial class UserGameReview
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int GameId { get; set; }

    public int? Rating { get; set; }

    public string? Review { get; set; }

    public bool? IsApproved { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual Game Game { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
