using Api.Data;
using Api.Auth;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

// --- TEJ LINIJKI BRAKOWAŁO U KRYSTIANA: ---
public record HostApplicationRequest(string Reason);
// -------------------------------------------

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/users").RequireAuthorization();

        // 1. Wniosek o hosta (z powodem)
        group.MapPost("/become-host", async (HostApplicationRequest req, AppDbContext db, HttpContext ctx) =>
        {
            var userIdClaim = ctx.User.FindFirst("id")?.Value;
            if (userIdClaim == null) return Results.Unauthorized();

            var userId = Guid.Parse(userIdClaim);
            var user = await db.Users.FindAsync(userId);

            if (user == null) return Results.NotFound();

            user.IsHostPending = true;
            user.HostApplicationReason = req.Reason; // Zapisujemy powód

            await db.SaveChangesAsync();

            return Results.Ok(new { message = "Wniosek wysłany do administratora." });
        });

        // 2. TAJNY ENDPOINT: Zrób mnie Adminem
        group.MapPost("/force-admin", async (AppDbContext db, HttpContext ctx, JwtTokenService tokenService) =>
        {
            var userIdClaim = ctx.User.FindFirst("id")?.Value;
            if (userIdClaim == null) return Results.Unauthorized();

            var userId = Guid.Parse(userIdClaim);
            var user = await db.Users.FindAsync(userId);

            if (user == null) return Results.NotFound();

            // Zmieniamy rolę
            user.Role = "Admin";
            user.IsHostPending = false; 

            await db.SaveChangesAsync();

            // Generujemy nowy token
            var newToken = tokenService.GenerateToken(user);

            return Results.Ok(new AuthResponse(user.Id, user.Email, user.Role, newToken));
        });
    }
}