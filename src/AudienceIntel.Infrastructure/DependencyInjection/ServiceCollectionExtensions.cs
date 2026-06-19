using AudienceIntel.Application.Abstractions;
using AudienceIntel.Application.Options;
using AudienceIntel.Infrastructure.Chat;
using AudienceIntel.Infrastructure.Llm;
using AudienceIntel.Infrastructure.Persistence;
using AudienceIntel.Infrastructure.Persona;
using AudienceIntel.Infrastructure.Scoring;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AudienceIntel.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<LeadScoringOptions>(configuration.GetSection(LeadScoringOptions.SectionName));

        services.AddSingleton<ILeadScoringService, WeightedLeadScoringService>();
        services.AddSingleton<IPersonaGenerator, TemplatePersonaGenerator>();
        services.AddSingleton<IAudienceChatService, RetrievalAudienceChatService>();
        services.AddSingleton<IAudienceRepository, InMemoryAudienceRepository>();

        var llmMode = configuration["Llm:Mode"] ?? "Null";
        if (string.Equals(llmMode, "Echo", StringComparison.OrdinalIgnoreCase))
        {
            services.AddSingleton<ILlmClient, EchoLlmClient>();
        }
        else
        {
            services.AddSingleton<ILlmClient, NullLlmClient>();
        }

        return services;
    }
}
