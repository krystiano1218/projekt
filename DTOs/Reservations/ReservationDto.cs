using Api.Domain.Models;

namespace Api.DTOs.Reservations;

public class ReservationDto
{
    public Guid Id { get; set; }
    public Guid PropertyId { get; set; }

    public string GuestName { get; set; } = string.Empty;
    public string GuestEmail { get; set; } = string.Empty;

    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }

    public string Platform { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public static ReservationDto FromEntity(Reservation r) => new()
    {
        Id = r.Id,
        PropertyId = r.PropertyId,
        GuestName = r.GuestName,
        GuestEmail = r.GuestEmail,
        CheckIn = r.CheckIn,
        CheckOut = r.CheckOut,
        Platform = r.Platform,
        Status = r.Status.ToString(),
        CreatedAt = r.CreatedAt
    };
}