namespace Api.Domain.Models;

public enum PaymentStatus
{
    Pending,
    Succeeded,
    Failed,
    Cancelled
}

public class PaymentIntent
{
    public Guid Id { get; set; }

    public Guid ReservationId { get; set; }
    public Reservation Reservation { get; set; } = null!;

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "PLN";

    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}