using F1Telemetry.Api.Database;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString(nameof(F1TelemetryDbContext)) ?? throw new InvalidOperationException("Connection string " + nameof(F1TelemetryDbContext) + " not found.");
builder.Services.AddDbContextFactory<F1TelemetryDbContext>(options => options.UseSqlite(connectionString));

builder.Services.AddControllers();
builder.Services.AddCors(options => options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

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
