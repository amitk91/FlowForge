using FlowForge.Shared.Domain.Entities;
using System.Linq.Expressions;

namespace FlowForge.Shared.Domain.Interfaces;

/// <summary>
/// Generic repository interface for common CRUD operations
/// All entity-specific repositories inherit from this
/// </summary>
/// <typeparam name="T">Entity type that inherits from BaseEntity</typeparam>
public interface IRepository<T> where T : BaseEntity
{
    /// <summary>
    /// Get entity by ID and partition key (most efficient Cosmos DB query)
    /// </summary>
    Task<T?> GetByIdAsync(string id, string partitionKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all entities (use with caution - can be expensive in Cosmos DB)
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Find entities matching a predicate
    /// </summary>
    Task<IEnumerable<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get paginated results
    /// </summary>
    Task<(IEnumerable<T> Items, string? ContinuationToken)> GetPagedAsync(
        int pageSize,
        string? continuationToken = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Add a new entity
    /// </summary>
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update an existing entity
    /// </summary>
    Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete an entity (hard delete - physical removal)
    /// </summary>
    Task DeleteAsync(string id, string partitionKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft delete an entity (marks as deleted but doesn't remove)
    /// </summary>
    Task<T> SoftDeleteAsync(string id, string partitionKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if entity exists
    /// </summary>
    Task<bool> ExistsAsync(string id, string partitionKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Count entities matching predicate
    /// </summary>
    Task<int> CountAsync(
        Expression<Func<T, bool>>? predicate = null,
        CancellationToken cancellationToken = default);
}