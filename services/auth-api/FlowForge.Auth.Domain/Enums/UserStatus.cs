namespace FlowForge.Auth.Domain.Enums;

/// <summary>
/// Represents the status of a user account
/// </summary>
public enum UserStatus
{
    /// <summary>
    /// User account is active and can authenticate
    /// </summary>
    Active = 1,

    /// <summary>
    /// User account is temporarily inactive (suspended, disabled by admin)
    /// </summary>
    Inactive = 2
}