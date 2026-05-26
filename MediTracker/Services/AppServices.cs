using Microsoft.Extensions.DependencyInjection;

namespace MediTracker.Services;

public static class AppServices
{
    private static IServiceProvider? services;

    public static void Initialize(IServiceProvider serviceProvider)
    {
        services = serviceProvider;
    }

    public static T GetRequiredService<T>() where T : notnull
    {
        if (services is null)
        {
            throw new InvalidOperationException("Services have not been initialized.");
        }

        return services.GetRequiredService<T>();
    }
}
