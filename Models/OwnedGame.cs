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
}
