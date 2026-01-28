using SQLite;

namespace JournalApp.Models
{
    /// <summary>
    /// User model for authentication and app settings
    /// </summary>
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>
        /// Username (default: "user")
        /// </summary>
        public string Username { get; set; } = "user";

        /// <summary>
        /// Email address for authentication
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Phone number for authentication
        /// </summary>
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Hashed password for security
        /// </summary>
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// Whether password protection is enabled
        /// </summary>
        public bool IsPasswordEnabled { get; set; }

        /// <summary>
        /// Authentication method (Password, Google, Apple, Microsoft)
        /// </summary>
        public string AuthMethod { get; set; } = "Password";

        /// <summary>
        /// External authentication ID (for OAuth)
        /// </summary>
        public string? ExternalAuthId { get; set; }

        /// <summary>
        /// Profile picture URL
        /// </summary>
        public string? ProfilePictureUrl { get; set; }

        /// <summary>
        /// Theme preference (Light, Dark, System)
        /// </summary>
        public string Theme { get; set; } = "Light";

        /// <summary>
        /// When user account was created
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Last login timestamp
        /// </summary>
        public DateTime? LastLogin { get; set; }
    }
}
