using F1Telemetry.Api.Database;
using F1Telemetry.Api.Models;
using F1Telemetry.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace F1Telemetry.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RacesController : BaseController<Race, RaceDTO>
{
    public RacesController(IDbContextFactory<F1TelemetryDbContext> dbFactory) : base(dbFactory)
    {
    }

    public async override Task<ActionResult<IEnumerable<RaceDTO>>> GetAll()
    {
        return await ExecuteAsync(async (context) =>
        {
            IEnumerable<Race> list = await context.Set<Race>()
                .Include(r => r.Track)
                .ToListAsync();

            IEnumerable<RaceDTO> dtoList = list.Select(m => m.MapToDTO(m));
            return Ok(dtoList);
        });
    }

    public async override Task<ActionResult<RaceDTO>> GetById(int id)
    {
        return await ExecuteAsync(async (context) =>
        {
            Race? result = await context.Set<Race>()
                .Include(r => r.Track)
                .FirstOrDefaultAsync(r => r.Id == id);
            
            if (result == null) 
            {
                return NotFound();
            }
            return Ok(result.MapToDTO(result));
        });
    }
}
