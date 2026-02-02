using FlowForge.Auth.Domain.Enums;

namespace FlowForge.Auth.Application.DTOs
{
    /// <summary>
    /// Represents a user and related account information returned from a user management operation.
    /// </summary>
    /// <remarks>This class is typically used to transfer user data between application layers or as a
    /// response from user-related API endpoints. All properties are immutable and set during object
    /// initialization.</remarks>
    public class UserResponse
    {
        /// <summary>
        /// Gets the name of the user.
        /// </summary>
        public required string Name { get; init; }

        /// <summary>
        /// Gets the email address associated with the user.
        /// </summary>
        public required string Email { get; init; }

        /// <summary>
        /// Gets the role assigned to the user.
        /// </summary>
        public required UserRole Role { get; init; }

        /// <summary>
        /// Gets the current status of the user.
        /// </summary>
        public required UserStatus Status { get; init; }

        /// <summary>
        /// Gets the unique identifier for this instance.
        /// </summary>
        public required string Id { get; init; }

        /// <summary>
        /// Gets the date and time when the object was created.
        /// </summary>
        public required DateTime CreatedAt { get; init; }

        /// <summary>
        /// Gets the date and time when the user last logged in, or null if the user has never logged in.
        /// </summary>
        public DateTime? LastLoginAt { get; init; }
    }
}
