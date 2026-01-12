using Microsoft.AspNetCore.Http;

namespace Api.DTOs.Properties;

public class CreatePropertyRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }

    // To pozwala przesyłać plik
    public IFormFile? Image { get; set; }
}