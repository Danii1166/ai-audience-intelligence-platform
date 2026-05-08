using AudienceIntel.Application.Abstractions;
using AudienceIntel.Application.Contracts;

namespace AudienceIntel.Application.UseCases;

public sealed class GeneratePersona
{
    private readonly IAudienceRepository _repository;
    private readonly IPersonaGenerator _generator;

    public GeneratePersona(IAudienceRepository repository, IPersonaGenerator generator)
    {
        _repository = repository;
        _generator = generator;
    }

    public async Task<PersonaDto> ExecuteAsync(Guid audienceId, CancellationToken cancellationToken = default)
    {
        var audience = await _repository.GetAudienceAsync(audienceId, cancellationToken)
            ?? throw new KeyNotFoundException($"Audience '{audienceId}' was not found.");

        if (audience.Leads.Count == 0)
        {
            throw new InvalidOperationException("Cannot generate a persona for an audience with no leads.");
        }

        var persona = _generator.Generate(audience);
        await _repository.SavePersonaAsync(persona, cancellationToken);
        return persona.ToDto();
    }
}
