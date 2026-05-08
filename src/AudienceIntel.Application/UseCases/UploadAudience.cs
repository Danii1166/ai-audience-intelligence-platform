using AudienceIntel.Application.Abstractions;
using AudienceIntel.Application.Contracts;
using AudienceIntel.Domain.Entities;

namespace AudienceIntel.Application.UseCases;

public sealed class UploadAudience
{
    private readonly IAudienceRepository _repository;
    private readonly ILeadScoringService _scoring;

    public UploadAudience(IAudienceRepository repository, ILeadScoringService scoring)
    {
        _repository = repository;
        _scoring = scoring;
    }

    public async Task<AudienceSummaryDto> ExecuteAsync(
        UploadAudienceRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException("Audience name is required.", nameof(request));
        }

        if (request.Records is null || request.Records.Count == 0)
        {
            throw new ArgumentException("At least one lead record is required.", nameof(request));
        }

        var audience = new Audience
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Segment = string.IsNullOrWhiteSpace(request.Segment) ? "General B2B" : request.Segment.Trim()
        };

        var leads = request.Records.Select(r => new Lead
        {
            AudienceId = audience.Id,
            FullName = r.FullName.Trim(),
            Title = r.Title.Trim(),
            Company = r.Company.Trim(),
            Industry = r.Industry.Trim(),
            CompanySize = Math.Max(1, r.CompanySize),
            Region = string.IsNullOrWhiteSpace(r.Region) ? "North America" : r.Region.Trim(),
            Seniority = string.IsNullOrWhiteSpace(r.Seniority) ? "Manager" : r.Seniority.Trim(),
            FitSignal = Clamp(r.FitSignal),
            IntentSignal = Clamp(r.IntentSignal),
            EngagementSignal = Clamp(r.EngagementSignal),
            Tags = (r.Tags ?? Array.Empty<string>()).Where(t => !string.IsNullOrWhiteSpace(t)).ToList()
        }).ToList();

        foreach (var lead in leads)
        {
            lead.Score = _scoring.Score(lead);
        }

        audience.Leads = leads;
        await _repository.AddAudienceAsync(audience, cancellationToken);
        return audience.ToSummary();
    }

    private static double Clamp(double value) => Math.Clamp(value, 0, 100);
}
