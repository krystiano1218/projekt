using System.ComponentModel.DataAnnotations;

namespace Api.Domain.Models;

public class TaskItem
{
    public Guid Id { get; set; }

    [Required]
    public Guid ReservationId { get; set; }
    public Reservation Reservation { get; set; }

    [Required]
    public string Title { get; set; }

    public string? Description { get; set; }

    public TaskStatus Status { get; set; } = TaskStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    public Guid? AssignedToUserId { get; set; }
    public User? AssignedToUser { get; set; }
}

public enum TaskStatus
{
    Pending,
    InProgress,
    Completed
}