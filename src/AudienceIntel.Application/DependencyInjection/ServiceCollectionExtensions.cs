using AudienceIntel.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace AudienceIntel.Application.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<UploadAudience>();
        services.AddScoped<ScoreLeads>();
        services.AddScoped<GeneratePersona>();
        services.AddScoped<AskAudienceQuestion>();
        return services;
    }
}
