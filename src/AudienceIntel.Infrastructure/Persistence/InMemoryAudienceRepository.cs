using System.Collections.Concurrent;
using AudienceIntel.Application.Abstractions;
using AudienceIntel.Domain.Entities;

namespace AudienceIntel.Infrastructure.Persistence;

public sealed class InMemoryAudienceRepository : IAudienceRepository
{
    private readonly ConcurrentDictionary<Guid, Audience> _audiences = new();
    private readonly ConcurrentDictionary<Guid, PersonaProfile> _personas = new();
    private readonly ConcurrentDictionary<Guid, List<ChatTurn>> _chats = new();
    private readonly object _gate = new();

    public InMemoryAudienceRepository(ILeadScoringService scoring)
    {
        var seeded = SeedData.CreateDefaultAudience();
        foreach (var lead in seeded.Leads)
        {
            lead.Score = scoring.Score(lead);
        }

        _audiences[seeded.Id] = seeded;
    }

    public Task<IReadOnlyList<Audience>> ListAudiencesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        IReadOnlyList<Audience> list = _audiences.Values
            .OrderByDescending(a => a.CreatedAt)
            .Select(CloneAudience)
            .ToList();
        return Task.FromResult(list);
    }

    public Task<Audience?> GetAudienceAsync(Guid audienceId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(
            _audiences.TryGetValue(audienceId, out var audience) ? CloneAudience(audience) : null);
    }

    public Task<Audience> AddAudienceAsync(Audience audience, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(audience);
        _audiences[audience.Id] = CloneAudience(audience);
        return Task.FromResult(CloneAudience(audience));
    }

    public Task AddLeadsAsync(Guid audienceId, IEnumerable<Lead> leads, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_audiences.TryGetValue(audienceId, out var audience))
        {
            throw new KeyNotFoundException($"Audience '{audienceId}' was not found.");
        }

        lock (_gate)
        {
            foreach (var lead in leads)
            {
                lead.AudienceId = audienceId;
                audience.Leads.Add(CloneLead(lead));
            }
        }

        return Task.CompletedTask;
    }

    public Task UpdateLeadScoresAsync(
        Guid audienceId,
        IEnumerable<LeadScore> scores,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_audiences.TryGetValue(audienceId, out var audience))
        {
            throw new KeyNotFoundException($"Audience '{audienceId}' was not found.");
        }

        var map = scores.ToDictionary(s => s.LeadId);
        lock (_gate)
        {
            foreach (var lead in audience.Leads)
            {
                if (map.TryGetValue(lead.Id, out var score))
                {
                    lead.Score = CloneScore(score);
                }
            }
        }

        return Task.CompletedTask;
    }

    public Task<PersonaProfile?> GetPersonaAsync(Guid audienceId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(
            _personas.TryGetValue(audienceId, out var persona) ? ClonePersona(persona) : null);
    }

    public Task SavePersonaAsync(PersonaProfile persona, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(persona);
        _personas[persona.AudienceId] = ClonePersona(persona);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<ChatTurn>> GetChatHistoryAsync(
        Guid audienceId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!_chats.TryGetValue(audienceId, out var turns))
        {
            return Task.FromResult<IReadOnlyList<ChatTurn>>(Array.Empty<ChatTurn>());
        }

        lock (_gate)
        {
            return Task.FromResult<IReadOnlyList<ChatTurn>>(turns.Select(CloneTurn).ToList());
        }
    }

    public Task AddChatTurnAsync(ChatTurn turn, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(turn);
        var list = _chats.GetOrAdd(turn.AudienceId, _ => new List<ChatTurn>());
        lock (_gate)
        {
            list.Add(CloneTurn(turn));
        }

        return Task.CompletedTask;
    }

    private static Audience CloneAudience(Audience source) =>
        new()
        {
            Id = source.Id,
            Name = source.Name,
            Description = source.Description,
            Segment = source.Segment,
            CreatedAt = source.CreatedAt,
            Leads = source.Leads.Select(CloneLead).ToList()
        };

    private static Lead CloneLead(Lead source) =>
        new()
        {
            Id = source.Id,
            AudienceId = source.AudienceId,
            FullName = source.FullName,
            Title = source.Title,
            Company = source.Company,
            Industry = source.Industry,
            CompanySize = source.CompanySize,
            Region = source.Region,
            Seniority = source.Seniority,
            FitSignal = source.FitSignal,
            IntentSignal = source.IntentSignal,
            EngagementSignal = source.EngagementSignal,
            Tags = source.Tags.ToList(),
            Score = source.Score is null ? null : CloneScore(source.Score)
        };

    private static LeadScore CloneScore(LeadScore source) =>
        new()
        {
            LeadId = source.LeadId,
            Fit = source.Fit,
            Intent = source.Intent,
            Engagement = source.Engagement,
            Composite = source.Composite,
            Tier = source.Tier,
            ScoredAt = source.ScoredAt
        };

    private static PersonaProfile ClonePersona(PersonaProfile source) =>
        new()
        {
            Id = source.Id,
            AudienceId = source.AudienceId,
            Name = source.Name,
            Headline = source.Headline,
            Summary = source.Summary,
            Traits = source.Traits.ToList(),
            PainPoints = source.PainPoints.ToList(),
            Goals = source.Goals.ToList(),
            MessagingAngles = source.MessagingAngles.ToList(),
            Industries = source.Industries.ToList(),
            TypicalTitle = source.TypicalTitle,
            GeneratedAt = source.GeneratedAt
        };

    private static ChatTurn CloneTurn(ChatTurn source) =>
        new()
        {
            Id = source.Id,
            AudienceId = source.AudienceId,
            Role = source.Role,
            Content = source.Content,
            Refused = source.Refused,
            CreatedAt = source.CreatedAt
        };
}
