namespace Api.DTOs.Properties;

public class UpdatePropertyDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Address { get; set; }
    public decimal? PricePerNight { get; set; }
}