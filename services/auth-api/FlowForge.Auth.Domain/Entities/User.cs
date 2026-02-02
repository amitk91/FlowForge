using FlowForge.Auth.Domain.Enums;
using FlowForge.Shared.Domain.Entities;

namespace FlowForge.Auth.Domain.Entities;

/// <summary>
/// Represents a user in the FlowForge system
/// Stores in Cosmos DB with email as partition key for efficient lookups
/// </summary>
public class User : BaseEntity
{
    /// <summary>
    /// User's full name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// User's email address - must be unique
    /// Also used as partition key for optimal Cosmos DB performance
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User's role in the system (Admin, Manager, User)
    /// </summary>
    public UserRole Role { get; set; } = UserRole.User;

    /// <summary>
    /// Current status of the user account
    /// </summary>
    public UserStatus Status { get; set; } = UserStatus.Active;

    /// <summary>
    /// Timestamp of user's last successful login (UTC)
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// Azure AD / Entra ID object identifier
    /// Links this user to their identity provider account
    /// </summary>
    public string? EntraIdObjectId { get; set; }

    /// <summary>
    /// Partition key for Cosmos DB - uses email for optimal query performance
    /// Most queries will filter by email (login, profile lookup)
    /// </summary>
    public override string PartitionKey => Email.ToLowerInvariant();

    /// <summary>
    /// Constructor for creating a new user
    /// </summary>
    public User()
    {
    }

    /// <summary>
    /// Constructor with required properties
    /// </summary>
    public User(string name, string email, UserRole role = UserRole.User)
    {
        Name = name;
        Email = email.ToLowerInvariant(); // Always store emails in lowercase
        Role = role;
        Status = UserStatus.Active;
    }

    /// <summary>
    /// Activate the user account
    /// </summary>
    public void Activate()
    {
        Status = UserStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivate the user account
    /// </summary>
    public void Deactivate()
    {
        Status = UserStatus.Inactive;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Update the user's role
    /// </summary>
    public void UpdateRole(UserRole newRole)
    {
        Role = newRole;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Record a successful login
    /// </summary>
    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}