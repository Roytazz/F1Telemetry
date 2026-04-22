using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using F1Telemetry.Api.Models;
using F1Telemetry.Api.Database;
using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : BaseController<Car, CarDTO>
{
    public CarsController(IDbContextFactory<F1TelemetryDbContext> dbFactory) : base(dbFactory)
    {
    }

    public async override Task<ActionResult<IEnumerable<CarDTO>>> GetAll()
    {
        return await ExecuteAsync(async (context) =>
        {
            IEnumerable<Car> list = await context.Set<Car>()
                .Include(c => c.Driver)
                .Include(c => c.Team)
                .ToListAsync();

            IEnumerable<CarDTO> dtoList = list.Select(m => m.MapToDTO(m));
            return Ok(dtoList);
        });
    }

    public async override Task<ActionResult<CarDTO>> GetById(int id)
    {
        return await ExecuteAsync(async (context) =>
        {
            Car? result = await context.Set<Car>()
                .Include(c => c.Driver)
                .Include(c => c.Team)
                .FirstOrDefaultAsync(c => c.Id == id);
            
            if (result == null) 
            {
                return NotFound();
            }
            return Ok(result.MapToDTO(result));
        });
    }
}
