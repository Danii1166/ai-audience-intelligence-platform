using AudienceIntel.Domain.Entities;

namespace AudienceIntel.Application.Contracts;

public static class Mappings
{
    public static AudienceSummaryDto ToSummary(this Audience audience) =>
        new(
            audience.Id,
            audience.Name,
            audience.Description,
            audience.Segment,
            audience.Leads.Count,
            audience.CreatedAt);

    public static LeadDto ToDto(this Lead lead) =>
        new(
            lead.Id,
            lead.AudienceId,
            lead.FullName,
            lead.Title,
            lead.Company,
            lead.Industry,
            lead.CompanySize,
            lead.Region,
            lead.Seniority,
            lead.FitSignal,
            lead.IntentSignal,
            lead.EngagementSignal,
            lead.Tags.ToList(),
            lead.Score?.ToDto());

    public static LeadScoreDto ToDto(this LeadScore score) =>
        new(score.Fit, score.Intent, score.Engagement, score.Composite, score.Tier, score.ScoredAt);

    public static PersonaDto ToDto(this PersonaProfile persona) =>
        new(
            persona.Id,
            persona.AudienceId,
            persona.Name,
            persona.Headline,
            persona.Summary,
            persona.Traits.ToList(),
            persona.PainPoints.ToList(),
            persona.Goals.ToList(),
            persona.MessagingAngles.ToList(),
            persona.Industries.ToList(),
            persona.TypicalTitle,
            persona.GeneratedAt);

    public static ChatResponseDto ToDto(this ChatTurn turn) =>
        new(
            turn.Id,
            turn.AudienceId,
            turn.Role.ToString(),
            turn.Content,
            turn.Refused,
            turn.CreatedAt);
}
