using FlowForge.Auth.Application.DTOs;

namespace FlowForge.Auth.Application.Interfaces;

/// <summary>
/// Service interface for user management operations
/// Defines business logic contracts for user-related features
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Create a new user in the system
    /// </summary>
    /// <param name="request">User creation request with name, email, and role</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created user information</returns>
    /// <exception cref="InvalidOperationException">Thrown when email already exists</exception>
    Task<UserResponse> CreateUserAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get user by ID
    /// </summary>
    Task<UserResponse?> GetUserByIdAsync(
        string userId,
        string email,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get user by email address
    /// </summary>
    Task<UserResponse?> GetUserByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all users with pagination
    /// </summary>
    Task<IEnumerable<UserResponse>> GetAllUsersAsync(
        CancellationToken cancellationToken = default);
}