namespace AudienceIntel.Domain.Entities;

public sealed class Audience
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; init; }
    public string? Description { get; init; }
    public string Segment { get; init; } = "General B2B";
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public IList<Lead> Leads { get; set; } = new List<Lead>();
}
