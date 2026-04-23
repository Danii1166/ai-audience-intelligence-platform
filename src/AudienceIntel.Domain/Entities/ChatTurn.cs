using AudienceIntel.Domain.Enums;

namespace AudienceIntel.Domain.Entities;

public sealed class ChatTurn
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid AudienceId { get; init; }
    public ChatRole Role { get; init; }
    public required string Content { get; init; }
    public bool Refused { get; init; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}
