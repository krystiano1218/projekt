public class PropertyResponse
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Address { get; set; } = "";
    public decimal PricePerNight { get; set; }
    public List<string> Photos { get; set; } = new();
}
