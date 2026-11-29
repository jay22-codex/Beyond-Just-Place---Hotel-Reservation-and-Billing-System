using BusinessLogic;
namespace UI
{
    internal static class GuestCustomerSession
    {
        internal static CustomerAccountProfile Current { get; private set; }
        internal static bool IsSignedIn { get { return Current != null && Current.CustomerAccountId > 0; } }
        internal static void SignIn(CustomerAccountProfile profile) { Current = profile; }
        internal static void SignOut() { Current = null; }
    }
}
