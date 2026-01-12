using Api.Auth;
using Api.Domain;
using Api.Domain.Models;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Api.Data;

namespace Api.Auth;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth");

        // Rejestracja
        group.MapPost("/register", async (RegisterRequest request, AppDbContext db, JwtTokenService tokenService) =>
        {
            var normalizedEmail = request.Email.Trim().ToLower();

            var existingUser = await db.Users
                .FirstOrDefaultAsync(u => u.Email == normalizedEmail);

            if (existingUser is not null)
            {
                return Results.BadRequest(new { message = "User with this email already exists." });
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = normalizedEmail,
                PasswordHash = passwordHash,
                Role = "User", // na razie domyślnie właściciel
                CreatedAt = DateTime.UtcNow
            };

            db.Users.Add(user);
            await db.SaveChangesAsync();

            var token = tokenService.GenerateToken(user);

            var response = new AuthResponse(user.Id, user.Email, user.Role, token);

            return Results.Created($"/users/{user.Id}", response);
        });

        // Logowanie
        group.MapPost("/login", async (LoginRequest request, AppDbContext db, JwtTokenService tokenService) =>
        {
            var normalizedEmail = request.Email.Trim().ToLower();

            var user = await db.Users
                .FirstOrDefaultAsync(u => u.Email == normalizedEmail);

            if (user is null)
            {
                // specjalnie nie zdradzamy, czy email istnieje
                return Results.Unauthorized();
            }

            var isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                return Results.Unauthorized();
            }

            var token = tokenService.GenerateToken(user);

            var response = new AuthResponse(user.Id, user.Email, user.Role, token);

            return Results.Ok(response);
        });

        return app;
    }
}