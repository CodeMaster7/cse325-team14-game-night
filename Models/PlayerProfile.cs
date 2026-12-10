using BoardGamePlatform.Data;

namespace BoardGamePlatform.Models;

/// <summary>
/// PlayerProfile is the "game app" side of a user: collection, genre, etc.
/// Login credentials live on ApplicationUser (Identity). This row links to
/// that account with ApplicationUserId.
/// </summary>
public class PlayerProfile
{
    public int Id { get; set; }

    // Matches Identity's UserName so teammates can show a display name
    // without joining AspNetUsers every time.
    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? FavoriteGenre { get; set; }

    // Foreign key to AspNetUsers.Id (a string GUID).
    public string ApplicationUserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    public List<OwnedGame> OwnedGames { get; set; } = new();
}
