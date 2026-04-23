namespace AudienceIntel.Domain.Entities;

public sealed class Lead
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid AudienceId { get; set; }
    public required string FullName { get; init; }
    public required string Title { get; init; }
    public required string Company { get; init; }
    public required string Industry { get; init; }
    public int CompanySize { get; init; }
    public string Region { get; init; } = "North America";
    public string Seniority { get; init; } = "Manager";

    /// <summary>0–100 raw ICP fit signal (role, industry, company size).</summary>
    public double FitSignal { get; init; }

    /// <summary>0–100 buying-intent signal (content, demo, pricing page).</summary>
    public double IntentSignal { get; init; }

    /// <summary>0–100 engagement signal (email, webinar, product usage).</summary>
    public double EngagementSignal { get; init; }

    public IList<string> Tags { get; init; } = new List<string>();
    public LeadScore? Score { get; set; }
}
