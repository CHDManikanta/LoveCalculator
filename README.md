# LoveCalculator (ASP.NET Core 8 MVC)

This is a small ASP.NET Core 8 MVC app that calculates a deterministic "love" score between two names, stores results in SQL Server using Entity Framework Core, and provides a history listing.

Features
- ASP.NET Core 8 MVC (non-minimal API)
- EF Core 8 with SQL Server provider
- Models: Person, LoveResult
- Service: ILoveCalculatorService / LoveCalculatorService
- Seed data for Persons
- Migration files included
- Bootstrap (CDN) for styling
- xUnit tests for service

Getting started

1. Configure connection string

Edit `appsettings.json` and set your SQL Server connection under `ConnectionStrings:DefaultConnection`. The default placeholder uses LocalDB:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=LoveCalcDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

2. Restore and build

Open a terminal in the `LoveCalculator` folder and run:

```powershell
dotnet restore
dotnet build
```

3. Apply EF Core migrations to create the database

You can use the `dotnet ef` tool. If you don't have it, install it globally or use the CLI tools.

```powershell
dotnet tool install --global dotnet-ef --version 8.0.0
dotnet ef database update
```

Alternatively the app will apply migrations at startup (Program.cs calls `Database.Migrate()`), so you can simply run `dotnet run` and it will create/update the database.

4. Run the app

```powershell
dotnet run
```

Then open https://localhost:5001 or http://localhost:5000 in your browser.

5. Run tests

From the repository root, run:

```powershell
dotnet test
```

Notes
- The `Migrations` folder contains an initial migration class and model snapshot so you can apply them without generating migrations locally.
- The LoveCalculatorService normalizes input (letters only, lowercase), computes a deterministic score from letter frequency overlap, and saves each calculation to the database.

If you want me to also create a solution file or tweak the scoring algorithm, say so.
