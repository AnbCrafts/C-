namespace Assignment1_Webforms.Models
{
    /// <summary>
    /// Represents the status code and message returned by transactional stored procedures.
    /// StatusCode: 0 = Posted/Success, 1 = Flagged for review, negative = Validation or SQL error.
    /// </summary>
    public class OperationResult
    {
        public int StatusCode { get; set; }
        public string StatusMessage { get; set; }

        public bool IsSuccess
        {
            get { return StatusCode >= 0; }
        }

        public bool IsFlagged
        {
            get { return StatusCode == 1; }
        }
    }
}
