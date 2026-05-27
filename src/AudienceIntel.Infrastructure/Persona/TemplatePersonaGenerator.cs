using AudienceIntel.Application.Abstractions;
using AudienceIntel.Domain.Entities;

namespace AudienceIntel.Infrastructure.Persona;

public sealed class TemplatePersonaGenerator : IPersonaGenerator
{
    public PersonaProfile Generate(Audience audience)
    {
        ArgumentNullException.ThrowIfNull(audience);
        if (audience.Leads.Count == 0)
        {
            throw new InvalidOperationException("Audience has no leads.");
        }

        var industries = audience.Leads
            .GroupBy(l => l.Industry, StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .Take(4)
            .ToList();

        var titles = audience.Leads
            .GroupBy(l => NormalizeTitle(l.Title), StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(g => g.Count())
            .Select(g => g.First().Title)
            .Take(3)
            .ToList();

        var seniorities = audience.Leads
            .Select(l => l.Seniority)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(3)
            .ToList();

        var avgSize = (int)audience.Leads.Average(l => l.CompanySize);
        var segment = audience.Segment;
        var primaryIndustry = industries.FirstOrDefault() ?? "B2B technology";
        var typicalTitle = titles.FirstOrDefault() ?? "Director of Revenue Operations";

        var traits = new List<string>
        {
            $"Operates in {segment}",
            $"Concentrated in {primaryIndustry}",
            $"Typical company size around {avgSize:N0} employees",
            $"Decision seniority: {string.Join(", ", seniorities)}"
        };

        foreach (var tag in audience.Leads.SelectMany(l => l.Tags).Distinct(StringComparer.OrdinalIgnoreCase).Take(3))
        {
            traits.Add($"Segment signal: {tag}");
        }

        return new PersonaProfile
        {
            AudienceId = audience.Id,
            Name = DerivePersonaName(segment, primaryIndustry),
            Headline = $"{typicalTitle} buying for {segment}",
            Summary =
                $"Primary ICP for {audience.Name}: {typicalTitle}-level buyers in {primaryIndustry} " +
                $"organizations (~{avgSize:N0} employees) evaluating audience intelligence and pipeline prioritization.",
            Traits = traits,
            PainPoints =
            [
                "Fragmented lead scoring across CRM and marketing automation",
                "Unclear ICP definition causing wasted outbound capacity",
                "Difficulty explaining why a segment converts before sales engagement"
            ],
            Goals =
            [
                "Prioritize high-fit, high-intent accounts for AE outreach",
                "Align marketing creative to persona messaging angles",
                "Reduce time-to-qualified-opportunity for the segment"
            ],
            MessagingAngles =
            [
                $"Speak to measurable fit/intent/engagement scoring for {segment}",
                $"Lead with {primaryIndustry} peer benchmarks and conversion patterns",
                "Position persona generation as a living ICP artifact, not a one-off workshop"
            ],
            Industries = industries,
            TypicalTitle = typicalTitle,
            GeneratedAt = DateTimeOffset.UtcNow
        };
    }

    private static string DerivePersonaName(string segment, string industry)
    {
        var segmentToken = segment.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "Growth";
        var industryToken = industry.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "B2B";
        return $"{segmentToken} {industryToken} Buyer";
    }

    private static string NormalizeTitle(string title)
    {
        if (title.Contains("VP", StringComparison.OrdinalIgnoreCase) ||
            title.Contains("Vice President", StringComparison.OrdinalIgnoreCase))
        {
            return "VP";
        }

        if (title.Contains("Director", StringComparison.OrdinalIgnoreCase))
        {
            return "Director";
        }

        if (title.Contains("Manager", StringComparison.OrdinalIgnoreCase))
        {
            return "Manager";
        }

        return title;
    }
}
