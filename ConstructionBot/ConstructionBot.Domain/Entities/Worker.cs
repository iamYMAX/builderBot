using ConstructionBot.Domain.Enums;

namespace ConstructionBot.Domain.Entities;

public class Worker
{
    public Guid Id { get; set; }
    public long TelegramId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public ServiceType ServiceType { get; set; }
    public string Description { get; set; } = string.Empty;
    public double AverageRating { get; set; }
    public bool IsApproved { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Photo> Photos { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
}
