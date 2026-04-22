using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Api.Models;

public class Car : IModelWithId, IMapper<Car, CarDTO>
{
    public int Id { get; set; }
    
    [Required]
    public int DriverId { get; set; }
    public Driver? Driver { get; set; }

    [Required]
    public int TeamId { get; set; }
    public Team? Team { get; set; }

    [NotMapped]
    public IEnumerable<LapTime> LapTimes { get; } = Enumerable.Empty<LapTime>();

    public Car MapFromDTO(CarDTO dto) => new Car
    {
        Id = dto.Id,
        DriverId = dto.Driver.Id,
        TeamId = dto.Team.Id
    };

    public CarDTO MapToDTO(Car model) => new CarDTO
    {
        Id = model.Id,
        Driver = model.Driver != null ? new Driver().MapToDTO(model.Driver) : new DriverDTO(),
        Team = model.Team != null ? new Team().MapToDTO(model.Team) : new TeamDTO()
    };
}
