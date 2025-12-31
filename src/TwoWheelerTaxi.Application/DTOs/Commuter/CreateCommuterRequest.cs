namespace TwoWheelerTaxi.Application.DTOs.Commuter;

public class CreateCommuterRequest
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
}
