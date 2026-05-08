using AudienceIntel.Application.Abstractions;
using AudienceIntel.Application.Contracts;
using AudienceIntel.Domain.Entities;
using AudienceIntel.Domain.Enums;

namespace AudienceIntel.Application.UseCases;

public sealed class AskAudienceQuestion
{
    private readonly IAudienceRepository _repository;
    private readonly IAudienceChatService _chat;

    public AskAudienceQuestion(IAudienceRepository repository, IAudienceChatService chat)
    {
        _repository = repository;
        _chat = chat;
    }

    public async Task<ChatResponseDto> ExecuteAsync(
        Guid audienceId,
        string question,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            throw new ArgumentException("Question is required.", nameof(question));
        }

        var audience = await _repository.GetAudienceAsync(audienceId, cancellationToken)
            ?? throw new KeyNotFoundException($"Audience '{audienceId}' was not found.");

        var persona = await _repository.GetPersonaAsync(audienceId, cancellationToken);

        var userTurn = new ChatTurn
        {
            AudienceId = audienceId,
            Role = ChatRole.User,
            Content = question.Trim()
        };
        await _repository.AddChatTurnAsync(userTurn, cancellationToken);

        var assistant = await _chat.AskAsync(audience, persona, question.Trim(), cancellationToken);
        await _repository.AddChatTurnAsync(assistant, cancellationToken);
        return assistant.ToDto();
    }
}
