namespace ConstructionBot.Infrastructure.Telegram.States;

public enum RegistrationState
{
    None,
    AwaitingName,
    AwaitingPhone,
    AwaitingServiceType,
    AwaitingDescription,
    AwaitingPhotos
}

public class UserState
{
    public RegistrationState State { get; set; }
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public int? ServiceType { get; set; }
    public string? Description { get; set; }
    public List<string> PhotoFileIds { get; set; } = new();
}
