namespace Api.Domain.Models;

public class PropertyPhoto
{
    public Guid Id { get; set; }
    public Guid PropertyId { get; set; }

    public string FilePath { get; set; } = string.Empty;

    // Navigation
    public Property? Property { get; set; }
}