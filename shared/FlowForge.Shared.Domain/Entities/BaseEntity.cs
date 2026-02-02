namespace FlowForge.Shared.Domain.Entities;

/// <summary>
/// Base entity for all domain entities in FlowForge.
/// Provides common properties for identification, auditing, and Cosmos DB partitioning.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Unique identifier for the entity (Cosmos DB document id)
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Partition key for Cosmos DB - critical for performance and scalability
    /// Must be defined in derived classes based on access patterns
    /// </summary>
    public abstract string PartitionKey { get; }

    /// <summary>
    /// Timestamp when the entity was created (UTC)
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// User ID who created the entity
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// Timestamp when the entity was last modified (UTC)
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// User ID who last modified the entity
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// Soft delete flag - entity is marked as deleted but not physically removed
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// Timestamp when the entity was soft deleted (UTC)
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Type discriminator for Cosmos DB - allows storing different entity types in same container
    /// Default implementation uses class name
    /// </summary>
    public string EntityType => GetType().Name;
}