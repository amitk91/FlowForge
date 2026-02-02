namespace FlowForge.Auth.Domain.Enums;

/// <summary>
/// Represents the role of a user in the system
/// Roles determine permissions and access levels
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Regular user - basic permissions for task management
    /// </summary>
    User = 1,

    /// <summary>
    /// Manager - can manage team members, view reports, reassign tasks
    /// </summary>
    Manager = 2,

    /// <summary>
    /// Administrator - full system access including user/workflow management
    /// </summary>
    Admin = 3
}