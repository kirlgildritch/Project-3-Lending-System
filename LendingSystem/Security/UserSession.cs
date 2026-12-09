using LendingSystem.Models;

namespace LendingSystem.Security
{
    public static class UserSession
    {
        public static User CurrentUser { get; private set; }

        public static bool IsAuthenticated
        {
            get { return CurrentUser != null; }
        }

        public static void StartSession(User user)
        {
            if (user == null)
                throw new System.ArgumentNullException(nameof(user));

            CurrentUser = user;
        }

        public static void EndSession()
        {
            CurrentUser = null;
        }
    }
}