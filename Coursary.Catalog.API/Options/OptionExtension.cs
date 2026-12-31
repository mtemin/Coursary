using Microsoft.Extensions.Options;

namespace Coursary.Catalog.API.Options;

public static class OptionExtension
{
    public static IServiceCollection AddOptionsExtension(this IServiceCollection services)
    {
        
        services.AddSingleton<MongoOption>(provider => provider.GetRequiredService<IOptions<MongoOption>>().Value);
        
        return services;
    }
}