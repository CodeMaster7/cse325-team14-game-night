using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;

namespace BoardGamePlatform.Components.Account;

/// <summary>
/// Redirect helper for Identity cookie flows.
/// Uses HttpContext.Response.Redirect so the Set-Cookie from SignInAsync
/// is sent on the same HTTP response as the redirect.
/// </summary>
internal sealed class IdentityRedirectManager(
    NavigationManager navigationManager,
    IHttpContextAccessor httpContextAccessor)
{
    public const string StatusCookieName = "Identity.StatusMessage";

    private static readonly CookieBuilder StatusCookieBuilder = new()
    {
        SameSite = SameSiteMode.Strict,
        HttpOnly = true,
        IsEssential = true,
        MaxAge = TimeSpan.FromSeconds(5),
    };

    [DoesNotReturn]
    public void RedirectTo(string? uri)
    {
        uri ??= "";

        // Prevent open redirects: only allow relative paths on this site.
        if (!Uri.IsWellFormedUriString(uri, UriKind.Relative))
        {
            uri = navigationManager.ToBaseRelativePath(uri);
        }

        if (!uri.StartsWith('/'))
        {
            uri = "/" + uri;
        }

        var httpContext = httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("No HttpContext available for redirect.");

        httpContext.Response.Redirect(uri);

        // Stops the rest of the Blazor render after the redirect headers are set.
        throw new NavigationException(uri);
    }

    [DoesNotReturn]
    public void RedirectTo(string uri, Dictionary<string, object?> queryParameters)
    {
        var uriWithoutQuery = navigationManager.ToAbsoluteUri(uri).GetLeftPart(UriPartial.Path);
        var newUri = navigationManager.GetUriWithQueryParameters(uriWithoutQuery, queryParameters);
        RedirectTo(newUri);
    }

    [DoesNotReturn]
    public void RedirectToWithStatus(string uri, string message, HttpContext context)
    {
        context.Response.Cookies.Append(StatusCookieName, message, StatusCookieBuilder.Build(context));
        RedirectTo(uri);
    }
}
