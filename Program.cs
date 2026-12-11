using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using EventEaseApp;
using EventEaseApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Logs go to the browser's developer console. The app's own logs include
// Debug in Development; framework logs are limited to warnings and errors.
builder.Logging.SetMinimumLevel(LogLevel.Warning);
builder.Logging.AddFilter("EventEaseApp", builder.HostEnvironment.IsDevelopment() ? LogLevel.Debug : LogLevel.Information);

// Singletons: in Blazor WebAssembly the app runs per browser tab, so one
// instance holds one user's state.
builder.Services.AddSingleton<BrowserStorage>();
builder.Services.AddSingleton<EventService>();
builder.Services.AddSingleton<UserSessionService>();
builder.Services.AddSingleton<AttendanceService>();

var host = builder.Build();

var logger = host.Services.GetRequiredService<ILoggerFactory>().CreateLogger("EventEaseApp.Startup");
logger.LogInformation("EventEase starting in {Environment} environment", builder.HostEnvironment.Environment);

// Restore persisted state from browser storage before the first render.
await host.Services.GetRequiredService<UserSessionService>().InitializeAsync();
await host.Services.GetRequiredService<AttendanceService>().InitializeAsync();

await host.RunAsync();
