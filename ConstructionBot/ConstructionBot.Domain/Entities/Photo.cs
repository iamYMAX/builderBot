namespace ConstructionBot.Domain.Entities;

public class Photo
{
    public int Id { get; set; }
    public Guid WorkerId { get; set; }
    public string Url { get; set; } = string.Empty;
    public Worker? Worker { get; set; }
}
