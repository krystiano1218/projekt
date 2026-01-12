namespace Api.Domain.Models;

public class User
{
    public Guid Id { get; set; }

    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "User";

    public bool IsHostPending { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string? HostApplicationReason { get; set; } 

    // Navigation
    public List<Property> Properties { get; set; } = new();
}