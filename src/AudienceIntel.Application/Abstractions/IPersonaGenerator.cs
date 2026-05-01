using AudienceIntel.Domain.Entities;

namespace AudienceIntel.Application.Abstractions;

public interface IPersonaGenerator
{
    PersonaProfile Generate(Audience audience);
}
