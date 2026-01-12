namespace Api.DTOs.Reservations;

public class UpdateReservationDto
{
    public string? GuestName { get; set; }
    public string? GuestEmail { get; set; }

    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }

    public string? Platform { get; set; }
}