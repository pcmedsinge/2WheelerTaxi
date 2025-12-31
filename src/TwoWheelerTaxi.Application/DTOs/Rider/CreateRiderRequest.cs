namespace TwoWheelerTaxi.Application.DTOs.Rider;

public class CreateRiderRequest
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
}
