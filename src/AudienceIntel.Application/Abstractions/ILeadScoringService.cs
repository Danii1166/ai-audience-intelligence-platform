using AudienceIntel.Domain.Entities;

namespace AudienceIntel.Application.Abstractions;

public interface ILeadScoringService
{
    LeadScore Score(Lead lead);

    IReadOnlyList<LeadScore> ScoreMany(IEnumerable<Lead> leads);
}
