using LendingSystem.Models;

namespace LendingSystem.Security
{
    public static class UserSession
    {
        public static User CurrentUser { get; private set; }

        public static bool IsActiveAdmin =>
            CurrentUser?.IsActive == true && CurrentUser.Role == "Admin";

        public static bool CanProcessTransactions =>
            CurrentUser?.IsActive == true && CurrentUser.UserId > 0 &&
            (CurrentUser.Role == "Admin" || CurrentUser.Role == "Cashier/Teller");

        internal static User RequireTransactionUser()
        {
            if (!CanProcessTransactions)
                throw new System.UnauthorizedAccessException(
                    "Only an active Admin or Cashier/Teller can process payments or disburse loans.");

            return CurrentUser;
        }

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
