namespace F1Telemetry.Shared.DTOs;

public class LapTelemetryDTO
{
    public int Id { get; set; }
    public IdAndDescriptionDTO Driver { get; set; } = new IdAndDescriptionDTO();
    public IdAndDescriptionDTO Race { get; set; } = new IdAndDescriptionDTO();
    public int Lap { get; set; }
    public bool Pitstop { get; set; }
    public double Sector1Time { get; set; }
    public double Sector2Time { get; set; }
    public double Sector3Time { get; set; }
}
