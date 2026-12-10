using BoardGamePlatform.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BoardGamePlatform.Data;

/// <summary>
/// AppDbContext is the app's bridge to PostgreSQL (Neon).
/// It inherits IdentityDbContext so Identity's AspNetUsers / AspNetRoles
/// tables are included alongside our game tables.
/// </summary>
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<PlayerProfile> PlayerProfiles => Set<PlayerProfile>();
    public DbSet<OwnedGame> OwnedGames => Set<OwnedGame>();
    public DbSet<GameEvent> GameEvents => Set<GameEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // IdentityDbContext configures AspNet* tables first.
        base.OnModelCreating(modelBuilder);

        // One Identity account ↔ one player profile (1:1).
        modelBuilder.Entity<PlayerProfile>()
            .HasOne(profile => profile.User)
            .WithOne()
            .HasForeignKey<PlayerProfile>(profile => profile.ApplicationUserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PlayerProfile>()
            .HasIndex(profile => profile.ApplicationUserId)
            .IsUnique();

        // One player owns many games.
        modelBuilder.Entity<PlayerProfile>()
            .HasMany(player => player.OwnedGames)
            .WithOne(game => game.Owner)
            .HasForeignKey(game => game.PlayerProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PlayerProfile>()
            .HasIndex(player => player.Email)
            .IsUnique();

        modelBuilder.Entity<PlayerProfile>()
            .HasIndex(player => player.Username)
            .IsUnique();

        // List<string> Players becomes a PostgreSQL text[] column.
        modelBuilder.Entity<GameEvent>()
            .Property(gameEvent => gameEvent.Players)
            .HasColumnType("text[]");
    }
}
