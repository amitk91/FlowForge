using FlowForge.Auth.Application.DTOs;
using FlowForge.Auth.Application.Interfaces;
using FlowForge.Auth.Domain.Entities;
using FlowForge.Auth.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace FlowForge.Auth.Application.Services;

/// <summary>
/// Service implementation for user management operations
/// Contains business logic for user-related features
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IUserRepository userRepository,
        ILogger<UserService> logger)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Create a new user in the system
    /// Business logic:
    /// 1. Check if email already exists
    /// 2. Create User entity
    /// 3. Save to repository
    /// 4. Map to response DTO
    /// </summary>
    public async Task<UserResponse> CreateUserAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating user with email: {Email}", request.Email);

        // Business Rule: Email must be unique
        var emailExists = await _userRepository.EmailExistsAsync(
            request.Email,
            cancellationToken);

        if (emailExists)
        {
            _logger.LogWarning("User creation failed - email already exists: {Email}", request.Email);
            throw new InvalidOperationException($"User with email '{request.Email}' already exists");
        }

        // Create domain entity
        var user = new User(
            name: request.Name,
            email: request.Email,
            role: request.Role);

        // Save to database
        var createdUser = await _userRepository.AddAsync(user, cancellationToken);

        _logger.LogInformation(
            "User created successfully - ID: {UserId}, Email: {Email}",
            createdUser.Id,
            createdUser.Email);

        // Map to response DTO
        return MapToResponse(createdUser);
    }

    /// <summary>
    /// Get user by ID and partition key (email)
    /// </summary>
    public async Task<UserResponse?> GetUserByIdAsync(
        string userId,
        string email,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting user by ID: {UserId}", userId);

        var user = await _userRepository.GetByIdAsync(
            userId,
            email.ToLowerInvariant(),
            cancellationToken);

        return user != null ? MapToResponse(user) : null;
    }

    /// <summary>
    /// Get user by email address
    /// </summary>
    public async Task<UserResponse?> GetUserByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting user by email: {Email}", email);

        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);

        return user != null ? MapToResponse(user) : null;
    }

    /// <summary>
    /// Get all users
    /// </summary>
    public async Task<IEnumerable<UserResponse>> GetAllUsersAsync(
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting all users");

        var users = await _userRepository.GetAllAsync(cancellationToken);

        return users.Select(MapToResponse);
    }

    /// <summary>
    /// Map User entity to UserResponse DTO
    /// Separates domain model from API contract
    /// </summary>
    private static UserResponse MapToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            Status = user.Status,
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt
        };
    }
}