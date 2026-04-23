using F1Telemetry.Api.Database;
using F1Telemetry.Api.Models;
using F1Telemetry.Api.Repository;
using F1Telemetry.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RacesController : BaseController<Race, RaceDTO>
{
    public RacesController(IDbContextFactory<F1TelemetryDbContext> dbFactory, RaceRepository repository) 
        : base(dbFactory, repository)
    {
    }
}
