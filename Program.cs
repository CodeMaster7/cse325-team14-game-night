using BoardGamePlatform.Components;
using BoardGamePlatform.Components.Account;
using BoardGamePlatform.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

// Always use the published app folder (where the DLL + wwwroot live).
// This keeps `/_framework/blazor.web.js` resolvable in Docker/Railway.
var contentRoot = AppContext.BaseDirectory;
var webRoot = Path.Combine(contentRoot, "wwwroot");
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = contentRoot,
    WebRootPath = Directory.Exists(webRoot) ? webRoot : null,
});

// Railway (and other proxies) send X-Forwarded-Proto=https. Without this, the
// app thinks requests are HTTP, cookies/antiforgery break, and Blazor POSTs 400.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Lets Blazor components read "who is logged in?" through cascading auth state.
builder.Services.AddHttpContextAccessor();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

// Do NOT use FallbackPolicy RequireAuthenticatedUser here.
// That policy also blocked `/_framework/blazor.web.js` (302 → login), so Game Nights
// Interactive Server and the browser console broke on Railway.
// Protect signed-in pages with [Authorize] on each dashboard page instead.
builder.Services.AddAuthorization();

// Register EF Core + Neon (PostgreSQL).
// Local: user-secrets "ConnectionStrings:DefaultConnection"
// Railway: service var ConnectionStrings__DefaultConnection OR DATABASE_URL
// Use FirstNonEmpty (not ??) so an empty Railway variable does not block fallbacks.
var connectionString = FirstNonEmpty(
    builder.Configuration.GetConnectionString("DefaultConnection"),
    builder.Configuration["ConnectionStrings:DefaultConnection"],
    Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection"),
    Environment.GetEnvironmentVariable("DATABASE_URL"),
    Environment.GetEnvironmentVariable("NEON_CONNECTION_STRING"));

if (string.IsNullOrWhiteSpace(connectionString))
{
    // Names only — helps debug Railway without printing passwords.
    var dbRelatedNames = Environment.GetEnvironmentVariables()
        .Keys
        .Cast<object>()
        .Select(k => k.ToString() ?? "")
        .Where(k =>
            k.Contains("CONNECTION", StringComparison.OrdinalIgnoreCase)
            || k.Contains("DATABASE", StringComparison.OrdinalIgnoreCase)
            || k.Contains("NEON", StringComparison.OrdinalIgnoreCase))
        .OrderBy(k => k)
        .ToArray();

    throw new InvalidOperationException(
        "Missing database connection string. " +
        "Local: dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"<neon-url>\". " +
        "Railway: on the *service* Variables tab, set DATABASE_URL to your Neon Host=... string " +
        "(value only — do not paste DATABASE_URL= into the value box). " +
        "DB-related env names seen: " +
        (dbRelatedNames.Length == 0 ? "(none)" : string.Join(", ", dbRelatedNames)));
}

// Returns the first real connection string. Also strips a mistaken "NAME=" prefix
// if someone pasted "DATABASE_URL=Host=..." into the Railway value box.
static string? FirstNonEmpty(params string?[] values)
{
    foreach (var raw in values)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            continue;
        }

        var cleaned = raw.Trim();
        string[] accidentalPrefixes =
        [
            "DATABASE_URL=",
            "ConnectionStrings__DefaultConnection=",
            "NEON_CONNECTION_STRING=",
        ];

        foreach (var prefix in accidentalPrefixes)
        {
            if (cleaned.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                cleaned = cleaned[prefix.Length..].Trim();
            }
        }

        if (!string.IsNullOrWhiteSpace(cleaned))
        {
            return cleaned;
        }
    }

    return null;
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// ASP.NET Identity: creates users, hashes passwords, issues the login cookie.
builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        // Class project: no email-confirm step required to sign in.
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;

        // Match the rules on RegisterFormModel (8+ chars, letter + digit).
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

// Send logged-out users to our landing page (not /Account/Login from the template).
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/";
    options.SlidingExpiration = true;
    // SameAsRequest: works on localhost HTTP and Railway HTTPS.
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// SameAsRequest: antiforgery cookie works on http://localhost (not HTTPS-only).
// Without this, create-account POSTs often fail with "valid antiforgery token was not provided".
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

var app = builder.Build();

// Must run before HTTPS redirection / auth so scheme is correct behind Railway.
app.UseForwardedHeaders();

// Apply pending migrations on startup so Neon tables stay in sync.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
else
{
    app.UseMigrationsEndPoint();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

// Serve wwwroot files (css, images). Framework JS is mapped by MapStaticAssets.
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

// IMPORTANT: FallbackPolicy requires login for every endpoint. CSS/JS/images are
// endpoints too (MapStaticAssets), so without AllowAnonymous the landing page
// loads with no styles — the browser gets redirected to "/" instead of the CSS.
app.MapStaticAssets().AllowAnonymous();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Log out clears the Identity cookie, then sends the user to the landing page.
// AllowAnonymous: the browser must be able to POST here even if the cookie expired.
app.MapPost("/Account/Logout", async (SignInManager<ApplicationUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return TypedResults.LocalRedirect("~/");
}).AllowAnonymous();

app.MapGet("/api/db-health", async (AppDbContext db) =>
{
    var canConnect = await db.Database.CanConnectAsync();
    if (!canConnect)
    {
        return Results.Json(new { ok = false, message = "Cannot reach Neon." }, statusCode: 503);
    }

    return Results.Ok(new
    {
        ok = true,
        players = await db.PlayerProfiles.CountAsync(),
        games = await db.OwnedGames.CountAsync(),
        events = await db.GameEvents.CountAsync(),
        users = await db.Users.CountAsync(),
    });
}).AllowAnonymous();

// Helps debug Railway static files (no secrets). Safe to leave for the class project.
app.MapGet("/api/static-debug", (IWebHostEnvironment env) =>
{
    var frameworkDir = Path.Combine(env.WebRootPath ?? "", "_framework");
    return Results.Ok(new
    {
        contentRoot = env.ContentRootPath,
        webRoot = env.WebRootPath,
        baseDirectory = AppContext.BaseDirectory,
        frameworkDirExists = Directory.Exists(frameworkDir),
        blazorWebJsExists = System.IO.File.Exists(Path.Combine(frameworkDir, "blazor.web.js")),
        frameworkFiles = Directory.Exists(frameworkDir)
            ? Directory.GetFiles(frameworkDir).Select(Path.GetFileName).OrderBy(f => f).ToArray()
            : Array.Empty<string>(),
    });
}).AllowAnonymous();

app.Run();
