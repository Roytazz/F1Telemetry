using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using F1Telemetry.Api.Models;
using F1Telemetry.Api.Database;
using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DriversController : BaseController<Driver, DriverDTO>
{
    public DriversController(IDbContextFactory<F1TelemetryDbContext> dbFactory) : base(dbFactory)
    {
    }
}
