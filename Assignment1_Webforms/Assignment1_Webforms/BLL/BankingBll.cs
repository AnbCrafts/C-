using System;
using System.Collections.Generic;
using Assignment1_Webforms.DAL;
using Assignment1_Webforms.Models;

namespace Assignment1_Webforms.BLL
{
    /// <summary>
    /// Business Logic Layer coordinating authentication, RBAC enforcement, validation, and banking operations.
    /// </summary>
    public class BankingBll
    {
        private static readonly HashSet<string> AllowedTxnTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Deposit", "Withdrawal", "Transfer"
        };

        private static readonly HashSet<string> AllowedStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Posted", "Flagged", "Reversed"
        };

        private static readonly HashSet<string> AllowedSortColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "TxnDate", "ReferenceNo", "SourceAccountNumber", "AccountNumber",
            "TxnType", "Amount", "ClosingBalance", "ApprovalStatus"
        };

        private readonly BankingDal _dal;

        public BankingBll()
            : this(new BankingDal())
        {
        }

        public BankingBll(BankingDal dal)
        {
            if (dal == null)
            {
                throw new ArgumentNullException("dal");
            }

            _dal = dal;
        }

        /// <summary>
        /// Verifies username and password against stored PBKDF2 hash. Returns null if invalid.
        /// </summary>
        public UserAccount AuthenticateUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            string storedHash;
            UserAccount user = _dal.GetUserForLogin(username.Trim(), out storedHash);
            if (user == null || !user.IsActive)
            {
                return null;
            }

            return PasswordHasher.VerifyPassword(password, storedHash) ? user : null;
        }

        /// <summary>
        /// Creates a new User or BankEmployee account with a salted PBKDF2 hash.
        /// </summary>
        public OperationResult CreateUser(string username, string plainPassword, string role, int? customerId)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return Error("Username is required.");
            }

            if (string.IsNullOrWhiteSpace(plainPassword) || plainPassword.Length < 6)
            {
                return Error("Password must be at least 6 characters long.");
            }

            if (!string.Equals(role, AppRoles.User, StringComparison.Ordinal) &&
                !string.Equals(role, AppRoles.BankEmployee, StringComparison.Ordinal))
            {
                return Error("Invalid role. Allowed roles: User, BankEmployee.");
            }

            string hash = PasswordHasher.HashPassword(plainPassword);
            return _dal.CreateUser(username.Trim(), hash, role, customerId);
        }

        public List<AccountInfo> GetAccountsForTeller()
        {
            return _dal.GetAccountsForTeller(GetScopedCustomerId());
        }

        public List<AccountInfo> GetAccountsForTeller(int? customerId)
        {
            return _dal.GetAccountsForTeller(customerId);
        }

        public AccountInfo GetAccountById(int accountId)
        {
            if (accountId <= 0)
            {
                return null;
            }

            var accounts = GetAccountsForTeller();
            return accounts.Find(a => a.AccountId == accountId);
        }

        public BranchSummary GetBranchSummary()
        {
            return _dal.GetBranchSummary(GetScopedCustomerId());
        }

        public BranchSummary GetBranchSummary(int? customerId)
        {
            return _dal.GetBranchSummary(customerId);
        }

        public TransactionPagedResult GetTransactions(TransactionFilter filter)
        {
            var safeFilter = filter ?? new TransactionFilter();

            if (!safeFilter.CustomerId.HasValue)
            {
                safeFilter.CustomerId = GetScopedCustomerId();
            }

            if (safeFilter.FromDate.HasValue && safeFilter.ToDate.HasValue &&
                safeFilter.FromDate.Value.Date > safeFilter.ToDate.Value.Date)
            {
                throw new ArgumentException("From Date cannot be later than To Date.");
            }

            if (string.IsNullOrWhiteSpace(safeFilter.SortExpression) ||
                !AllowedSortColumns.Contains(safeFilter.SortExpression))
            {
                safeFilter.SortExpression = "TxnDate";
            }

            safeFilter.SortDirection = string.Equals(safeFilter.SortDirection, "ASC", StringComparison.OrdinalIgnoreCase)
                ? "ASC"
                : "DESC";

            if (safeFilter.PageIndex < 0)
            {
                safeFilter.PageIndex = 0;
            }

            if (safeFilter.PageSize <= 0)
            {
                safeFilter.PageSize = 10;
            }

            return _dal.GetTransactions(safeFilter);
        }

        /// <summary>
        /// Processes a transaction using the currently authenticated user's role from HttpContext.
        /// </summary>
        public OperationResult ProcessTransaction(
            int accountId,
            int? targetAccountId,
            string txnType,
            decimal amount,
            string remarks)
        {
            return ProcessTransaction(accountId, targetAccountId, txnType, amount, remarks, AuthHelper.GetCurrentRole());
        }

        public OperationResult ProcessTransaction(
            int accountId,
            int? targetAccountId,
            string txnType,
            decimal amount,
            string remarks,
            string performedByRole)
        {
            if (!IsWriteAuthorized(performedByRole))
            {
                return Unauthorized("Only BankEmployee accounts are allowed to process transactions.");
            }

            if (accountId <= 0)
            {
                return Error("Please select a valid source account.");
            }

            if (string.IsNullOrWhiteSpace(txnType) || !AllowedTxnTypes.Contains(txnType.Trim()))
            {
                return Error("Invalid transaction type. Choose Deposit, Withdrawal, or Transfer.");
            }

            string normalizedType = NormalizeTxnType(txnType.Trim());

            if (amount <= 0m)
            {
                return Error("Transaction amount must be greater than zero.");
            }

            if (normalizedType == "Transfer")
            {
                if (!targetAccountId.HasValue || targetAccountId.Value <= 0)
                {
                    return Error("Please select a valid target account for the transfer.");
                }

                if (targetAccountId.Value == accountId)
                {
                    return Error("Self-transfer is not permitted. Source and target accounts must be different.");
                }
            }
            else
            {
                targetAccountId = null;
            }

            return _dal.ProcessTransaction(accountId, targetAccountId, normalizedType, amount, remarks, performedByRole);
        }

        /// <summary>
        /// Updates transaction review status/remarks using the currently authenticated user's role.
        /// </summary>
        public OperationResult UpdateTransactionReview(int txnId, string newApprovalStatus, string remarks)
        {
            return UpdateTransactionReview(txnId, newApprovalStatus, remarks, AuthHelper.GetCurrentRole());
        }

        public OperationResult UpdateTransactionReview(
            int txnId,
            string newApprovalStatus,
            string remarks,
            string performedByRole)
        {
            if (!IsWriteAuthorized(performedByRole))
            {
                return Unauthorized("Only BankEmployee accounts are allowed to review or modify transactions.");
            }

            if (txnId <= 0)
            {
                return Error("Invalid transaction identifier.");
            }

            if (string.IsNullOrWhiteSpace(newApprovalStatus) || !AllowedStatuses.Contains(newApprovalStatus.Trim()))
            {
                return Error("Invalid approval status. Allowed values: Posted, Flagged, Reversed.");
            }

            string normalizedStatus = NormalizeStatus(newApprovalStatus.Trim());
            return _dal.UpdateTransactionReview(txnId, normalizedStatus, remarks, performedByRole);
        }

        /// <summary>
        /// Voids/deletes an unposted transaction using the currently authenticated user's role.
        /// </summary>
        public OperationResult DeleteOrVoidTransaction(int txnId)
        {
            return DeleteOrVoidTransaction(txnId, AuthHelper.GetCurrentRole());
        }

        public OperationResult DeleteOrVoidTransaction(int txnId, string performedByRole)
        {
            if (!IsWriteAuthorized(performedByRole))
            {
                return Unauthorized("Only BankEmployee accounts are allowed to void or delete transactions.");
            }

            if (txnId <= 0)
            {
                return Error("Invalid transaction identifier.");
            }

            return _dal.DeleteOrVoidTransaction(txnId, performedByRole);
        }

        private static bool IsWriteAuthorized(string role)
        {
            return string.Equals(role, AppRoles.BankEmployee, StringComparison.Ordinal);
        }

        private static int? GetScopedCustomerId()
        {
            return AuthHelper.IsBankEmployee() ? (int?)null : AuthHelper.GetCurrentCustomerId();
        }

        private static string NormalizeTxnType(string value)
        {
            if (string.Equals(value, "Deposit", StringComparison.OrdinalIgnoreCase)) return "Deposit";
            if (string.Equals(value, "Withdrawal", StringComparison.OrdinalIgnoreCase)) return "Withdrawal";
            return "Transfer";
        }

        private static string NormalizeStatus(string value)
        {
            if (string.Equals(value, "Posted", StringComparison.OrdinalIgnoreCase)) return "Posted";
            if (string.Equals(value, "Flagged", StringComparison.OrdinalIgnoreCase)) return "Flagged";
            return "Reversed";
        }

        private static OperationResult Error(string message)
        {
            return new OperationResult
            {
                StatusCode = -1,
                StatusMessage = message
            };
        }

        private static OperationResult Unauthorized(string message)
        {
            return new OperationResult
            {
                StatusCode = -403,
                StatusMessage = "Access denied: " + message
            };
        }
    }
}
