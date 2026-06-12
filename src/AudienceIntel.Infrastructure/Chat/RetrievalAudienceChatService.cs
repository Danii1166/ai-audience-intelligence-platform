using System.Text;
using AudienceIntel.Application.Abstractions;
using AudienceIntel.Domain.Entities;
using AudienceIntel.Domain.Enums;

namespace AudienceIntel.Infrastructure.Chat;

public sealed class RetrievalAudienceChatService : IAudienceChatService
{
    private static readonly string[] OutOfScopeMarkers =
    [
        "write code",
        "hack",
        "password",
        "medical advice",
        "legal advice",
        "stock tip",
        "cryptocurrency",
        "personal gossip",
        "unrelated to",
        "weather",
        "sports score",
        "recipe"
    ];

    private readonly ILlmClient _llm;

    public RetrievalAudienceChatService(ILlmClient llm)
    {
        _llm = llm;
    }

    public async Task<ChatTurn> AskAsync(
        Audience audience,
        PersonaProfile? persona,
        string question,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(audience);
        ArgumentException.ThrowIfNullOrWhiteSpace(question);

        if (IsOutOfScope(question))
        {
            return new ChatTurn
            {
                AudienceId = audience.Id,
                Role = ChatRole.Assistant,
                Refused = true,
                Content =
                    "I can only answer questions about this audience's leads, scores, industries, " +
                    "persona traits, and messaging angles. Rephrase within that scope."
            };
        }

        var context = BuildContext(audience, persona);
        var answer = ComposeRetrievalAnswer(audience, persona, question, context);

        // Optional LLM hook for future Azure OpenAI; Null/Echo implementations leave retrieval answer intact.
        _ = await _llm.CompleteAsync(
            "You are an audience intelligence assistant. Prefer grounded facts from context.",
            $"{context}\n\nQuestion: {question}\nDraft answer: {answer}",
            cancellationToken);

        return new ChatTurn
        {
            AudienceId = audience.Id,
            Role = ChatRole.Assistant,
            Refused = false,
            Content = answer
        };
    }

    internal static bool IsOutOfScope(string question)
    {
        var q = question.Trim().ToLowerInvariant();
        if (q.Length < 3)
        {
            return true;
        }

        return OutOfScopeMarkers.Any(m => q.Contains(m, StringComparison.Ordinal));
    }

    private static string BuildContext(Audience audience, PersonaProfile? persona)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Audience: {audience.Name} ({audience.Segment})");
        sb.AppendLine($"Leads: {audience.Leads.Count}");

        if (persona is not null)
        {
            sb.AppendLine($"Persona: {persona.Name} — {persona.Headline}");
            sb.AppendLine($"Traits: {string.Join("; ", persona.Traits)}");
        }

        foreach (var lead in audience.Leads.OrderByDescending(l => l.Score?.Composite ?? 0).Take(5))
        {
            sb.AppendLine(
                $"- {lead.FullName}, {lead.Title} @ {lead.Company} ({lead.Industry}) " +
                $"score={lead.Score?.Composite:F1} tier={lead.Score?.Tier}");
        }

        return sb.ToString();
    }

    private static string ComposeRetrievalAnswer(
        Audience audience,
        PersonaProfile? persona,
        string question,
        string context)
    {
        var q = question.ToLowerInvariant();
        var top = audience.Leads
            .OrderByDescending(l => l.Score?.Composite ?? 0)
            .Take(3)
            .ToList();

        if (q.Contains("persona") || q.Contains("icp") || q.Contains("trait"))
        {
            if (persona is null)
            {
                return
                    $"No persona has been generated for {audience.Name} yet. " +
                    "Generate a persona to view ICP traits and messaging angles.";
            }

            return
                $"{persona.Name} ({persona.Headline}). Key traits: {string.Join("; ", persona.Traits)}. " +
                $"Pain points: {string.Join("; ", persona.PainPoints.Take(2))}.";
        }

        if (q.Contains("hot") || q.Contains("top") || q.Contains("priorit") || q.Contains("score"))
        {
            if (top.Count == 0)
            {
                return "This audience has no scored leads yet.";
            }

            var lines = top.Select(l =>
                $"{l.FullName} ({l.Company}) — composite {l.Score?.Composite:F1} ({l.Score?.Tier})");
            return $"Top prioritized leads in {audience.Name}: {string.Join("; ", lines)}.";
        }

        if (q.Contains("industry") || q.Contains("segment") || q.Contains("company"))
        {
            var industries = audience.Leads
                .GroupBy(l => l.Industry)
                .OrderByDescending(g => g.Count())
                .Select(g => $"{g.Key} ({g.Count()})");
            return
                $"{audience.Name} is positioned as {audience.Segment}. " +
                $"Industry mix: {string.Join(", ", industries)}.";
        }

        if (q.Contains("message") || q.Contains("pitch") || q.Contains("angle"))
        {
            if (persona?.MessagingAngles.Count > 0)
            {
                return $"Recommended messaging angles: {string.Join(" | ", persona.MessagingAngles)}.";
            }

            return
                $"For {audience.Segment}, emphasize weighted fit/intent/engagement scoring " +
                "and clear ICP definition before expanding outbound.";
        }

        var summaryLead = top.FirstOrDefault();
        return
            $"Based on {audience.Leads.Count} leads in {audience.Name} ({audience.Segment})" +
            (summaryLead is null
                ? "."
                : $", the highest composite score is {summaryLead.FullName} at {summaryLead.Company} " +
                  $"({summaryLead.Score?.Composite:F1}).") +
            " Ask about top scores, industries, persona traits, or messaging angles for more detail.";
    }
}
