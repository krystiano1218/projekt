namespace Api.DTOs.Properties;

public class PropertyDto
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public string? ImagePath { get; set; }

    public decimal PricePerNight { get; set; }
    public DateTime CreatedAt { get; set; }
}
