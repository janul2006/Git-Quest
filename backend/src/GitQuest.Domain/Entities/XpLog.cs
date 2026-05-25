namespace GitQuest.Domain.Entities;

public sealed class XpLog
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public int Amount { get; set; }

    public string Source { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
}
