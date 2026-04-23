using F1Telemetry.Api.Database;
using F1Telemetry.Api.Models;
using F1Telemetry.Api.Repository;
using F1Telemetry.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamsController : BaseController<Team, TeamDTO>
{
    public TeamsController(IDbContextFactory<F1TelemetryDbContext> dbFactory, IRepository<Team> repository) 
        : base(dbFactory, repository)
    {
    }
}