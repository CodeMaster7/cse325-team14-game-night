using System.ComponentModel.DataAnnotations;

namespace BoardGamePlatform.Models;

/// <summary>
/// Holds what the user types into the "Log In" form.
/// This is a "form model" (sometimes called a view model): it only exists to
/// carry form data and validation rules. It is NOT the same thing as the
/// PlayerProfile that gets stored in the database.
/// </summary>
public class LoginFormModel
{
    // Data annotation attributes like [Required] are read by the
    // <DataAnnotationsValidator /> inside an <EditForm>. Blazor checks them
    // automatically and shows ErrorMessage next to the field when they fail.
    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "That doesn't look like a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your password.")]
    public string Password { get; set; } = string.Empty;

    // Checkboxes bind to bool. No validation needed because both answers are fine.
    public bool RememberMe { get; set; }
}
