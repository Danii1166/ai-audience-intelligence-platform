using AudienceIntel.Application.Abstractions;
using AudienceIntel.Application.Contracts;
using AudienceIntel.Application.UseCases;

namespace AudienceIntel.Api.Endpoints;

public static class AudienceEndpoints
{
    public static IEndpointRouteBuilder MapAudienceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/audiences").WithTags("Audiences");

        group.MapGet("/", async (IAudienceRepository repo, CancellationToken ct) =>
        {
            var audiences = await repo.ListAudiencesAsync(ct);
            return Results.Ok(audiences.Select(a => a.ToSummary()));
        })
        .WithName("ListAudiences")
        .Produces<IEnumerable<AudienceSummaryDto>>();

        group.MapGet("/{audienceId:guid}", async (Guid audienceId, IAudienceRepository repo, CancellationToken ct) =>
        {
            var audience = await repo.GetAudienceAsync(audienceId, ct);
            return audience is null
                ? Results.NotFound(Problem(audienceId))
                : Results.Ok(audience.ToSummary());
        })
        .WithName("GetAudience")
        .Produces<AudienceSummaryDto>()
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", async (UploadAudienceRequest request, UploadAudience useCase, CancellationToken ct) =>
        {
            try
            {
                var summary = await useCase.ExecuteAsync(request, ct);
                return Results.Created($"/api/audiences/{summary.Id}", summary);
            }
            catch (ArgumentException ex)
            {
                return Results.Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest, title: "Invalid audience upload");
            }
        })
        .WithName("UploadAudience")
        .Produces<AudienceSummaryDto>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/{audienceId:guid}/leads", async (Guid audienceId, IAudienceRepository repo, CancellationToken ct) =>
        {
            var audience = await repo.GetAudienceAsync(audienceId, ct);
            if (audience is null)
            {
                return Results.NotFound(Problem(audienceId));
            }

            var leads = audience.Leads
                .OrderByDescending(l => l.Score?.Composite ?? 0)
                .Select(l => l.ToDto());
            return Results.Ok(leads);
        })
        .WithName("ListLeads")
        .Produces<IEnumerable<LeadDto>>()
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{audienceId:guid}/score", async (Guid audienceId, ScoreLeads useCase, CancellationToken ct) =>
        {
            try
            {
                var result = await useCase.ExecuteAsync(audienceId, ct);
                return Results.Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Audience not found");
            }
        })
        .WithName("ScoreLeads")
        .Produces<ScoreLeadsResult>()
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{audienceId:guid}/persona", async (Guid audienceId, GeneratePersona useCase, CancellationToken ct) =>
        {
            try
            {
                var persona = await useCase.ExecuteAsync(audienceId, ct);
                return Results.Ok(persona);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Audience not found");
            }
            catch (InvalidOperationException ex)
            {
                return Results.Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest, title: "Persona generation failed");
            }
        })
        .WithName("GeneratePersona")
        .Produces<PersonaDto>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/{audienceId:guid}/persona", async (Guid audienceId, IAudienceRepository repo, CancellationToken ct) =>
        {
            var audience = await repo.GetAudienceAsync(audienceId, ct);
            if (audience is null)
            {
                return Results.NotFound(Problem(audienceId));
            }

            var persona = await repo.GetPersonaAsync(audienceId, ct);
            return persona is null
                ? Results.NotFound(new { detail = $"No persona for audience '{audienceId}'." })
                : Results.Ok(persona.ToDto());
        })
        .WithName("GetPersona")
        .Produces<PersonaDto>()
        .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/{audienceId:guid}/chat", async (
            Guid audienceId,
            ChatRequest request,
            AskAudienceQuestion useCase,
            CancellationToken ct) =>
        {
            try
            {
                var response = await useCase.ExecuteAsync(audienceId, request.Question, ct);
                return Results.Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Audience not found");
            }
            catch (ArgumentException ex)
            {
                return Results.Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest, title: "Invalid chat request");
            }
        })
        .WithName("AskAudienceQuestion")
        .Produces<ChatResponseDto>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapGet("/{audienceId:guid}/chat", async (Guid audienceId, IAudienceRepository repo, CancellationToken ct) =>
        {
            var audience = await repo.GetAudienceAsync(audienceId, ct);
            if (audience is null)
            {
                return Results.NotFound(Problem(audienceId));
            }

            var history = await repo.GetChatHistoryAsync(audienceId, ct);
            return Results.Ok(history.Select(t => t.ToDto()));
        })
        .WithName("GetChatHistory")
        .Produces<IEnumerable<ChatResponseDto>>()
        .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static object Problem(Guid audienceId) =>
        new { detail = $"Audience '{audienceId}' was not found." };
}
