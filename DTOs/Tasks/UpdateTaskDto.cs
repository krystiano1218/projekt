namespace Api.DTOs.Tasks;

public class UpdateTaskDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Status { get; set; } // Pending, InProgress, Completed
}