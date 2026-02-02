using FlowForge.Auth.Domain.Enums;

namespace FlowForge.Auth.Application.DTOs
{
    /// <summary>
    /// This class represents DTO for the User creation
    /// </summary>
    public class CreateUserRequest
    {
        /// <summary>
        /// User's full name
        /// </summary>        
        public required string Name { get; set; }

        /// <summary>
        /// User's email address - must be unique
        /// </summary>        
        public required string Email { get; set; }

        /// <summary>
        /// User's role in the system (Admin, Manager, User)
        /// </summary>
        public UserRole Role { get; init; } = UserRole.User;
    }
}
