using System;

namespace Assignment1_Webforms.Models
{
    /// <summary>
    /// Represents a customer bank account summary for teller dropdowns and the account info banner.
    /// </summary>
    [Serializable]
    public class AccountInfo
    {
        public int AccountId { get; set; }
        public string AccountNumber { get; set; }
        public string CustomerName { get; set; }
        public string AccountType { get; set; }
        public decimal Balance { get; set; }
        public decimal DailyWithdrawalLimit { get; set; }
        public string AccountStatus { get; set; }
        public decimal RemainingDailyLimit { get; set; }
        public string DisplayText { get; set; }
    }
}
