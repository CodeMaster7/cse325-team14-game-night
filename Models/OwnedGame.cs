using System.ComponentModel.DataAnnotations;

namespace BoardGamePlatform.Models;

public class OwnedGame
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter the game's title.")]
    public string Title { get; set; } = string.Empty;

    public string? Genre { get; set; }
    public int MinPlayers { get; set; } = 1;
    public int MaxPlayers { get; set; } = 4;

    // Foreign key: which PlayerProfile owns this game.
    // EF Core uses this to join OwnedGames ↔ PlayerProfiles in Neon.
    public int PlayerProfileId { get; set; }

    // Navigation property: the related player row (not a real DB column by itself).
    public PlayerProfile? Owner { get; set; }
}
