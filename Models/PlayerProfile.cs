namespace BoardGamePlatform.Models;

public class PlayerProfile
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? FavoriteGenre { get; set; }

    // This list holds all the games this specific user owns
    public List<OwnedGame> OwnedGames { get; set; } = new();
}
