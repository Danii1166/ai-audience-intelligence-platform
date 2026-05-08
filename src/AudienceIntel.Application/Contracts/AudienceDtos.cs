namespace AudienceIntel.Application.Contracts;

public sealed record AudienceSummaryDto(
    Guid Id,
    string Name,
    string? Description,
    string Segment,
    int LeadCount,
    DateTimeOffset CreatedAt);

public sealed record LeadRecordDto(
    string FullName,
    string Title,
    string Company,
    string Industry,
    int CompanySize,
    string? Region,
    string? Seniority,
    double FitSignal,
    double IntentSignal,
    double EngagementSignal,
    IReadOnlyList<string>? Tags);

public sealed record UploadAudienceRequest(
    string Name,
    string? Description,
    string? Segment,
    IReadOnlyList<LeadRecordDto> Records);

public sealed record LeadDto(
    Guid Id,
    Guid AudienceId,
    string FullName,
    string Title,
    string Company,
    string Industry,
    int CompanySize,
    string Region,
    string Seniority,
    double FitSignal,
    double IntentSignal,
    double EngagementSignal,
    IReadOnlyList<string> Tags,
    LeadScoreDto? Score);

public sealed record LeadScoreDto(
    double Fit,
    double Intent,
    double Engagement,
    double Composite,
    string Tier,
    DateTimeOffset ScoredAt);

public sealed record PersonaDto(
    Guid Id,
    Guid AudienceId,
    string Name,
    string Headline,
    string Summary,
    IReadOnlyList<string> Traits,
    IReadOnlyList<string> PainPoints,
    IReadOnlyList<string> Goals,
    IReadOnlyList<string> MessagingAngles,
    IReadOnlyList<string> Industries,
    string TypicalTitle,
    DateTimeOffset GeneratedAt);

public sealed record ChatRequest(string Question);

public sealed record ChatResponseDto(
    Guid Id,
    Guid AudienceId,
    string Role,
    string Content,
    bool Refused,
    DateTimeOffset CreatedAt);

public sealed record ScoreLeadsResult(
    Guid AudienceId,
    int ScoredCount,
    IReadOnlyList<LeadDto> Leads);
