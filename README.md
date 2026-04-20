# Kentico DXP — Local Dev Environment

Xperience by Kentico v31.x · .NET 8 · ASP.NET Core MVC

## Prerequisites

| Tool | Min version | Notes |
|------|-------------|-------|
| .NET SDK | 8.0 | https://dotnet.microsoft.com/download |
| SQL Server | 2019 | Express/LocalDB is fine for dev |
| Node.js | 22 | Only needed for admin UI customization |
| Visual Studio | 2022 17.8+ | Or VS Code with C# Dev Kit |

> You also need a **localhost Kentico license key**. Request one from your Kentico account or use a trial key from [portal.kentico.com](https://portal.kentico.com).

## Quick Start

### 1. Clone and configure

```bash
git clone <repo-url>
cd kenticodxp
```

Copy your license file:

```bash
mkdir License
cp /path/to/your/license.txt License/license.txt
```

### 2. Configure the connection string

Edit `src/KenticoWebsite/appsettings.Development.json` and set your local SQL Server instance:

```json
{
  "ConnectionStrings": {
    "CMSConnectionString": "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=KenticoXperience_Dev;Integrated Security=True;..."
  }
}
```

### 3. Create the database

```bash
cd src/KenticoWebsite
dotnet tool restore
dotnet kentico-xperience-dbmanager -- -s "(localdb)\MSSQLLocalDB" -d "KenticoXperience_Dev" --license-file "../../License/license.txt"
```

### 4. Run the application

```bash
dotnet run
```

Open your browser:
- **Website**: https://localhost:5001
- **Admin interface**: https://localhost:5001/admin

Default admin credentials are set during database creation.

## Database Scripts

See [`database/README.md`](database/README.md) for how to apply post-install and migration scripts.

## Project Structure

```
kenticodxp/
├── .gitignore
├── README.md
├── License/                          # NOT in git — add your license.txt here
├── database/
│   ├── README.md
│   └── scripts/                      # SQL scripts (numbered, run in order)
└── src/
    ├── KenticoWebsite.sln
    └── KenticoWebsite/               # Main ASP.NET Core MVC app
        ├── KenticoWebsite.csproj     # Kentico.Xperience.WebApp NuGet ref
        ├── Program.cs                # Kentico services + middleware wired up
        ├── appsettings.json          # Shared config (committed)
        ├── appsettings.Development.json  # Local overrides (NOT committed)
        ├── dotnet-tools.json         # kentico-xperience-dbmanager tool
        ├── Controllers/
        ├── Models/
        ├── Views/
        └── wwwroot/
```

## Admin Interface

The Kentico admin UI is served from the same application at `/admin`. No separate install is needed — it is included in the `Kentico.Xperience.WebApp` NuGet package.

## Updating Kentico

Xperience by Kentico is an evergreen platform with monthly NuGet releases. To update:

```bash
# Update the package version in KenticoWebsite.csproj, then:
dotnet restore
# Run the DB upgrade if prompted by the admin interface
```

Always check the [Kentico changelog](https://docs.kentico.com/changelog) before upgrading.
