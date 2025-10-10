using System;
using System.Collections.Generic;
using GameTracker.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace GameTracker.DataAccess.Data;

public partial class GamePlatformContext : DbContext
{
    public GamePlatformContext()
    {
    }

    public GamePlatformContext(DbContextOptions<GamePlatformContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppLog> AppLogs { get; set; }

    public virtual DbSet<Game> Games { get; set; }

    public virtual DbSet<GameType> GameTypes { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserGameReview> UserGameReviews { get; set; }

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AppLog__3214EC0784522B7E");

            entity.ToTable("AppLog");

            entity.Property(e => e.Level).HasMaxLength(20);
            entity.Property(e => e.Message).HasMaxLength(1000);
            entity.Property(e => e.Timestamp).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Game__3214EC073F34EE30");

            entity.ToTable("Game");

            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Publisher).HasMaxLength(200);

            entity.HasOne(d => d.GameType).WithMany(p => p.Games)
                .HasForeignKey(d => d.GameTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Game_GameType");

            entity.HasMany(d => d.Genres).WithMany(p => p.Games)
                .UsingEntity<Dictionary<string, object>>(
                    "GameGenre",
                    r => r.HasOne<Genre>().WithMany()
                        .HasForeignKey("GenreId")
                        .HasConstraintName("FK_GameGenre_Genre"),
                    l => l.HasOne<Game>().WithMany()
                        .HasForeignKey("GameId")
                        .HasConstraintName("FK_GameGenre_Game"),
                    j =>
                    {
                        j.HasKey("GameId", "GenreId").HasName("PK__GameGenr__DA80C7AA346878DF");
                        j.ToTable("GameGenre");
                    });
        });

        modelBuilder.Entity<GameType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GameType__3214EC0791A7365F");

            entity.ToTable("GameType");

            entity.HasIndex(e => e.Name, "UQ__GameType__737584F6B6DAEA7A").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Genre__3214EC078D3A9443");

            entity.ToTable("Genre");

            entity.HasIndex(e => e.Name, "UQ__Genre__737584F6D9354701").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__User__3214EC071D4C1560");

            entity.ToTable("User");

            entity.HasIndex(e => e.Username, "UQ__User__536C85E4F901CCD1").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__User__A9D10534B1B6C07F").IsUnique();

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Username).HasMaxLength(50);
        });

        modelBuilder.Entity<UserGameReview>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserGame__3214EC07925A81BB");

            entity.ToTable("UserGameReview");

            entity.HasIndex(e => new { e.UserId, e.GameId }, "UQ_UserGameReview").IsUnique();

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsApproved).HasDefaultValue(false);
            entity.Property(e => e.Review).HasMaxLength(2000);

            entity.HasOne(d => d.Game).WithMany(p => p.UserGameReviews)
                .HasForeignKey(d => d.GameId)
                .HasConstraintName("FK_UserGameReview_Game");

            entity.HasOne(d => d.User).WithMany(p => p.UserGameReviews)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UserGameReview_User");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
