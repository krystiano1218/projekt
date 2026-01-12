using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Domain.Models;

public class Property
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")] 
    public decimal PricePerNight { get; set; }

    public string? ImagePath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Reservation> Reservations { get; set; } = new();
    public List<PropertyPhoto> Photos { get; set; } = new();
}

