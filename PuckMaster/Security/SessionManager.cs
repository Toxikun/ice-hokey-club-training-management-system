using System;

namespace PuckMaster.Security
{
    /// <summary>
    /// Stores the authenticated user's session details for role-based navigation and account management.
    /// </summary>
    public static class SessionManager
    {
        public static int CurrentUserId { get; private set; }
        public static string CurrentUsername { get; private set; }
        public static string CurrentRole { get; private set; }
        public static int? CurrentPersonId { get; private set; }
        public static string CurrentFullName { get; private set; }

        public static bool IsLoggedIn => CurrentUserId > 0;
        public static bool IsAdmin => string.Equals(CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);

        public static void Login(App_User user, string fullName)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));

            CurrentUserId = user.User_ID;
            CurrentUsername = user.Username;
            CurrentRole = user.Role;
            CurrentPersonId = user.Person_ID;
            CurrentFullName = string.IsNullOrWhiteSpace(fullName) ? user.Username : fullName;
        }

        public static void Logout()
        {
            CurrentUserId = 0;
            CurrentUsername = null;
            CurrentRole = null;
            CurrentPersonId = null;
            CurrentFullName = null;
        }
    }
}
