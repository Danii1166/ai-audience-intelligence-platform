namespace AudienceIntel.Domain.Entities;

public sealed class PersonaProfile
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid AudienceId { get; init; }
    public required string Name { get; init; }
    public string Headline { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public IList<string> Traits { get; init; } = new List<string>();
    public IList<string> PainPoints { get; init; } = new List<string>();
    public IList<string> Goals { get; init; } = new List<string>();
    public IList<string> MessagingAngles { get; init; } = new List<string>();
    public IList<string> Industries { get; init; } = new List<string>();
    public string TypicalTitle { get; init; } = string.Empty;
    public DateTimeOffset GeneratedAt { get; init; } = DateTimeOffset.UtcNow;
}
