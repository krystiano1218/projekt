using Api.Data;
using Api.Domain.Models;
using Api.DTOs.Properties;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Globalization;

namespace Api.Endpoints;

public static class PropertyEndpoints
{
    public static void MapPropertyEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/properties");

        // 1. GET ALL
        group.MapGet("/", async (AppDbContext db) =>
        {
            var properties = await db.Properties
                .Select(p => new PropertyDto
                {
                    Id = p.Id,
                    OwnerId = p.OwnerId,
                    Name = p.Name,
                    Description = p.Description,
                    Address = p.Address,
                    PricePerNight = p.PricePerNight,
                    ImagePath = p.ImagePath,
                    CreatedAt = p.CreatedAt
                })
                .ToListAsync();

            return Results.Ok(properties);
        })
        .AllowAnonymous();

        // 2. GET SINGLE
        group.MapGet("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var property = await db.Properties.FindAsync(id);
            if (property == null) return Results.NotFound();

            var dto = new PropertyDto
            {
                Id = property.Id,
                OwnerId = property.OwnerId,
                Name = property.Name,
                Description = property.Description,
                Address = property.Address,
                PricePerNight = property.PricePerNight,
                ImagePath = property.ImagePath,
                CreatedAt = property.CreatedAt
            };

            return Results.Ok(dto);
        })
        .AllowAnonymous();

        // 3. CREATE (POST) - METODA "KULOODPORNA" (CZYTANIE Z FORMULARZA RĘCZNIE)
        group.MapPost("/", async (HttpContext ctx, AppDbContext db) =>
        {
            var userIdClaim = ctx.User.FindFirst("id")?.Value;
            if (userIdClaim == null) return Results.Unauthorized();
            var ownerId = Guid.Parse(userIdClaim);

            var form = await ctx.Request.ReadFormAsync();
            
            var name = form["Name"].ToString();
            var description = form["Description"].ToString();
            var address = form["Address"].ToString();
            
            // Parsowanie ceny (zabezpieczenie przed kropką/przecinkiem)
            if (!decimal.TryParse(form["PricePerNight"], NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
            {
                return Results.BadRequest("Invalid Price format");
            }

            var image = form.Files.GetFile("Image"); // Pobieramy plik o nazwie "Image"

            // Obsługa zdjęcia
            string? imagePath = null;
            if (image != null && image.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }
                imagePath = "/uploads/" + fileName;
            }

            var property = new Property
            {
                Id = Guid.NewGuid(),
                OwnerId = ownerId,
                Name = name,
                Description = description,
                Address = address,
                PricePerNight = price,
                ImagePath = imagePath,
                CreatedAt = DateTime.UtcNow
            };

            db.Properties.Add(property);
            await db.SaveChangesAsync();

            return Results.Created($"/properties/{property.Id}", new { id = property.Id });
        })
        .RequireAuthorization()
        .DisableAntiforgery();

        // 4. UPDATE (PUT) - TEŻ METODA RĘCZNA
        group.MapPut("/{id:guid}", async (Guid id, HttpContext ctx, AppDbContext db) =>
        {
            var prop = await db.Properties.FindAsync(id);
            if (prop == null) return Results.NotFound();

            var userIdClaim = ctx.User.FindFirst("id")?.Value;
            if (userIdClaim == null) return Results.Unauthorized();
            var userId = Guid.Parse(userIdClaim);

            if (prop.OwnerId != userId) return Results.Forbid();

            var form = await ctx.Request.ReadFormAsync();

            // Aktualizuj pola tekstowe, jeśli są w formularzu
            if (form.ContainsKey("Name")) prop.Name = form["Name"].ToString();
            if (form.ContainsKey("Description")) prop.Description = form["Description"].ToString();
            if (form.ContainsKey("Address")) prop.Address = form["Address"].ToString();
            if (form.ContainsKey("PricePerNight")) 
            {
                 decimal.TryParse(form["PricePerNight"], NumberStyles.Any, CultureInfo.InvariantCulture, out var price);
                 prop.PricePerNight = price;
            }

            // Aktualizuj zdjęcie
            var image = form.Files.GetFile("Image");
            if (image != null && image.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                
                // Usuń stare
                if (!string.IsNullOrEmpty(prop.ImagePath))
                {
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", prop.ImagePath.TrimStart('/'));
                    if (File.Exists(oldPath)) File.Delete(oldPath);
                }

                // Zapisz nowe
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }
                prop.ImagePath = "/uploads/" + fileName;
            }

            await db.SaveChangesAsync();
            return Results.Ok(new { message = "Zaktualizowano pomyślnie" });
        })
        .RequireAuthorization()
        .DisableAntiforgery();

        // 5. DELETE
        group.MapDelete("/{id:guid}", async (Guid id, AppDbContext db, HttpContext ctx) =>
        {
            var prop = await db.Properties.FindAsync(id);
            if (prop == null) return Results.NotFound();

            var userIdClaim = ctx.User.FindFirst("id")?.Value;
            if (userIdClaim == null) return Results.Unauthorized();
            var userId = Guid.Parse(userIdClaim);

            var isOwner = prop.OwnerId == userId;
            var isAdmin = ctx.User.IsInRole("Admin");

            if (!isOwner && !isAdmin) return Results.Forbid();

            if (!string.IsNullOrEmpty(prop.ImagePath))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", prop.ImagePath.TrimStart('/'));
                if (File.Exists(filePath)) File.Delete(filePath);
            }

            db.Properties.Remove(prop);
            await db.SaveChangesAsync();

            return Results.Ok(new { message = "Usunięto" });
        })
        .RequireAuthorization();
    }
}