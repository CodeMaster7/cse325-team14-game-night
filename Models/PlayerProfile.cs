namespace BoardGamePlatform.Models;

public class PlayerProfile
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // Temporary until ASP.NET Identity is added. Never store real passwords
    // as plain text in production — Identity hashes them instead.
    public string Password { get; set; } = string.Empty;

    public string? FavoriteGenre { get; set; }

    // Navigation: EF loads related OwnedGame rows for this player.
    public List<OwnedGame> OwnedGames { get; set; } = new();
}
