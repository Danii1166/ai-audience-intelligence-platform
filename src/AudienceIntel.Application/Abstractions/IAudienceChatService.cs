using AudienceIntel.Domain.Entities;

namespace AudienceIntel.Application.Abstractions;

public interface IAudienceChatService
{
    Task<ChatTurn> AskAsync(
        Audience audience,
        PersonaProfile? persona,
        string question,
        CancellationToken cancellationToken = default);
}
