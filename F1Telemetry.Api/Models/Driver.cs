using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Api.Models;

public class Driver : IModelWithId, IMapper<Driver, DriverDTO>
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Abbriviation { get; set; } = string.Empty;

    public int Number { get; set; }

    public double TireWearIndex { get; set; }
    
    public double CornerIndex { get; set; }

    public int? TeamId { get; set; }
    public Team? Team { get; set; }
    
    public ICollection<LapTelemetry> LapTelemetry { get; set; } = new List<LapTelemetry>();

    public DriverDTO MapToDTO(Driver model) => new DriverDTO
    {
        Id = model.Id,
        Name = model.Name,
        Abbriviation = model.Abbriviation,
        Number = model.Number,
        TireWearIndex = model.TireWearIndex,
        CornerIndex = model.CornerIndex,
        Team = model.Team != null ? new IdAndDescriptionDTO() { Id = model.Team.Id, Description = model.Team.Name } : new IdAndDescriptionDTO()
    };

    public Driver MapFromDTO(DriverDTO dto) => new Driver
    {
        Id = dto.Id,
        Name = dto.Name,
        Abbriviation = dto.Abbriviation,
        Number = dto.Number,
        TireWearIndex = dto.TireWearIndex,
        CornerIndex = dto.CornerIndex,
        TeamId = dto.Team.Id
    };
}
