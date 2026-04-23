using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using F1Telemetry.Api.Models;
using F1Telemetry.Api.Database;
using F1Telemetry.Shared.DTOs;
using F1Telemetry.Api.Repository;
namespace F1Telemetry.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : BaseController<Car, CarDTO>
{
    public CarsController(IDbContextFactory<F1TelemetryDbContext> dbFactory, CarRepository repository) 
        : base(dbFactory, repository)
    {
    }
}
