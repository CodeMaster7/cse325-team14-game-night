using BoardGamePlatform.Components;
using BoardGamePlatform.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register EF Core + Neon (PostgreSQL).
// Connection string comes from User Secrets in Development, or from an
// environment variable / host settings in production — never from Git.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Missing ConnectionStrings:DefaultConnection. " +
        "For local work run: dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"<your-neon-url>\"");
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Apply pending migrations on startup so Neon tables stay in sync.
// For a class project this is simple; larger apps often migrate in CI instead.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Tiny health check so the team can verify Neon without opening the SQL console.
// Example: GET /api/db-health  →  { "ok": true, "players": 0, "games": 0, "events": 0 }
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
    });
});

app.Run();
