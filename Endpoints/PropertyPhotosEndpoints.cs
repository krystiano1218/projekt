using Api.Domain;
using Api.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Api.Data;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace Api.Endpoints;

public static class PropertyPhotosEndpoints
{
    public static IEndpointRouteBuilder MapPropertyPhotosEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/properties/{propertyId:guid}/photos")
               .DisableAntiforgery()
               .RequireAuthorization();

        // -----------------------
        // 1) UPLOAD PHOTO
        // -----------------------
        group.MapPost("/", async (Guid propertyId, AppDbContext db, IFormFile file) =>
        {
            var property = await db.Properties
                .Include(p => p.Photos)
                .FirstOrDefaultAsync(p => p.Id == propertyId);

            if (property is null)
                return Results.NotFound("Property not found");

            if (file is null || file.Length == 0)
                return Results.BadRequest("File is empty");

            // Generowanie nazwy i ścieżek
            var extension = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{extension}";
            
            // Ścieżka fizyczna na dysku (bezpieczna)
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
            
            var absolutePath = Path.Combine(uploadsFolder, fileName);

            // Zapis pliku
            using (var stream = new FileStream(absolutePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Ścieżka do bazy danych (z ukośnikiem na początku, spójnie z PropertyEndpoints)
            var dbPath = $"/uploads/{fileName}";

            // Zapis w bazie
            var photo = new PropertyPhoto
            {
                Id = Guid.NewGuid(),
                PropertyId = propertyId,
                FilePath = dbPath 
            };

            db.PropertyPhotos.Add(photo);
            await db.SaveChangesAsync();

            return Results.Created(dbPath, new
            {
                id = photo.Id,
                url = dbPath
            });
        });

        // -----------------------
        // 2) GET ALL PHOTOS
        // -----------------------
        group.MapGet("/", async (Guid propertyId, AppDbContext db) =>
        {
            var photos = await db.PropertyPhotos
                .Where(p => p.PropertyId == propertyId)
                .Select(p => new
                {
                    p.Id,
                    // FilePath ma już ukośnik na początku, więc nie dodajemy go ręcznie
                    url = p.FilePath 
                })
                .ToListAsync();

            return Results.Ok(photos);
        });

        // -----------------------
        // 3) DELETE PHOTO
        // -----------------------
        group.MapDelete("/{photoId:guid}", async (Guid propertyId, Guid photoId, AppDbContext db) =>
        {
            var photo = await db.PropertyPhotos
                .FirstOrDefaultAsync(p => p.PropertyId == propertyId && p.Id == photoId);

            if (photo is null)
                return Results.NotFound("Photo not found");

            // Usuwanie pliku fizycznego
            if (!string.IsNullOrEmpty(photo.FilePath))
            {
                // Usuwamy początkowy ukośnik "/" żeby Path.Combine zadziałał poprawnie
                var relativePath = photo.FilePath.TrimStart('/', '\\');
                var absolutePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath);

                if (File.Exists(absolutePath))
                {
                    File.Delete(absolutePath);
                }
            }

            db.PropertyPhotos.Remove(photo);
            await db.SaveChangesAsync();

            return Results.NoContent();
        });

        return app;
    }
}
