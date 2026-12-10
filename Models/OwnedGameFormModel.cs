using System.ComponentModel.DataAnnotations;

namespace BoardGamePlatform.Models;

/// <summary>
/// Form fields for adding/editing one OwnedGame.
/// Kept separate from the EF entity so the page can reset the form easily
/// without tracking-entity weirdness (Single Responsibility for the UI form).
/// </summary>
public class OwnedGameFormModel
{
    [Required(ErrorMessage = "Please enter the game's title.")]
    [StringLength(100, ErrorMessage = "Title must be 100 characters or fewer.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Genre must be 50 characters or fewer.")]
    public string? Genre { get; set; }

    [Range(1, 99, ErrorMessage = "Min players must be between 1 and 99.")]
    public int MinPlayers { get; set; } = 1;

    [Range(1, 99, ErrorMessage = "Max players must be between 1 and 99.")]
    public int MaxPlayers { get; set; } = 4;
}
