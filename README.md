# Game Night

CSE 325 Team 14 — a Blazor web app for board game fans.

**Target audience:** people who own board games and want one place to track their collection, plan game nights, and manage player profiles.

## What it does today

- **Log in / Create account** on the landing page (ASP.NET Identity; passwords are hashed)
- **Dashboard** after login (sidebar navigation)
- **My Collection** — add, edit, and delete games you own (saved in Neon PostgreSQL)
- **Game Nights** — events UI (teammate feature; more DB wiring still coming)
- Other sidebar pages are placeholders for upcoming work

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A Neon PostgreSQL connection string (ask a teammate privately, or copy it from the Neon project dashboard)

## First-time setup

```bash
git clone https://github.com/CodeMaster7/cse325-team14-game-night.git
cd cse325-team14-game-night
dotnet restore
```

Store the Neon connection string in **user secrets** (not in Git, not in `appsettings.json`):

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=...;Database=neondb;Username=...;Password=...;SSL Mode=Require;Trust Server Certificate=true"
```

Paste the real connection string you were given (private DM / Neon dashboard).  
Never commit that password to GitHub.

## Run the app

```bash
dotnet run --launch-profile http
```

Open: [http://localhost:5118](http://localhost:5118)

Stop the app with `Ctrl+C`.

## How to use it

1. Open the landing page.
2. **Create Account** (username, email, password) or **Log In**.
3. You land on the **Dashboard**.
4. Open **My Collection** in the sidebar to manage your games.
5. Use **Log out** in the header when you are done.

## Team workflow

- Work on a **feature branch** (example: `feature/my-feature`)
- Open a **pull request** into `main`
- Do **not** push straight to `main` (branch protection)
- Keep secrets out of the repo — use `dotnet user-secrets` locally

## Project layout (quick map)

| Area | Where |
|------|--------|
| Landing + login/register | `Components/Pages/Home.razor`, `Components/Landing/` |
| Dashboard shell / nav | `Components/Layout/DashboardLayout.razor`, `Components/Dashboard/` |
| My Collection CRUD | `Components/Pages/Collection.razor` |
| Database + Identity | `Data/`, `Program.cs`, `Models/` |

## Database note

On startup the app runs EF Core migrations against Neon so tables stay up to date. If the connection string is missing, the app will fail fast with a clear error — set user secrets and try again.
