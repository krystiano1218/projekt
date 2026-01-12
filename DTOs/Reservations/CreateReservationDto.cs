namespace Api.DTOs.Reservations;

public class CreateReservationDto
{
    public string GuestName { get; set; } = string.Empty;
    public string GuestEmail { get; set; } = string.Empty;

    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }

    // np. "Booking", "Airbnb", "Manual"
    public string Platform { get; set; } = "Manual";
}