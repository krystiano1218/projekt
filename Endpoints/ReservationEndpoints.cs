using Api.Data;
using Api.Domain.Models;
using Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

// Proste DTO dla żądania
public record CreateReservationReq(Guid PropertyId, DateTime StartDate, DateTime EndDate, decimal TotalPrice);

public static class ReservationEndpoints
{
    public static void MapReservationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/reservations").RequireAuthorization();

        // 1. Zrób rezerwację
        group.MapPost("/", async (CreateReservationReq dto, AppDbContext db, HttpContext ctx) =>
        {
            var userIdClaim = ctx.User.FindFirst("id")?.Value;
            if (userIdClaim == null) return Results.Unauthorized();
            var userId = Guid.Parse(userIdClaim);

            var reservation = new Reservation
            {
                Id = Guid.NewGuid(),
                PropertyId = dto.PropertyId,
                UserId = userId,
                CheckIn = dto.StartDate.ToUniversalTime(),
                CheckOut = dto.EndDate.ToUniversalTime(),
                TotalPrice = dto.TotalPrice,
                
                // ZMIANA: Używamy Approved zamiast Confirmed (bo pewnie taki ma w Enumie)
                // Jeśli to też nie zadziała, niech Krystian wpisze tu: (ReservationStatus)1
                Status = ReservationStatus.Approved 
            };

            db.Reservations.Add(reservation);
            await db.SaveChangesAsync();

            return Results.Ok(new { message = "Zarezerwowano!", id = reservation.Id });
        });

        // 2. Pobierz "Moje Rezerwacje"
        group.MapGet("/my", async (AppDbContext db, HttpContext ctx) =>
        {
            var userIdClaim = ctx.User.FindFirst("id")?.Value;
            if (userIdClaim == null) return Results.Unauthorized();
            var userId = Guid.Parse(userIdClaim);

            var myReservations = await db.Reservations
                .Include(r => r.Property)
                .Where(r => r.UserId == userId)
                // ZMIANA: Sortujemy PRZED Selectem, żeby używać nazwy CheckIn z bazy
                .OrderByDescending(r => r.CheckIn) 
                .Select(r => new 
                {
                    r.Id,
                    StartDate = r.CheckIn,   
                    EndDate = r.CheckOut,    
                    r.TotalPrice,
                    Status = r.Status.ToString(),
                    
                    PropertyTitle = r.Property.Name,
                    PropertyImage = r.Property.ImagePath ?? "", 
                    PropertyAddress = r.Property.Address
                })
                .ToListAsync();

            return Results.Ok(myReservations);
        });
    }
}