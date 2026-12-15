using System;

namespace Assignment1_Webforms.Models
{
    /// <summary>
    /// Represents branch-wide KPI metrics displayed in the summary UpdatePanel.
    /// </summary>
    [Serializable]
    public class BranchSummary
    {
        public decimal TotalDeposits { get; set; }
        public decimal TotalWithdrawals { get; set; }
        public int FlaggedCount { get; set; }
        public int ActiveAccounts { get; set; }
    }
}
