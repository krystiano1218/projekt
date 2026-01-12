using Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/admin").RequireAuthorization();

        // 1. Pobierz listę oczekujących wniosków
        group.MapGet("/applications", async (AppDbContext db, HttpContext ctx) =>
        {
            // Sprawdzenie "ręczne" czy user ma rolę Admin (bo w Minimal API atrybuty [Authorize] działają różnie)
            if (!ctx.User.IsInRole("Admin")) 
                return Results.Forbid();

            var pendingUsers = await db.Users
                .Where(u => u.IsHostPending == true)
                .Select(u => new { 
                    u.Id, 
                    u.Email, 
                    CreatedAt = u.CreatedAt // Zakładam, że user ma pole CreatedAt, jeśli nie, usuń tę linijkę
                })
                .ToListAsync();

            return Results.Ok(pendingUsers);
        });

        // 2. Zaakceptuj wniosek (Zmień na Owner)
        group.MapPost("/approve/{userId:guid}", async (Guid userId, AppDbContext db, HttpContext ctx) =>
        {
            if (!ctx.User.IsInRole("Admin")) return Results.Forbid();

            var user = await db.Users.FindAsync(userId);
            if (user == null) return Results.NotFound();

            user.Role = "Owner";
            user.IsHostPending = false; 
            
            await db.SaveChangesAsync();
            return Results.Ok("Zatwierdzono.");
        });

        // 3. Odrzuć wniosek (Zostaw jako User)
        group.MapPost("/reject/{userId:guid}", async (Guid userId, AppDbContext db, HttpContext ctx) =>
        {
            if (!ctx.User.IsInRole("Admin")) return Results.Forbid();

            var user = await db.Users.FindAsync(userId);
            if (user == null) return Results.NotFound();

            user.IsHostPending = false; 
            
            await db.SaveChangesAsync();
            return Results.Ok("Odrzucono.");
        });
    }
}