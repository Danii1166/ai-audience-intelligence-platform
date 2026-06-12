using AudienceIntel.Application.Abstractions;

namespace AudienceIntel.Infrastructure.Llm;

/// <summary>No-op LLM client used when no external model is configured.</summary>
public sealed class NullLlmClient : ILlmClient
{
    public Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(string.Empty);
    }
}
