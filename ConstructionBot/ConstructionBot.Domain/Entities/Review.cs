namespace ConstructionBot.Domain.Entities;

public class Review
{
    public Guid Id { get; set; }
    public Guid WorkerId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Worker? Worker { get; set; }
}
