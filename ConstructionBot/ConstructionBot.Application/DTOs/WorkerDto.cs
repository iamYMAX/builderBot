using ConstructionBot.Domain.Enums;

namespace ConstructionBot.Application.DTOs;

public class WorkerDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public ServiceType ServiceType { get; set; }
    public string Description { get; set; } = string.Empty;
    public double AverageRating { get; set; }
    public List<string> PhotoUrls { get; set; } = new();
}

public class RegisterWorkerDto
{
    public long TelegramId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public ServiceType ServiceType { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<string> PhotoUrls { get; set; } = new();
}

public class ReviewDto
{
    public Guid WorkerId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}
