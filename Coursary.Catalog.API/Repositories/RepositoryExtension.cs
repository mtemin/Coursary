using Coursary.Catalog.API.Options;
using MongoDB.Driver;

namespace Coursary.Catalog.API.Repositories;

public static class RepositoryExtension
{
    public static IServiceCollection AddDatabaseServiceExtension(this IServiceCollection services)
    {
        services.AddSingleton<IMongoClient, MongoClient>(provider =>
        {
            var options = provider.GetRequiredService<MongoOption>();
            return new MongoClient(options.ConnectionString);
        });


        services.AddScoped(provider =>
        {
            var mongoClient = provider.GetRequiredService<IMongoClient>();
            var options = provider.GetRequiredService<MongoOption>();
            return AppDbContext.Create(mongoClient.GetDatabase(options.DatabaseName));
        });
        
        return services;
    }
}