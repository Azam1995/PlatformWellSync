using PlatformWellSync.Data;
using PlatformWellSync.Services;

var endpoint = args.Length > 0 && args[0].Equals("dummy", StringComparison.OrdinalIgnoreCase)
    ? "api/PlatformWell/GetPlatformWellDummy"
    : "api/PlatformWell/GetPlatformWellActual";

try
{
    var http = new HttpClient { BaseAddress = new Uri("http://test-demo.aemenersol.com/") };
    var api = new ApiClient(http);

    Console.WriteLine("Logging in...");
    await api.LoginAsync("user@aemenersol.com", "Test@123");

    Console.WriteLine($"Getting data from {endpoint}...");
    var platforms = await api.GetPlatformsAsync(endpoint);

    using var db = new AppDbContext();
    var sync = new SyncService(db);
    await sync.SyncAsync(platforms);

    var wellCount = platforms.Sum(p => p.Well?.Count ?? 0);
    Console.WriteLine($"Done. Synced {platforms.Count} platforms and {wellCount} wells.");
}
catch (Exception ex)
{
    Console.WriteLine($"Sync failed: {ex.Message}");
}