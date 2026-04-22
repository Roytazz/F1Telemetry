using F1Telemetry.Components;
using F1Telemetry.Database;
using F1Telemetry.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("F1TelemetryContext") ?? throw new InvalidOperationException("Connection string 'F1TelemetryContext' not found.");

builder.Services.AddDbContextFactory<F1TelemetryContext>(options => options.UseSqlite(connectionString));

builder.Services.AddQuickGridEntityFrameworkAdapter();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services
    .AddScoped<CarService>()
    .AddScoped<DriverService>()
    .AddScoped<LapTimeService>()
    .AddScoped<RaceService>()
    .AddScoped<TeamService>()
    .AddScoped<TrackService>();

// Typed HttpClient for calling the new Web API (adjust base address as needed)
builder.Services.AddHttpClient<ExampleApiService>(client => client.BaseAddress = new Uri("https://localhost:5001/"));
builder.Services.AddHttpClient<DriverService>(client => client.BaseAddress = new Uri("https://localhost:5001/"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseMigrationsEndPoint();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
