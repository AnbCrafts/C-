using System;

namespace Assignment1_Webforms.Models
{
    /// <summary>
    /// Encapsulates filter, sort, and pagination parameters for querying the transaction ledger.
    /// </summary>
    [Serializable]
    public class TransactionFilter
    {
        public string AccountNumber { get; set; }
        public string TxnType { get; set; }
        public string ApprovalStatus { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string ReferenceNo { get; set; }
        public int? CustomerId { get; set; }

        public string SortExpression { get; set; } = "TxnDate";
        public string SortDirection { get; set; } = "DESC";
        public int PageIndex { get; set; } = 0;
        public int PageSize { get; set; } = 10;
    }
}
