using Api.Domain.Models;

namespace Api.DTOs.Tasks;

public class TaskResponse
{
    public Guid Id { get; set; }
    public Guid ReservationId { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public string Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public static TaskResponse FromEntity(TaskItem t) =>
        new()
        {
            Id = t.Id,
            ReservationId = t.ReservationId,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status.ToString(),
            CreatedAt = t.CreatedAt,
            CompletedAt = t.CompletedAt
        };
}