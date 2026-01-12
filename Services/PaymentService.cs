using Api.Data;
using Api.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Api.Domain.Enums;

namespace Api.Services;

public class PaymentService
{
    private readonly AppDbContext _db;

    public PaymentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PaymentIntent> CreatePaymentIntentAsync(
        Guid reservationId,
        decimal amount)
    {
        var reservation = await _db.Reservations.FindAsync(reservationId)
            ?? throw new Exception("Reservation not found");

        var intent = new PaymentIntent
        {
            Id = Guid.NewGuid(),
            ReservationId = reservationId,
            Amount = amount
        };

        _db.PaymentIntents.Add(intent);
        await _db.SaveChangesAsync();

        return intent;
    }

    public async Task ConfirmPaymentAsync(Guid paymentIntentId)
    {
        var intent = await _db.PaymentIntents
            .Include(p => p.Reservation)
            .FirstOrDefaultAsync(p => p.Id == paymentIntentId)
            ?? throw new Exception("PaymentIntent not found");

        if (intent.Status != PaymentStatus.Pending)
            throw new Exception("Payment already processed");

        intent.Status = PaymentStatus.Succeeded;
        intent.CompletedAt = DateTime.UtcNow;

        intent.Reservation.Status = ReservationStatus.Approved;

        await _db.SaveChangesAsync();
    }
}