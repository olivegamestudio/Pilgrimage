using Microsoft.Extensions.DependencyInjection;

namespace Pilgrimage;

public static class Registrations
{
    public static IServiceCollection AddPilgrimage(this IServiceCollection services)
    {
        services.AddSingleton<QuestSystem>();
        return services;
    }
}
