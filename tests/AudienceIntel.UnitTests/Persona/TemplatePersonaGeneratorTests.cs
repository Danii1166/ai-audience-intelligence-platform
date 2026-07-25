using AudienceIntel.Domain.Entities;
using AudienceIntel.Infrastructure.Persona;

namespace AudienceIntel.UnitTests.Persona;

public class TemplatePersonaGeneratorTests
{
    [Fact]
    public void Generate_IncludesSegmentTraitsAndIndustries()
    {
        var audience = new Audience
        {
            Name = "Cloud Buyers",
            Segment = "Mid-Market Cloud",
            Leads =
            [
                new Lead
                {
                    FullName = "Alex Kim",
                    Title = "Director of Cloud Ops",
                    Company = "Nimbus",
                    Industry = "Cloud Infrastructure",
                    CompanySize = 700,
                    Seniority = "Director",
                    FitSignal = 80,
                    IntentSignal = 70,
                    EngagementSignal = 65,
                    Tags = ["multi-cloud", "cost-control"]
                },
                new Lead
                {
                    FullName = "Blair Ng",
                    Title = "VP Infrastructure",
                    Company = "Stackline",
                    Industry = "Cloud Infrastructure",
                    CompanySize = 900,
                    Seniority = "VP",
                    FitSignal = 85,
                    IntentSignal = 75,
                    EngagementSignal = 70,
                    Tags = ["security-review"]
                },
                new Lead
                {
                    FullName = "Casey Ortiz",
                    Title = "Director Platform",
                    Company = "ByteHarbor",
                    Industry = "SaaS",
                    CompanySize = 600,
                    Seniority = "Director",
                    FitSignal = 72,
                    IntentSignal = 60,
                    EngagementSignal = 55,
                    Tags = ["multi-cloud"]
                }
            ]
        };

        var persona = new TemplatePersonaGenerator().Generate(audience);

        Assert.Contains(persona.Traits, t => t.Contains("Mid-Market Cloud", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(persona.Industries, i => i.Equals("Cloud Infrastructure", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(persona.Traits, t => t.Contains("multi-cloud", StringComparison.OrdinalIgnoreCase));
        Assert.False(string.IsNullOrWhiteSpace(persona.TypicalTitle));
        Assert.NotEmpty(persona.MessagingAngles);
    }
}
