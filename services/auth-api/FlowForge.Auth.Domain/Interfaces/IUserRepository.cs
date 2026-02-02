using FlowForge.Auth.Domain.Entities;
using FlowForge.Auth.Domain.Enums;
using FlowForge.Shared.Domain.Interfaces;

namespace FlowForge.Auth.Domain.Interfaces;

/// <summary>
/// Repository interface for User entity with domain-specific operations
/// Extends generic repository with user-specific queries
/// </summary>
public interface IUserRepository : IRepository<User>
{
    /// <summary>
    /// Get user by email (primary lookup pattern for login)
    /// Optimized for Cosmos DB - email is the partition key
    /// </summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get user by Entra ID object identifier
    /// Used after authentication to find the linked user
    /// </summary>
    Task<User?> GetByEntraIdAsync(string entraIdObjectId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if email already exists (for registration validation)
    /// </summary>
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all users with a specific role
    /// </summary>
    Task<IEnumerable<User>> GetUsersByRoleAsync(UserRole role, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all active users (excludes inactive and soft-deleted)
    /// </summary>
    Task<IEnumerable<User>> GetActiveUsersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Search users by name or email (partial match)
    /// Used for admin user management screens
    /// </summary>
    Task<IEnumerable<User>> SearchUsersAsync(
        string searchTerm,
        int maxResults = 50,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get users paginated with filters
    /// </summary>
    Task<(IEnumerable<User> Users, string? ContinuationToken)> GetUsersPagedAsync(
        int pageSize = 20,
        UserStatus? status = null,
        UserRole? role = null,
        string? continuationToken = null,
        CancellationToken cancellationToken = default);
}