using BoardGamePlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace BoardGamePlatform.Data;

/// <summary>
/// AppDbContext is the app's bridge to PostgreSQL (Neon).
/// Each DbSet becomes a table. Entity Framework reads your model classes and
/// turns them into SQL (create table, insert, select, update, delete).
/// </summary>
public class AppDbContext : DbContext
{
    // Blazor / ASP.NET injects this options object. It holds the connection
    // string and the "use PostgreSQL" setting from Program.cs.
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Table names in Neon will be "PlayerProfiles", "OwnedGames", "GameEvents"
    // (EF pluralizes the DbSet property names by default).
    public DbSet<PlayerProfile> PlayerProfiles => Set<PlayerProfile>();
    public DbSet<OwnedGame> OwnedGames => Set<OwnedGame>();
    public DbSet<GameEvent> GameEvents => Set<GameEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // One player owns many games. OwnedGame.PlayerProfileId is the foreign key.
        modelBuilder.Entity<PlayerProfile>()
            .HasMany(player => player.OwnedGames)
            .WithOne(game => game.Owner)
            .HasForeignKey(game => game.PlayerProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        // Unique email so two accounts can't register with the same address later.
        modelBuilder.Entity<PlayerProfile>()
            .HasIndex(player => player.Email)
            .IsUnique();

        modelBuilder.Entity<PlayerProfile>()
            .HasIndex(player => player.Username)
            .IsUnique();

        // List<string> Players becomes a PostgreSQL text[] column (Npgsql maps it).
        modelBuilder.Entity<GameEvent>()
            .Property(gameEvent => gameEvent.Players)
            .HasColumnType("text[]");
    }
}
