namespace Assignment1_Webforms.Models
{
    /// <summary>
    /// Supported RBAC roles in VaultPulse WebForms.
    /// </summary>
    public static class AppRoles
    {
        /// <summary>
        /// End user: read-only access to accounts and transaction ledger.
        /// </summary>
        public const string User = "User";

        /// <summary>
        /// Bank employee: full read and write access (transactions, reviews, voiding).
        /// </summary>
        public const string BankEmployee = "BankEmployee";
    }
}
