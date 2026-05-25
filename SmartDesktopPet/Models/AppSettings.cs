namespace SmartDesktopPet.Models;

public sealed class AppSettings
{
    public bool AutoMoveEnabled { get; set; } = true;
    public bool ProactiveMessagesEnabled { get; set; } = true;
    public bool Topmost { get; set; } = true;
    public double PetSize { get; set; } = 160;
    public double MovementSeconds { get; set; } = 2.5;
    public int MoveIntervalSeconds { get; set; } = 6;
    public int ProactiveMessageIntervalSeconds { get; set; } = 25;
}
