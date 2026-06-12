using AudienceIntel.Application.Abstractions;

namespace AudienceIntel.Infrastructure.Llm;

/// <summary>Echo implementation for local plumbing tests ahead of Azure OpenAI.</summary>
public sealed class EchoLlmClient : ILlmClient
{
    public Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult($"[echo] {userPrompt}");
    }
}
