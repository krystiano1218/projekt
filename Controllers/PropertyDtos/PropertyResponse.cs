using Api.Domain.Models;

namespace Api.Controllers.PropertyDtos;

public class PropertyResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public DateTime CreatedAt { get; set; }

    public static PropertyResponse FromEntity(Property p)
        => new()
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Address = p.Address,
            PricePerNight = p.PricePerNight,
            CreatedAt = p.CreatedAt
        };
}