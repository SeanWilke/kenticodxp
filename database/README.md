# Database Scripts

This folder contains SQL scripts for managing the Kentico Xperience database.

## Initial Setup

Run the Kentico database manager CLI to create and seed the database:

```bash
cd src/KenticoWebsite

# Install the DB manager tool (first time only)
dotnet tool restore

# Create the database (Integrated Security / Windows Auth)
dotnet kentico-xperience-dbmanager -- \
  -s "(local)" \
  -d "KenticoXperience" \
  --license-file "../../License/license.txt"

# Create the database (SQL Server auth)
dotnet kentico-xperience-dbmanager -- \
  -s "myserver" \
  -u "sa" \
  -p "yourpassword" \
  -d "KenticoXperience" \
  --license-file "../../License/license.txt"
```

## Folder Structure

```
database/
├── scripts/
│   ├── 001_initial_setup.sql       # Run once: post-install configuration
│   ├── 002_seed_data.sql           # Optional: seed content/users for dev
│   └── migrations/                 # Version-specific migration scripts
└── README.md
```

## Naming Convention

Prefix scripts with a zero-padded sequence number so they run in order:

- `001_` through `099_` — One-time setup
- `100_` through `199_` — Seed / reference data
- `200_` through `999_` — Feature migrations (name after the feature/ticket)

## Applying Scripts

Scripts are applied manually by developers. Document in your ticket which
scripts need to be run when pulling a branch that includes database changes.
