using Microsoft.AspNetCore.Identity;

namespace BoardGamePlatform.Data;

/// <summary>
/// ApplicationUser is the login account stored by ASP.NET Identity.
/// Identity keeps Username, Email, and a hashed PasswordHash — we never
/// save the raw password ourselves.
/// Extra game-app data (favorite genre, owned games) lives on PlayerProfile
/// and points back here with ApplicationUserId.
/// </summary>
public class ApplicationUser : IdentityUser
{
}
