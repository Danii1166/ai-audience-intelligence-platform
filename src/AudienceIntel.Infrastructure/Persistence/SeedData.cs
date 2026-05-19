using AudienceIntel.Domain.Entities;

namespace AudienceIntel.Infrastructure.Persistence;

internal static class SeedData
{
    internal static readonly Guid DefaultAudienceId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static Audience CreateDefaultAudience()
    {
        var audience = new Audience
        {
            Id = DefaultAudienceId,
            Name = "Enterprise RevOps ICP",
            Description = "Mid-market and enterprise buyers evaluating audience intelligence for pipeline prioritization.",
            Segment = "Enterprise RevOps",
            CreatedAt = DateTimeOffset.UtcNow.AddDays(-14),
            Leads = new List<Lead>()
        };

        var leads = new[]
        {
            CreateLead(audience.Id, "Ava Chen", "VP Revenue Operations", "Northbeam Analytics", "SaaS", 1200, "North America", "VP", 92, 88, 81, ["demo-request", "pricing-page"]),
            CreateLead(audience.Id, "Marcus Reid", "Director of Demand Gen", "Helix Cloud", "Cloud Infrastructure", 850, "North America", "Director", 86, 74, 69, ["webinar", "case-study"]),
            CreateLead(audience.Id, "Priya Nair", "Head of Marketing Ops", "OrbitPay", "FinTech", 2100, "Europe", "Director", 78, 91, 72, ["intent-surge", "competitor-compare"]),
            CreateLead(audience.Id, "Jonah Blake", "Revenue Operations Manager", "LatticeWorks", "SaaS", 420, "North America", "Manager", 71, 63, 58, ["newsletter"]),
            CreateLead(audience.Id, "Sofia Alvarez", "VP Marketing", "Clearpath Logistics", "Logistics", 3400, "Latin America", "VP", 64, 55, 49, ["event"]),
            CreateLead(audience.Id, "Ethan Park", "Director Sales Ops", "BrightForge AI", "Artificial Intelligence", 680, "Asia Pacific", "Director", 88, 82, 76, ["product-trial", "roi-calculator"]),
            CreateLead(audience.Id, "Nina Kowalski", "Growth Marketing Lead", "PulseHealth", "HealthTech", 950, "Europe", "Manager", 59, 47, 61, ["content-download"]),
            CreateLead(audience.Id, "Diego Morales", "Chief Revenue Officer", "Summit ERP", "Enterprise Software", 5200, "North America", "C-level", 95, 79, 84, ["executive-brief", "security-review"])
        };

        audience.Leads = leads.ToList();
        return audience;
    }

    private static Lead CreateLead(
        Guid audienceId,
        string fullName,
        string title,
        string company,
        string industry,
        int companySize,
        string region,
        string seniority,
        double fit,
        double intent,
        double engagement,
        string[] tags) =>
        new()
        {
            AudienceId = audienceId,
            FullName = fullName,
            Title = title,
            Company = company,
            Industry = industry,
            CompanySize = companySize,
            Region = region,
            Seniority = seniority,
            FitSignal = fit,
            IntentSignal = intent,
            EngagementSignal = engagement,
            Tags = tags.ToList()
        };
}
