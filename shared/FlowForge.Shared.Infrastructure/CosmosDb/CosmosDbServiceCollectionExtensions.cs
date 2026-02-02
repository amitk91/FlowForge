using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FlowForge.Shared.Infrastructure.CosmosDb;

/// <summary>
/// Extension methods for registering Cosmos DB services
/// </summary>
public static class CosmosDbServiceCollectionExtensions
{
    /// <summary>
    /// Registers Cosmos DB client and container as singletons
    /// </summary>
    public static IServiceCollection AddCosmosDb(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Bind settings from appsettings.json
        var cosmosDbSection = configuration.GetSection(CosmosDbSettings.SectionName);
        services.Configure<CosmosDbSettings>(options =>
        {
            cosmosDbSection.Bind(options);
        });

        // Register CosmosClient as singleton
        services.AddSingleton<CosmosClient>(serviceProvider =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<CosmosDbSettings>>().Value;

            var clientOptions = new CosmosClientOptions
            {
                ApplicationName = settings.ApplicationName,
                MaxRetryAttemptsOnRateLimitedRequests = settings.MaxRetryAttempts,
                MaxRetryWaitTimeOnRateLimitedRequests = TimeSpan.FromSeconds(settings.MaxRetryWaitTimeInSeconds),
                SerializerOptions = new CosmosSerializationOptions
                {
                    PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
                }
            };

            // Use connection string if provided, otherwise use endpoint + key
            if (!string.IsNullOrEmpty(settings.ConnectionString))
            {
                return new CosmosClient(settings.ConnectionString, clientOptions);
            }
            else if (!string.IsNullOrEmpty(settings.Endpoint) && !string.IsNullOrEmpty(settings.AccountKey))
            {
                return new CosmosClient(settings.Endpoint, settings.AccountKey, clientOptions);
            }
            else
            {
                throw new InvalidOperationException(
                    "CosmosDb configuration must provide either ConnectionString or both Endpoint and AccountKey");
            }
        });

        // Register Container as singleton
        services.AddSingleton<Container>(serviceProvider =>
        {
            var cosmosClient = serviceProvider.GetRequiredService<CosmosClient>();
            var settings = serviceProvider.GetRequiredService<IOptions<CosmosDbSettings>>().Value;

            // Ensure database and container exist (only in development)
            if (settings.AutoCreateDatabaseAndContainer)
            {
                var database = cosmosClient.CreateDatabaseIfNotExistsAsync(
                    settings.DatabaseName,
                    settings.ThroughputRUs).GetAwaiter().GetResult();

                // Create container with email as partition key (matches User.PartitionKey)
                database.Database.CreateContainerIfNotExistsAsync(
                    settings.ContainerName,
                    "/email").GetAwaiter().GetResult();
            }

            return cosmosClient.GetContainer(settings.DatabaseName, settings.ContainerName);
        });

        return services;
    }
}