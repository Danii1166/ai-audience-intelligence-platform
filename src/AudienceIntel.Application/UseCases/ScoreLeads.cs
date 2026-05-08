using AudienceIntel.Application.Abstractions;
using AudienceIntel.Application.Contracts;

namespace AudienceIntel.Application.UseCases;

public sealed class ScoreLeads
{
    private readonly IAudienceRepository _repository;
    private readonly ILeadScoringService _scoring;

    public ScoreLeads(IAudienceRepository repository, ILeadScoringService scoring)
    {
        _repository = repository;
        _scoring = scoring;
    }

    public async Task<ScoreLeadsResult> ExecuteAsync(Guid audienceId, CancellationToken cancellationToken = default)
    {
        var audience = await _repository.GetAudienceAsync(audienceId, cancellationToken)
            ?? throw new KeyNotFoundException($"Audience '{audienceId}' was not found.");

        var scores = _scoring.ScoreMany(audience.Leads);
        await _repository.UpdateLeadScoresAsync(audienceId, scores, cancellationToken);

        var refreshed = await _repository.GetAudienceAsync(audienceId, cancellationToken)
            ?? throw new KeyNotFoundException($"Audience '{audienceId}' was not found after scoring.");

        return new ScoreLeadsResult(
            audienceId,
            refreshed.Leads.Count,
            refreshed.Leads.OrderByDescending(l => l.Score?.Composite ?? 0).Select(l => l.ToDto()).ToList());
    }
}
