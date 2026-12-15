using System;

namespace Assignment1_Webforms.Models
{
    /// <summary>
    /// Represents an authenticated application user and their RBAC role.
    /// </summary>
    [Serializable]
    public class UserAccount
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public int? CustomerId { get; set; }
        public bool IsActive { get; set; }

        public bool IsBankEmployee
        {
            get { return string.Equals(Role, AppRoles.BankEmployee, StringComparison.Ordinal); }
        }
    }
}
