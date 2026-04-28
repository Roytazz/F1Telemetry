using System;
using F1Telemetry.Api.Models;
using F1Telemetry.Api.Repository;
using F1Telemetry.Shared.Classes;

namespace F1Telemetry.Api.HostedServices;

public class RaceSimulationHostedService : IHostedService, IDisposable
{
    private readonly ILogger<RaceSimulationHostedService> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    private Timer? _timer = null;
    private RaceSimulation _raceSimulation;

    public RaceSimulationHostedService(ILogger<RaceSimulationHostedService> logger, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _raceSimulation = new RaceSimulation();
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Timed Hosted Service running.");

        _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(5));

        return Task.CompletedTask;
    }

    private void DoWork(object? state)
    {
        using (IServiceScope scope = _scopeFactory.CreateScope())
        {
            IRepository<LapTelemetry> lapTelemetryRepository = scope.ServiceProvider.GetRequiredService<IRepository<LapTelemetry>>();
            
            _logger.LogInformation("Timed Hosted Service has completed a unit of work");
        }
    }

    public Task StopAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Timed Hosted Service is stopping.");

        _timer?.Change(Timeout.Infinite, 0);

        return Task.CompletedTask;
    }

    public void Dispose() => _timer?.Dispose();
}
