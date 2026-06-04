using AudienceIntel.Application.Abstractions;
using AudienceIntel.Application.Options;
using AudienceIntel.Domain.Entities;
using Microsoft.Extensions.Options;

namespace AudienceIntel.Infrastructure.Scoring;

public sealed class WeightedLeadScoringService : ILeadScoringService
{
    private readonly LeadScoringOptions _options;

    public WeightedLeadScoringService(IOptions<LeadScoringOptions> options)
    {
        _options = options.Value;
        ValidateWeights(_options);
    }

    public LeadScore Score(Lead lead)
    {
        ArgumentNullException.ThrowIfNull(lead);

        var fit = Clamp(lead.FitSignal);
        var intent = Clamp(lead.IntentSignal);
        var engagement = Clamp(lead.EngagementSignal);

        var composite = Math.Round(
            (fit * _options.FitWeight) +
            (intent * _options.IntentWeight) +
            (engagement * _options.EngagementWeight),
            2,
            MidpointRounding.AwayFromZero);

        return new LeadScore
        {
            LeadId = lead.Id,
            Fit = fit,
            Intent = intent,
            Engagement = engagement,
            Composite = composite,
            Tier = ResolveTier(composite),
            ScoredAt = DateTimeOffset.UtcNow
        };
    }

    public IReadOnlyList<LeadScore> ScoreMany(IEnumerable<Lead> leads) =>
        leads.Select(Score).ToList();

    private string ResolveTier(double composite)
    {
        if (composite >= _options.HotThreshold)
        {
            return "Hot";
        }

        if (composite >= _options.WarmThreshold)
        {
            return "Warm";
        }

        return "Cold";
    }

    private static double Clamp(double value) => Math.Clamp(value, 0, 100);

    private static void ValidateWeights(LeadScoringOptions options)
    {
        var sum = options.FitWeight + options.IntentWeight + options.EngagementWeight;
        if (Math.Abs(sum - 1.0) > 0.001)
        {
            throw new InvalidOperationException(
                $"Lead scoring weights must sum to 1.0 (got {sum:F3}).");
        }
    }
}
