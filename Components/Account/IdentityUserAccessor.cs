using BoardGamePlatform.Data;
using Microsoft.AspNetCore.Identity;

namespace BoardGamePlatform.Components.Account;

/// <summary>
/// Helper that loads the signed-in ApplicationUser from the current HTTP request.
/// Pages can inject this instead of repeating UserManager + ClaimsPrincipal code.
/// </summary>
internal sealed class IdentityUserAccessor(
    UserManager<ApplicationUser> userManager,
    IdentityRedirectManager redirectManager)
{
    public async Task<ApplicationUser> GetRequiredUserAsync(HttpContext context)
    {
        var user = await userManager.GetUserAsync(context.User);

        if (user is null)
        {
            redirectManager.RedirectToWithStatus(
                "/",
                "Error: Unable to load user.",
                context);
        }

        return user!;
    }
}
