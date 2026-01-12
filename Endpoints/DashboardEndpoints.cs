using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class DashboardEndpoints
{
    public static IEndpointRouteBuilder MapDashboardEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/dashboard")
            .RequireAuthorization();

        // =========================================
        // 1. Summary
        // =========================================
        group.MapGet("/summary", async (AppDbContext db, HttpContext ctx) =>
        {
            var userId = Guid.Parse(ctx.User.FindFirst("id")!.Value);

            var reservations = await db.Reservations
                .Include(r => r.Property)
                .Where(r => r.Property!.OwnerId == userId)
                .ToListAsync();

            var tasks = await db.TaskItems
                .Include(t => t.Reservation)
                .ThenInclude(r => r.Property)
                .Where(t => t.Reservation!.Property!.OwnerId == userId)
                .ToListAsync();

            return Results.Ok(new
            {
                reservationsCount = reservations.Count,
                tasksPending = tasks.Count(t => t.Status == Api.Domain.Models.TaskStatus.Pending),
                tasksCompleted = tasks.Count(t => t.Status == Api.Domain.Models.TaskStatus.Completed),
            });
        });

        // =========================================
        // 2. Upcoming reservations
        // =========================================
        group.MapGet("/upcoming", async (AppDbContext db, HttpContext ctx) =>
        {
            var userId = Guid.Parse(ctx.User.FindFirst("id")!.Value);

            var data = await db.Reservations
                .Include(r => r.Property)
                .Where(r => r.Property!.OwnerId == userId)
                .OrderBy(r => r.CheckIn)
                .Select(r => new
                {
                    r.Id,
                    r.GuestName,
                    r.GuestEmail,
                    r.CheckIn,
                    r.CheckOut,
                    nights = (r.CheckOut - r.CheckIn).Days,
                    totalPrice = (r.CheckOut - r.CheckIn).Days * r.Property!.PricePerNight,
                    property = new { r.Property.Name, r.Property.Address }
                })
                .ToListAsync();

            return Results.Ok(data);
        });

        // =========================================
        // 3. Today arrivals & departures
        // =========================================
        group.MapGet("/today", async (AppDbContext db, HttpContext ctx) =>
        {
            var userId = Guid.Parse(ctx.User.FindFirst("id")!.Value);
            var today = DateTime.UtcNow.Date;

            // 🚀 UWAGA: Zero Include, tylko selekcja DTO – cykl NIE MOŻE powstać
            var todayData = await db.Reservations
                .Where(r => r.Property!.OwnerId == userId)
                .Select(r => new
                {
                    r.Id,
                    r.GuestName,
                    r.GuestEmail,
                    r.CheckIn,
                    r.CheckOut,
                    Property = new
                    {
                        r.Property!.Name,
                        r.Property!.Address
                    }
                })
                .ToListAsync();

            var checkins = todayData.Where(r => r.CheckIn.Date == today);
            var checkouts = todayData.Where(r => r.CheckOut.Date == today);

            return Results.Ok(new
            {
                checkins,
                checkouts
            });
        });

        // =========================================
        // 4. Revenue
        // =========================================
        group.MapGet("/revenue", async (AppDbContext db, HttpContext ctx) =>
        {
            var userId = Guid.Parse(ctx.User.FindFirst("id")!.Value);

            var reservations = await db.Reservations
                .Include(r => r.Property)
                .Where(r => r.Property!.OwnerId == userId)
                .ToListAsync();

            var revenue = reservations.Sum(r =>
            {
                var nights = (r.CheckOut - r.CheckIn).Days;
                return nights * r.Property!.PricePerNight;
            });

            return Results.Ok(new { totalRevenue = revenue });
        });

        return app;
    }
}