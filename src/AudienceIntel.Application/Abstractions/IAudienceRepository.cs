using AudienceIntel.Domain.Entities;

namespace AudienceIntel.Application.Abstractions;

public interface IAudienceRepository
{
    Task<IReadOnlyList<Audience>> ListAudiencesAsync(CancellationToken cancellationToken = default);

    Task<Audience?> GetAudienceAsync(Guid audienceId, CancellationToken cancellationToken = default);

    Task<Audience> AddAudienceAsync(Audience audience, CancellationToken cancellationToken = default);

    Task AddLeadsAsync(Guid audienceId, IEnumerable<Lead> leads, CancellationToken cancellationToken = default);

    Task UpdateLeadScoresAsync(Guid audienceId, IEnumerable<LeadScore> scores, CancellationToken cancellationToken = default);

    Task<PersonaProfile?> GetPersonaAsync(Guid audienceId, CancellationToken cancellationToken = default);

    Task SavePersonaAsync(PersonaProfile persona, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ChatTurn>> GetChatHistoryAsync(Guid audienceId, CancellationToken cancellationToken = default);

    Task AddChatTurnAsync(ChatTurn turn, CancellationToken cancellationToken = default);
}
