namespace AudienceIntel.Application.Abstractions;

/// <summary>
/// Optional LLM boundary for future Azure OpenAI wiring.
/// Current chat path uses retrieval over audience context and does not require a live model.
/// </summary>
public interface ILlmClient
{
    Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default);
}
