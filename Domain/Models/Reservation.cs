using Api.Domain.Enums;

namespace Api.Domain.Models;

public class Reservation
{
    public Guid Id { get; set; }

    // ===== PROPERTY =====
    public Guid PropertyId { get; set; }
    public Property? Property { get; set; }

    // ===== USER (NOWE) =====
    public Guid UserId { get; set; }
    public User? User { get; set; }

    // ===== DANE GOŚCIA =====
    public string GuestName { get; set; } = string.Empty;
    public string GuestEmail { get; set; } = string.Empty;

    // ===== TERMIN =====
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }

    // ===== STATUS (NOWE) =====
    public ReservationStatus Status { get; set; }
        = ReservationStatus.Pending;

    // ===== META =====
    public string Platform { get; set; } = "Manual";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ===== TASKI =====
    public List<TaskItem> Tasks { get; set; } = new();

    public decimal TotalPrice { get; set; }

    
}