using Api.Data;
using Api.Domain.Enums;
using Api.Domain.Models;
using Api.DTOs.Reservations;
using Microsoft.EntityFrameworkCore;

namespace Api.Services;

public class ReservationService
{
    private readonly AppDbContext _context;

    private const int PendingLockMinutes = 15;

    public ReservationService(AppDbContext context)
    {
        _context = context;
    }

    // ==========================================
    // CREATE RESERVATION (z taskami + transakcją)
    // ==========================================
    public async Task<Reservation> CreateReservationAsync(
    Guid propertyId,
    Guid userId,
    DateTime checkIn,
    DateTime checkOut,
    string guestName,
    string guestEmail,
    string platform)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // 1️⃣ Auto-cancel przeterminowanych Pending
            await AutoCancelExpiredPendingsAsync();

            // 2️⃣ Walidacja dat
            if (checkIn >= checkOut)
                throw new Exception("Check-in must be before check-out");

            // 3️⃣ Kolizje: Approved + świeży Pending
            const int PendingLockMinutes = 15;
            var pendingLockUntil = DateTime.UtcNow.AddMinutes(-PendingLockMinutes);

            var hasConflict = await _context.Reservations.AnyAsync(r =>
                r.PropertyId == propertyId &&
                (
                    r.Status == ReservationStatus.Approved ||
                    (
                        r.Status == ReservationStatus.Pending &&
                        r.CreatedAt >= pendingLockUntil
                    )
                ) &&
                r.CheckIn < checkOut &&
                checkIn < r.CheckOut
            );

            if (hasConflict)
                throw new Exception("Selected dates are not available");

            // 4️⃣ Tworzenie rezerwacji
            var reservation = new Reservation
            {
                Id = Guid.NewGuid(),
                PropertyId = propertyId,
                UserId = userId,
                GuestName = guestName,
                GuestEmail = guestEmail,
                CheckIn = checkIn,
                CheckOut = checkOut,
                Platform = platform,
                Status = ReservationStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            // 5️⃣ 🔥 AUTOMATYCZNE TASKI 🔥
            reservation.Tasks.AddRange(new[]
            {
                new TaskItem
                {
                    Id = Guid.NewGuid(),
                    ReservationId = reservation.Id,
                    Title = "Prepare apartment",
                    Description = "Prepare apartment before guest arrival",
                    Status = Api.Domain.Models.TaskStatus.Pending
                },
                new TaskItem
                {
                    Id = Guid.NewGuid(),
                    ReservationId = reservation.Id,
                    Title = "Send welcome message",
                    Description = "Send welcome message to the guest",
                    Status = Api.Domain.Models.TaskStatus.Pending
                },
                new TaskItem
                {
                    Id = Guid.NewGuid(),
                    ReservationId = reservation.Id,
                    Title = "Cleaning after checkout",
                    Description = "Clean apartment after guest checkout",
                    Status = Api.Domain.Models.TaskStatus.Pending
                }
            });

            // 6️⃣ Zapis (Reservation + TaskItem w jednej transakcji)
            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            // 7️⃣ Commit transakcji
            await transaction.CommitAsync();

            return reservation;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // ==========================================
    // AVAILABILITY (Approved + świeży Pending)
    // ==========================================
    public async Task<List<AvailabilityRangeDto>> GetAvailabilityAsync(Guid propertyId)
    {
        var pendingLockUntil = DateTime.UtcNow.AddMinutes(-PendingLockMinutes);

        return await _context.Reservations
            .Where(r =>
                r.PropertyId == propertyId &&
                (
                    r.Status == ReservationStatus.Approved ||
                    (
                        r.Status == ReservationStatus.Pending &&
                        r.CreatedAt >= pendingLockUntil
                    )
                )
            )
            .OrderBy(r => r.CheckIn)
            .Select(r => new AvailabilityRangeDto
            {
                Start = r.CheckIn,
                End = r.CheckOut
            })
            .ToListAsync();
    }

    // ==========================================
    // APPROVE
    // ==========================================
    public async Task ApproveReservationAsync(Guid reservationId, Guid ownerId)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Property)
            .FirstOrDefaultAsync(r => r.Id == reservationId);

        if (reservation is null)
            throw new InvalidOperationException("Reservation not found.");

        if (reservation.Property!.OwnerId != ownerId)
            throw new UnauthorizedAccessException();

        if (reservation.Status != ReservationStatus.Pending)
            throw new InvalidOperationException("Only pending reservations can be approved.");

        reservation.Status = ReservationStatus.Approved;
        await _context.SaveChangesAsync();
    }

    // ==========================================
    // CANCEL
    // ==========================================
    public async Task CancelReservationAsync(Guid reservationId, Guid userId, bool isOwner)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Property)
            .FirstOrDefaultAsync(r => r.Id == reservationId);

        if (reservation is null)
            throw new InvalidOperationException("Reservation not found.");

        var canCancel =
            (isOwner && reservation.Property!.OwnerId == userId) ||
            (!isOwner && reservation.UserId == userId);

        if (!canCancel)
            throw new UnauthorizedAccessException();

        if (reservation.Status == ReservationStatus.Cancelled)
            throw new InvalidOperationException("Reservation already cancelled.");

        reservation.Status = ReservationStatus.Cancelled;
        await _context.SaveChangesAsync();
    }

    // ==========================================
    // AUTO-CANCEL EXPIRED PENDING
    // ==========================================
    private async Task AutoCancelExpiredPendingsAsync()
    {
        var expirationTime = DateTime.UtcNow.AddMinutes(-PendingLockMinutes);

        var expiredPendings = await _context.Reservations
            .Where(r =>
                r.Status == ReservationStatus.Pending &&
                r.CreatedAt < expirationTime
            )
            .ToListAsync();

        if (expiredPendings.Count == 0)
            return;

        foreach (var reservation in expiredPendings)
        {
            reservation.Status = ReservationStatus.Cancelled;
        }

        await _context.SaveChangesAsync();
    }
}