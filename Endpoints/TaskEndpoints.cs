using Api.Data;
using Api.DTOs.Tasks;
using Api.Domain.Models;
using Microsoft.EntityFrameworkCore;
using DomainTaskStatus = Api.Domain.Models.TaskStatus; // ← alias

namespace Api.Endpoints;

public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/tasks")
            .RequireAuthorization();

        // =============================
        // GET TASKS OF RESERVATION
        // =============================
        group.MapGet("/reservations/{reservationId:guid}",
            async (Guid reservationId, AppDbContext db, HttpContext ctx) =>
        {
            var userId = Guid.Parse(ctx.User.FindFirst("id")!.Value);

            var reservation = await db.Reservations
                .Include(r => r.Property)
                .FirstOrDefaultAsync(r => r.Id == reservationId);

            if (reservation == null)
                return Results.NotFound("Reservation not found");

            if (reservation.Property.OwnerId != userId)
                return Results.Forbid();

            var tasks = await db.TaskItems
                .Where(t => t.ReservationId == reservationId)
                .ToListAsync();

            return Results.Ok(tasks.Select(TaskResponse.FromEntity));
        });

        // =============================
        // CREATE TASK
        // =============================
        group.MapPost("/reservations/{reservationId:guid}",
            async (Guid reservationId, CreateTaskDto dto, AppDbContext db, HttpContext ctx) =>
        {
            var userId = Guid.Parse(ctx.User.FindFirst("id")!.Value);

            var reservation = await db.Reservations
                .Include(r => r.Property)
                .FirstOrDefaultAsync(r => r.Id == reservationId);

            if (reservation == null)
                return Results.NotFound("Reservation not found");

            if (reservation.Property.OwnerId != userId)
                return Results.Forbid();

            var task = new TaskItem
            {
                Id = Guid.NewGuid(),
                ReservationId = reservationId,
                Title = dto.Title,
                Description = dto.Description,
                Status = DomainTaskStatus.Pending
            };

            db.TaskItems.Add(task);
            await db.SaveChangesAsync();

            return Results.Created($"/tasks/{task.Id}", TaskResponse.FromEntity(task));
        });

        // =============================
        // UPDATE TASK
        // =============================
        group.MapPut("/{taskId:guid}", async (Guid taskId, UpdateTaskDto dto, AppDbContext db, HttpContext ctx) =>
        {
            var userId = Guid.Parse(ctx.User.FindFirst("id")!.Value);

            var task = await db.TaskItems
                .Include(t => t.Reservation)
                .ThenInclude(r => r.Property)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null)
                return Results.NotFound("Task not found");

            if (task.Reservation.Property.OwnerId != userId)
                return Results.Forbid();

            if (dto.Title != null)
                task.Title = dto.Title;

            if (dto.Description != null)
                task.Description = dto.Description;

            if (dto.Status != null)
            {
                if (Enum.TryParse<DomainTaskStatus>(dto.Status, true, out var parsedStatus))
                {
                    task.Status = parsedStatus;

                    if (parsedStatus == DomainTaskStatus.Completed)
                        task.CompletedAt = DateTime.UtcNow;
                }
                else
                {
                    return Results.BadRequest("Invalid status value");
                }
            }

            await db.SaveChangesAsync();

            return Results.Ok(TaskResponse.FromEntity(task));
        });

        // =============================
        // DELETE TASK
        // =============================
        group.MapDelete("/{taskId:guid}",
            async (Guid taskId, AppDbContext db, HttpContext ctx) =>
        {
            var userId = Guid.Parse(ctx.User.FindFirst("id")!.Value);

            var task = await db.TaskItems
                .Include(t => t.Reservation)
                .ThenInclude(r => r.Property)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null)
                return Results.NotFound("Task not found");

            if (task.Reservation.Property.OwnerId != userId)
                return Results.Forbid();

            db.TaskItems.Remove(task);
            await db.SaveChangesAsync();

            return Results.NoContent();
        });

        // =============================
        // FILTERED TASK LIST
        // =============================
        group.MapGet("/", async (AppDbContext db, HttpContext ctx,
            string? status, Guid? propertyId, Guid? reservationId,
            DateTime? dateFrom, DateTime? dateTo) =>
        {
            var userId = Guid.Parse(ctx.User.FindFirst("id")!.Value);

            var query = db.TaskItems
                .Include(t => t.Reservation)
                .ThenInclude(r => r.Property)
                .Where(t => t.Reservation!.Property!.OwnerId == userId)
                .AsQueryable();

            // Status filter
            if (!string.IsNullOrWhiteSpace(status) &&
                Enum.TryParse<DomainTaskStatus>(status, true, out var parsedStatus))
            {
                query = query.Where(t => t.Status == parsedStatus);
            }

            // Property filter
            if (propertyId.HasValue)
            {
                query = query.Where(t => t.Reservation!.PropertyId == propertyId.Value);
            }

            // Reservation filter
            if (reservationId.HasValue)
            {
                query = query.Where(t => t.ReservationId == reservationId.Value);
            }

            // Date filters
            if (dateFrom.HasValue)
                query = query.Where(t => t.CreatedAt >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(t => t.CreatedAt <= dateTo.Value);

            var tasks = await query
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return Results.Ok(tasks.Select(TaskResponse.FromEntity));
        });

        return app;
    }
}