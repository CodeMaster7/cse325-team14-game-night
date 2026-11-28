using System.ComponentModel.DataAnnotations;

namespace BoardGamePlatform.Models;

/// <summary>
/// Holds what the user types into the "Create Account" form.
/// Username and Email line up with the properties on PlayerProfile, so when
/// the API is ready we can copy these values straight into a new profile.
/// </summary>
public class RegisterFormModel
{
    [Required(ErrorMessage = "Please choose a username.")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "Username must be 3 to 20 characters.")]
    // A regular expression (regex) is a pattern for text.
    // ^ = start, [a-zA-Z0-9_]+ = one or more letters, numbers, or underscores, $ = end.
    [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Use only letters, numbers, and underscores.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "That doesn't look like a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please create a password.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
    // (?=.*[A-Za-z]) means "somewhere ahead there is a letter" and
    // (?=.*\d) means "somewhere ahead there is a digit". These are called lookaheads.
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$", ErrorMessage = "Password needs at least one letter and one number.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your password.")]
    // [Compare] makes sure this property matches another property on the same object.
    // nameof(Password) turns the property name into a string, so a rename can't break it.
    [Compare(nameof(Password), ErrorMessage = "Passwords don't match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    // Optional, so no [Required]. It gives the recommendations feature a starting
    // point later. The values match the Genre names used for board games.
    public string? FavoriteGenre { get; set; }
}
