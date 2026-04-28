using System;
using F1Telemetry.Api.Models;
using F1Telemetry.Api.Repository;
using F1Telemetry.Shared.Classes;

namespace F1Telemetry.Api.HostedServices;

public class RaceSimulationHostedService : IHostedService, IDisposable
{
    private readonly ILogger<RaceSimulationHostedService> _logger;
    private readonly IRepository<LapTelemetry> _lapTimeRepository;

    private Timer? _timer = null;
    private RaceSimulation _raceSimulation;

    public RaceSimulationHostedService(ILogger<RaceSimulationHostedService> logger, IRepository<LapTelemetry> lapTimeRepository)
    {
        _logger = logger;
        _lapTimeRepository = lapTimeRepository;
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
        _logger.LogInformation("Timed Hosted Service has completed a unit of work");
    }

    public Task StopAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Timed Hosted Service is stopping.");

        _timer?.Change(Timeout.Infinite, 0);

        return Task.CompletedTask;
    }

    public void Dispose() => _timer?.Dispose();
}
