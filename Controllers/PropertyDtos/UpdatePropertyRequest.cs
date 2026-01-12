using Microsoft.AspNetCore.Http;

namespace Api.DTOs.Properties;

public class UpdatePropertyRequest
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Address { get; set; }
    public decimal? PricePerNight { get; set; }

    public IFormFile? Image { get; set; }
}