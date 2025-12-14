using System;

namespace AWE.StaffDesktop
{
    /// <summary>
    /// Manages the current user session for the desktop application.
    /// Stores user information after successful authentication.
    /// </summary>
    public static class UserSession
    {
        /// <summary>
        /// Gets or sets the username of the currently logged-in user.
        /// </summary>
        public static string Username { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the display name of the currently logged-in user.
        /// </summary>
        public static string DisplayName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user ID of the currently logged-in user.
        /// </summary>
        public static int UserId { get; set; }

        /// <summary>
        /// Gets or sets the role of the currently logged-in user.
        /// </summary>
        public static string Role { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the login timestamp.
        /// </summary>
        public static DateTime LoginTime { get; set; }

        /// <summary>
        /// Gets a value indicating whether a user is currently logged in.
        /// </summary>
        public static bool IsLoggedIn { get; set; }

        /// <summary>
        /// Initializes a new user session after successful login.
        /// </summary>
        /// <param name="username">The username</param>
        /// <param name="displayName">The display name</param>
        /// <param name="userId">The user ID</param>
        /// <param name="role">The user role</param>
        public static void StartSession(string username, string displayName = null, int userId = 0, string role = "Staff")
        {
            Username = username;
            DisplayName = displayName ?? username;
            UserId = userId;
            Role = role;
            LoginTime = DateTime.Now;
            IsLoggedIn = true;
        }

        /// <summary>
        /// Clears the current user session (logout).
        /// </summary>
        public static void EndSession()
        {
            UserId = 0;
            Username = string.Empty;
            DisplayName = string.Empty;
            Role = string.Empty;
            IsLoggedIn = false;
            LoginTime = DateTime.MinValue;
        }
    }
}
