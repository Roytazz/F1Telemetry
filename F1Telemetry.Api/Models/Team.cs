using System;
using System.ComponentModel.DataAnnotations.Schema;
using F1Telemetry.Shared.DTOs;

namespace F1Telemetry.Api.Models;

public class Team : IModelWithId, IMapper<Team, TeamDTO>
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Color { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public double PerformanceIndex { get; set; }

    public Team MapFromDTO(TeamDTO dto) => new Team
    {
        Id = dto.Id,
        Name = dto.Name,
        Color = dto.Color,
        Icon = dto.Icon,
        PerformanceIndex = dto.PerformanceIndex
    };

    public TeamDTO MapToDTO(Team model) => new TeamDTO
    {
        Id = model.Id,
        Name = model.Name,
        Color = model.Color,
        Icon = model.Icon,
        PerformanceIndex = model.PerformanceIndex
    };
}
