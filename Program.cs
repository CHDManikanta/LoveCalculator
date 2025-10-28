using Microsoft.EntityFrameworkCore;
using LoveCalculator.Data;
using LoveCalculator.Services;
using LoveCalculator.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

// Configure DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Default to LocalDB if no connection string provided (keeps previous behavior),
// but if LocalDB is referenced and not available on the machine we fall back to a local SQLite file
// so the app can run without a SQL Server LocalDB installation.
var useSqliteFallback = false;
if (string.IsNullOrWhiteSpace(connectionString))
{
    connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=LoveCalcDb;Trusted_Connection=True;MultipleActiveResultSets=true";
}

// If the configured connection references LocalDB, use SQLite instead when LocalDB is not desired/installed.
if (connectionString.Contains("(localdb)", StringComparison.OrdinalIgnoreCase))
{
    // Prefer SQLite for simpler local runs (no LocalDB dependency).
    useSqliteFallback = true;
}

if (useSqliteFallback)
{
    var dbPath = System.IO.Path.Combine(AppContext.BaseDirectory, "lovecalc.db");
    builder.Services.AddDbContext<LoveDbContext>(options =>
        options.UseSqlite($"Data Source={dbPath}"));
}
else
{
    builder.Services.AddDbContext<LoveDbContext>(options =>
        options.UseSqlServer(connectionString));
}

builder.Services.AddScoped<ILoveCalculatorService, LoveCalculatorService>();

var app = builder.Build();

// Apply migrations and seed data at startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var db = services.GetRequiredService<LoveDbContext>();

        // If we're using SQLite fallback, EnsureCreated is simpler and avoids migration SQL Server specifics.
        var provider = db.Database.ProviderName ?? string.Empty;
        if (provider.Contains("Sqlite", StringComparison.OrdinalIgnoreCase))
        {
            db.Database.EnsureCreated();
        }
        else
        {
            db.Database.Migrate();
        }

        // Seed 3 persons if none exist
        if (!db.Persons.Any())
        {
            db.Persons.AddRange(
                new Person { Name = "Alice", CreatedAt = DateTime.UtcNow },
                new Person { Name = "Bob", CreatedAt = DateTime.UtcNow },
                new Person { Name = "Charlie", CreatedAt = DateTime.UtcNow }
            );
            db.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred migrating or seeding the DB.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
