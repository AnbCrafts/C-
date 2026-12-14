using System.Data;

namespace Assignment1_Webforms.Models
{
    /// <summary>
    /// Represents a paginated ledger query result for GridView binding.
    /// </summary>
    public class TransactionPagedResult
    {
        public DataTable Transactions { get; set; }
        public int TotalRecords { get; set; }
    }
}
