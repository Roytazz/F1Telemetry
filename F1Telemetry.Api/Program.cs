using F1Telemetry.Api.Database;
using F1Telemetry.Api.HostedServices;
using F1Telemetry.Api.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString(nameof(F1TelemetryDbContext)) ?? throw new InvalidOperationException("Connection string " + nameof(F1TelemetryDbContext) + " not found.");
builder.Services.AddDbContextFactory<F1TelemetryDbContext>(options => options.UseSqlite(connectionString));

builder.Services.AddControllers();
builder.Services.AddCors(options => options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>))
    .AddScoped<DriverRepository>()
    .AddScoped<RaceRepository>()
    .AddScoped<TeamRepository>();

builder.Services.AddHostedService<RaceSimulationHostedService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.MapControllers();

app.Run();
