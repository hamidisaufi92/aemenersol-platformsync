using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PlatformSync.Data;
using PlatformSync.Models;
using PlatformSync.Services;

// ---- configuration ----
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var apiSettings = configuration.GetSection("Api").Get<ApiSettings>()
                  ?? throw new InvalidOperationException("Api settings missing from appsettings.json.");

var connectionString = configuration.GetConnectionString("PlatformDb")
                       ?? throw new InvalidOperationException("Connection string missing.");

// ---- database ----
var dbOptions = new DbContextOptionsBuilder<PlatformDbContext>()
    .UseSqlServer(connectionString)
    .Options;

await using var db = new PlatformDbContext(dbOptions);

// Code First: create the database/tables if they do not exist yet.
// (Migrations are also included; see README. EnsureCreated keeps the first run simple.)
await db.Database.EnsureCreatedAsync();

// ---- sync ----
using var http = new HttpClient { BaseAddress = new Uri(apiSettings.BaseUrl) };
var api = new ApiClient(http, apiSettings);

Console.WriteLine("Logging in...");
var token = await api.LoginAsync();
Console.WriteLine("Login OK, fetching platform/well data...");

// Flip "UseDummyData" to true in appsettings.json to run against
// GetPlatformWellDummy and prove the sync survives missing/renamed keys.
// The dummy payload is typed as the swagger's PlatformDummyDto and mapped
// into the shared PlatformDto, so the sync keeps a single code path.
var useDummy = configuration.GetValue<bool>("Api:UseDummyData");
List<PlatformDto> platforms;
if (useDummy)
{
    var dummy = await api.GetPlatformWellDummyAsync(token);
    platforms = dummy.Select(d => d.ToPlatformDto()).ToList();
}
else
{
    platforms = await api.GetPlatformWellActualAsync(token);
}
Console.WriteLine($"Fetched {platforms.Count} platforms ({(useDummy ? "dummy" : "actual")} data).");

var sync = new SyncService(db);
await sync.SyncAsync(platforms);

Console.WriteLine("Sync complete.");
