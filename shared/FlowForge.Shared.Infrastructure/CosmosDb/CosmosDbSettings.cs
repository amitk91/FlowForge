namespace FlowForge.Shared.Infrastructure.CosmosDb;

/// <summary>
/// Configuration settings for Azure Cosmos DB connection
/// Binds from appsettings.json CosmosDb section
/// </summary>
public class CosmosDbSettings
{
    /// <summary>
    /// Section name in configuration file
    /// </summary>
    public const string SectionName = "CosmosDb";

    /// <summary>
    /// Cosmos DB connection string (contains endpoint and key)
    /// Use this OR set Endpoint and AccountKey separately
    /// </summary>
    public string? ConnectionString { get; set; }

    /// <summary>
    /// Cosmos DB account endpoint URL
    /// Example: https://your-account.documents.azure.com:443/
    /// Required if ConnectionString is not provided
    /// </summary>
    public string? Endpoint { get; set; }

    /// <summary>
    /// Cosmos DB account key for authentication
    /// Required if ConnectionString is not provided and not using RBAC
    /// </summary>
    public string? AccountKey { get; set; }

    /// <summary>
    /// Name of the database
    /// </summary>
    public required string DatabaseName { get; set; }

    /// <summary>
    /// Default container name for this service
    /// Can be overridden per repository
    /// </summary>
    public required string ContainerName { get; set; }

    /// <summary>
    /// Application name for telemetry and diagnostics
    /// Defaults to "FlowForge"
    /// </summary>
    public string ApplicationName { get; set; } = "FlowForge";

    /// <summary>
    /// Maximum number of retry attempts for transient failures
    /// </summary>
    public int MaxRetryAttempts { get; set; } = 3;

    /// <summary>
    /// Maximum retry wait time in seconds
    /// </summary>
    public int MaxRetryWaitTimeInSeconds { get; set; } = 30;

    /// <summary>
    /// Whether to create database and container if they don't exist
    /// Should be false in production
    /// </summary>
    public bool AutoCreateDatabaseAndContainer { get; set; } = false;

    /// <summary>
    /// Throughput (Request Units per second) for auto-created containers
    /// </summary>
    public int? ThroughputRUs { get; set; } = 400;

    /// <summary>
    /// Whether to use Key based auth or EntraId auth.
    /// </summary>
    public bool IsAuthUsingRbac { get; set; } = true;
}