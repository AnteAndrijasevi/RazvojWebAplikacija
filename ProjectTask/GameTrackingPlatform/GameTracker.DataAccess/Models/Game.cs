using System;
using System.Collections.Generic;

namespace GameTracker.DataAccess.Models;

public partial class Game
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? ReleaseDate { get; set; }

    public string? Publisher { get; set; }

    public int GameTypeId { get; set; }

    public virtual GameType GameType { get; set; } = null!;

    public virtual ICollection<UserGameReview> UserGameReviews { get; set; } = new List<UserGameReview>();

    public virtual ICollection<Genre> Genres { get; set; } = new List<Genre>();
}
