using AudienceIntel.Application.Options;
using AudienceIntel.Domain.Entities;
using AudienceIntel.Infrastructure.Scoring;
using Microsoft.Extensions.Options;

namespace AudienceIntel.UnitTests.Scoring;

public class WeightedLeadScoringServiceTests
{
    [Fact]
    public void Score_IsMonotonic_WhenFitSignalIncreases()
    {
        var sut = CreateSut(fit: 0.40, intent: 0.35, engagement: 0.25);
        var lower = sut.Score(CreateLead(fit: 40, intent: 50, engagement: 50));
        var higher = sut.Score(CreateLead(fit: 80, intent: 50, engagement: 50));

        Assert.True(higher.Composite > lower.Composite);
    }

    [Fact]
    public void Score_AppliesConfiguredWeights()
    {
        var sut = CreateSut(fit: 1.0, intent: 0.0, engagement: 0.0);
        var score = sut.Score(CreateLead(fit: 70, intent: 10, engagement: 10));

        Assert.Equal(70, score.Fit);
        Assert.Equal(70, score.Composite);
        Assert.Equal(10, score.Intent);
        Assert.Equal(10, score.Engagement);
    }

    [Fact]
    public void Score_IntentWeightDominates_WhenConfigured()
    {
        var sut = CreateSut(fit: 0.10, intent: 0.80, engagement: 0.10);
        var score = sut.Score(CreateLead(fit: 20, intent: 100, engagement: 20));

        Assert.Equal(84, score.Composite);
        Assert.Equal("Hot", score.Tier);
    }

    [Fact]
    public void Constructor_Throws_WhenWeightsDoNotSumToOne()
    {
        var options = Options.Create(new LeadScoringOptions
        {
            FitWeight = 0.5,
            IntentWeight = 0.5,
            EngagementWeight = 0.5
        });

        Assert.Throws<InvalidOperationException>(() => new WeightedLeadScoringService(options));
    }

    private static WeightedLeadScoringService CreateSut(double fit, double intent, double engagement) =>
        new(Options.Create(new LeadScoringOptions
        {
            FitWeight = fit,
            IntentWeight = intent,
            EngagementWeight = engagement,
            HotThreshold = 75,
            WarmThreshold = 50
        }));

    private static Lead CreateLead(double fit, double intent, double engagement) =>
        new()
        {
            FullName = "Test Lead",
            Title = "Director",
            Company = "Acme",
            Industry = "SaaS",
            CompanySize = 500,
            FitSignal = fit,
            IntentSignal = intent,
            EngagementSignal = engagement
        };
}
