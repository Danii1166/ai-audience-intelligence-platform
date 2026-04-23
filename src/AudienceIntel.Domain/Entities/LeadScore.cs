namespace AudienceIntel.Domain.Entities;

public sealed class LeadScore
{
    public Guid LeadId { get; init; }
    public double Fit { get; init; }
    public double Intent { get; init; }
    public double Engagement { get; init; }
    public double Composite { get; init; }
    public string Tier { get; init; } = "Warm";
    public DateTimeOffset ScoredAt { get; init; } = DateTimeOffset.UtcNow;
}
