namespace AudienceIntel.Application.Options;

public sealed class LeadScoringOptions
{
    public const string SectionName = "LeadScoring";

    /// <summary>Weight for ICP fit (must sum with Intent + Engagement to 1.0).</summary>
    public double FitWeight { get; set; } = 0.40;

    public double IntentWeight { get; set; } = 0.35;

    public double EngagementWeight { get; set; } = 0.25;

    public double HotThreshold { get; set; } = 75;

    public double WarmThreshold { get; set; } = 50;
}
