using FlowForge.Shared.Domain.Entities;
using FlowForge.Shared.Domain.Interfaces;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Linq;
using System.Linq.Expressions;
using System.Net;

namespace FlowForge.Shared.Infrastructure.CosmosDb;

/// <summary>
/// Base repository implementation for Cosmos DB operations
/// Provides generic CRUD operations for all entities
/// </summary>
/// <typeparam name="T">Entity type inheriting from BaseEntity</typeparam>
public abstract class BaseCosmosRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly Container _container;
    protected readonly string _containerName;

    /// <summary>
    /// Constructor - derived classes provide the container
    /// </summary>
    protected BaseCosmosRepository(Container container, string containerName)
    {
        _container = container ?? throw new ArgumentNullException(nameof(container));
        _containerName = containerName;
    }

    /// <summary>
    /// Get entity by ID and partition key (most efficient Cosmos DB query)
    /// </summary>
    public virtual async Task<T?> GetByIdAsync(
        string id, 
        string partitionKey, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _container.ReadItemAsync<T>(
                id,
                new PartitionKey(partitionKey),
                cancellationToken: cancellationToken);

            return response.Resource.IsDeleted ? null : response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    /// <summary>
    /// Get all entities (use with caution - expensive!)
    /// </summary>
    public virtual async Task<IEnumerable<T>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var query = _container.GetItemLinqQueryable<T>()
            .Where(x => !x.IsDeleted)
            .ToFeedIterator();

        var results = new List<T>();
        while (query.HasMoreResults)
        {
            var response = await query.ReadNextAsync(cancellationToken);
            results.AddRange(response);
        }

        return results;
    }

    /// <summary>
    /// Find entities matching predicate
    /// </summary>
    public virtual async Task<IEnumerable<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        var query = _container.GetItemLinqQueryable<T>()
            .Where(x => !x.IsDeleted)
            .Where(predicate)
            .ToFeedIterator();

        var results = new List<T>();
        while (query.HasMoreResults)
        {
            var response = await query.ReadNextAsync(cancellationToken);
            results.AddRange(response);
        }

        return results;
    }

    /// <summary>
    /// Get paginated results with continuation token
    /// </summary>
    public virtual async Task<(IEnumerable<T> Items, string? ContinuationToken)> GetPagedAsync(
        int pageSize,
        string? continuationToken = null,
        CancellationToken cancellationToken = default)
    {
        var queryRequestOptions = new QueryRequestOptions
        {
            MaxItemCount = pageSize
        };

        var query = _container.GetItemQueryIterator<T>(
            requestOptions: queryRequestOptions,
            continuationToken: continuationToken);

        var response = await query.ReadNextAsync(cancellationToken);
        
        var items = response.Resource
            .Where(x => !x.IsDeleted)
            .ToList();

        return (items, response.ContinuationToken);
    }

    /// <summary>
    /// Add a new entity
    /// </summary>
    public virtual async Task<T> AddAsync(
        T entity,
        CancellationToken cancellationToken = default)
    {
        entity.CreatedAt = DateTime.UtcNow;
        
        var response = await _container.CreateItemAsync(
            entity,
            new PartitionKey(entity.PartitionKey),
            cancellationToken: cancellationToken);

        return response.Resource;
    }

    /// <summary>
    /// Update an existing entity
    /// </summary>
    public virtual async Task<T> UpdateAsync(
        T entity,
        CancellationToken cancellationToken = default)
    {
        entity.UpdatedAt = DateTime.UtcNow;

        var response = await _container.ReplaceItemAsync(
            entity,
            entity.Id,
            new PartitionKey(entity.PartitionKey),
            cancellationToken: cancellationToken);

        return response.Resource;
    }

    /// <summary>
    /// Hard delete - physically removes from database
    /// </summary>
    public virtual async Task DeleteAsync(
        string id,
        string partitionKey,
        CancellationToken cancellationToken = default)
    {
        await _container.DeleteItemAsync<T>(
            id,
            new PartitionKey(partitionKey),
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Soft delete - marks as deleted but keeps data
    /// </summary>
    public virtual async Task<T> SoftDeleteAsync(
        string id,
        string partitionKey,
        CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, partitionKey, cancellationToken);
        
        if (entity == null)
            throw new InvalidOperationException($"Entity with ID {id} not found");

        entity.IsDeleted = true;
        entity.DeletedAt = DateTime.UtcNow;

        return await UpdateAsync(entity, cancellationToken);
    }

    /// <summary>
    /// Check if entity exists
    /// </summary>
    public virtual async Task<bool> ExistsAsync(
        string id,
        string partitionKey,
        CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, partitionKey, cancellationToken);
        return entity != null;
    }

    /// <summary>
    /// Count entities matching predicate
    /// </summary>
    public virtual async Task<int> CountAsync(
        Expression<Func<T, bool>>? predicate = null,
        CancellationToken cancellationToken = default)
    {
        var query = _container.GetItemLinqQueryable<T>()
            .Where(x => !x.IsDeleted);

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        return await query.CountAsync(cancellationToken);
    }
}