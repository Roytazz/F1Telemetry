using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using F1Telemetry.Api.Models;
using F1Telemetry.Api.Database;
using F1Telemetry.Shared.DTOs;
using F1Telemetry.Api.Repository;

namespace F1Telemetry.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DriversController : BaseController<Driver, DriverDTO>
{
    private DriverRepository _driverRepository;

    public DriversController(IDbContextFactory<F1TelemetryDbContext> dbFactory, DriverRepository repository) 
        : base(dbFactory, repository)
    {
        _driverRepository = repository;
    }
    
    [HttpGet("available")]
    public virtual async Task<ActionResult<IEnumerable<DriverDTO>>> GetAvailable()
    {
        IEnumerable<Driver> list = await _driverRepository.GetAvailable();
        IEnumerable<DriverDTO> dtoList = list.Select(m => m.MapToDTO(m));
        return Ok(dtoList);
    }
}
