using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Assignment1_Webforms.Models;
using Microsoft.Data.SqlClient;

namespace Assignment1_Webforms.DAL
{
    /// <summary>
    /// Data Access Layer using parameterized ADO.NET Stored Procedure calls.
    /// </summary>
    public class BankingDal
    {
        private readonly string _connectionString;

        public BankingDal()
            : this("VaultPulseConn")
        {
        }

        public BankingDal(string connectionStringName)
        {
            var settings = ConfigurationManager.ConnectionStrings[connectionStringName];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new InvalidOperationException(
                    string.Format("Connection string '{0}' was not found in Web.config.", connectionStringName));
            }

            _connectionString = settings.ConnectionString;
        }

        /// <summary>
        /// Looks up an active user by username for authentication.
        /// </summary>
        public UserAccount GetUserForLogin(string username, out string passwordHash)
        {
            passwordHash = null;

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("WebFormAssignment.usp_AuthenticateUser", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(CreateNVarCharParam("@Username", 50, username));

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    passwordHash = reader.GetString(reader.GetOrdinal("PasswordHash"));

                    int customerIdOrd = reader.GetOrdinal("CustomerId");
                    return new UserAccount
                    {
                        UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                        Username = reader.GetString(reader.GetOrdinal("Username")),
                        Role = reader.GetString(reader.GetOrdinal("Role")),
                        CustomerId = reader.IsDBNull(customerIdOrd) ? (int?)null : reader.GetInt32(customerIdOrd),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                    };
                }
            }
        }

        /// <summary>
        /// Creates a new user account with a pre-hashed password.
        /// </summary>
        public OperationResult CreateUser(string username, string passwordHash, string role, int? customerId)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("WebFormAssignment.usp_CreateUser", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username });
                cmd.Parameters.Add(new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 256) { Value = passwordHash });
                cmd.Parameters.Add(new SqlParameter("@Role", SqlDbType.VarChar, 20) { Value = role });
                cmd.Parameters.Add(new SqlParameter("@CustomerId", SqlDbType.Int)
                {
                    Value = customerId.HasValue ? (object)customerId.Value : DBNull.Value
                });

                SqlParameter statusCodeParam;
                SqlParameter statusMessageParam;
                AddStatusOutputParameters(cmd, out statusCodeParam, out statusMessageParam);

                conn.Open();
                cmd.ExecuteNonQuery();

                return ReadOperationResult(statusCodeParam, statusMessageParam);
            }
        }

        /// <summary>
        /// Retrieves accounts with customer info and remaining daily limits (optionally scoped by CustomerId).
        /// </summary>
        public List<AccountInfo> GetAccountsForTeller(int? customerId = null)
        {
            var accounts = new List<AccountInfo>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("WebFormAssignment.usp_GetAccountsForTeller", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@CustomerId", SqlDbType.Int)
                {
                    Value = customerId.HasValue ? (object)customerId.Value : DBNull.Value
                });

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        accounts.Add(new AccountInfo
                        {
                            AccountId = reader.GetInt32(reader.GetOrdinal("AccountId")),
                            AccountNumber = reader.GetString(reader.GetOrdinal("AccountNumber")),
                            CustomerName = reader.GetString(reader.GetOrdinal("FullName")),
                            AccountType = reader.GetString(reader.GetOrdinal("AccountType")),
                            Balance = reader.GetDecimal(reader.GetOrdinal("Balance")),
                            DailyWithdrawalLimit = reader.GetDecimal(reader.GetOrdinal("DailyWithdrawalLimit")),
                            AccountStatus = reader.GetString(reader.GetOrdinal("AccountStatus")),
                            RemainingDailyLimit = reader.GetDecimal(reader.GetOrdinal("RemainingDailyLimit")),
                            DisplayText = reader.GetString(reader.GetOrdinal("DisplayText"))
                        });
                    }
                }
            }

            return accounts;
        }

        /// <summary>
        /// Retrieves branch KPI metrics from WebFormAssignment.usp_GetBranchSummary.
        /// </summary>
        public BranchSummary GetBranchSummary(int? customerId = null)
        {
            var summary = new BranchSummary();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("WebFormAssignment.usp_GetBranchSummary", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@CustomerId", SqlDbType.Int)
                {
                    Value = customerId.HasValue ? (object)customerId.Value : DBNull.Value
                });

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        summary.TotalDeposits = reader.GetDecimal(reader.GetOrdinal("TotalDeposits"));
                        summary.TotalWithdrawals = reader.GetDecimal(reader.GetOrdinal("TotalWithdrawals"));
                        summary.FlaggedCount = reader.GetInt32(reader.GetOrdinal("FlaggedCount"));
                        summary.ActiveAccounts = reader.GetInt32(reader.GetOrdinal("ActiveAccounts"));
                    }
                }
            }

            return summary;
        }

        /// <summary>
        /// Retrieves filtered, sorted, and paginated ledger entries via SqlDataAdapter.
        /// </summary>
        public TransactionPagedResult GetTransactions(TransactionFilter filter)
        {
            var table = new DataTable();
            int totalRecords = 0;

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("WebFormAssignment.usp_GetTransactions", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(CreateVarCharParam("@AccountNumber", 20, filter.AccountNumber));
                cmd.Parameters.Add(CreateVarCharParam("@TxnType", 20, filter.TxnType));
                cmd.Parameters.Add(CreateVarCharParam("@ApprovalStatus", 20, filter.ApprovalStatus));

                cmd.Parameters.Add(new SqlParameter("@FromDate", SqlDbType.Date)
                {
                    Value = filter.FromDate.HasValue ? (object)filter.FromDate.Value.Date : DBNull.Value
                });

                cmd.Parameters.Add(new SqlParameter("@ToDate", SqlDbType.Date)
                {
                    Value = filter.ToDate.HasValue ? (object)filter.ToDate.Value.Date : DBNull.Value
                });

                cmd.Parameters.Add(CreateVarCharParam("@ReferenceNo", 30, filter.ReferenceNo));
                cmd.Parameters.Add(new SqlParameter("@CustomerId", SqlDbType.Int)
                {
                    Value = filter.CustomerId.HasValue ? (object)filter.CustomerId.Value : DBNull.Value
                });

                cmd.Parameters.Add(CreateVarCharParam("@SortExpression", 50, filter.SortExpression));
                cmd.Parameters.Add(CreateVarCharParam("@SortDirection", 4, filter.SortDirection));

                cmd.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = filter.PageIndex });
                cmd.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = filter.PageSize });

                var totalRecordsParam = new SqlParameter("@TotalRecords", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(totalRecordsParam);

                using (var adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }

                if (totalRecordsParam.Value != DBNull.Value && totalRecordsParam.Value != null)
                {
                    totalRecords = Convert.ToInt32(totalRecordsParam.Value);
                }
            }

            return new TransactionPagedResult
            {
                Transactions = table,
                TotalRecords = totalRecords
            };
        }

        /// <summary>
        /// Processes a Deposit, Withdrawal, or Intra-Bank Transfer inside SQL transaction boundaries.
        /// </summary>
        public OperationResult ProcessTransaction(
            int accountId,
            int? targetAccountId,
            string txnType,
            decimal amount,
            string remarks,
            string performedByRole)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("WebFormAssignment.usp_ProcessTransaction", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@AccountId", SqlDbType.Int) { Value = accountId });
                cmd.Parameters.Add(new SqlParameter("@TargetAccountId", SqlDbType.Int)
                {
                    Value = targetAccountId.HasValue ? (object)targetAccountId.Value : DBNull.Value
                });
                cmd.Parameters.Add(new SqlParameter("@TxnType", SqlDbType.VarChar, 20) { Value = txnType });

                var amountParam = new SqlParameter("@Amount", SqlDbType.Decimal)
                {
                    Precision = 18,
                    Scale = 2,
                    Value = amount
                };
                cmd.Parameters.Add(amountParam);

                cmd.Parameters.Add(CreateNVarCharParam("@Remarks", 250, remarks));
                cmd.Parameters.Add(CreateVarCharParam("@PerformedByRole", 20, performedByRole));

                SqlParameter statusCodeParam;
                SqlParameter statusMessageParam;
                AddStatusOutputParameters(cmd, out statusCodeParam, out statusMessageParam);

                conn.Open();
                cmd.ExecuteNonQuery();

                return ReadOperationResult(statusCodeParam, statusMessageParam);
            }
        }

        /// <summary>
        /// Updates approval status and remarks for supervisor inline GridView review.
        /// </summary>
        public OperationResult UpdateTransactionReview(
            int txnId,
            string newApprovalStatus,
            string remarks,
            string performedByRole)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("WebFormAssignment.usp_UpdateTransactionReview", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@TxnId", SqlDbType.Int) { Value = txnId });
                cmd.Parameters.Add(new SqlParameter("@NewApprovalStatus", SqlDbType.VarChar, 20) { Value = newApprovalStatus });
                cmd.Parameters.Add(CreateNVarCharParam("@Remarks", 250, remarks));
                cmd.Parameters.Add(CreateVarCharParam("@PerformedByRole", 20, performedByRole));

                SqlParameter statusCodeParam;
                SqlParameter statusMessageParam;
                AddStatusOutputParameters(cmd, out statusCodeParam, out statusMessageParam);

                conn.Open();
                cmd.ExecuteNonQuery();

                return ReadOperationResult(statusCodeParam, statusMessageParam);
            }
        }

        /// <summary>
        /// Voids an unposted/erroneous entry or returns an audit guard error for Posted entries.
        /// </summary>
        public OperationResult DeleteOrVoidTransaction(int txnId, string performedByRole)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("WebFormAssignment.usp_DeleteOrVoidTransaction", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@TxnId", SqlDbType.Int) { Value = txnId });
                cmd.Parameters.Add(CreateVarCharParam("@PerformedByRole", 20, performedByRole));

                SqlParameter statusCodeParam;
                SqlParameter statusMessageParam;
                AddStatusOutputParameters(cmd, out statusCodeParam, out statusMessageParam);

                conn.Open();
                cmd.ExecuteNonQuery();

                return ReadOperationResult(statusCodeParam, statusMessageParam);
            }
        }

        private static SqlParameter CreateVarCharParam(string name, int size, string value)
        {
            return new SqlParameter(name, SqlDbType.VarChar, size)
            {
                Value = string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim()
            };
        }

        private static SqlParameter CreateNVarCharParam(string name, int size, string value)
        {
            return new SqlParameter(name, SqlDbType.NVarChar, size)
            {
                Value = string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim()
            };
        }

        private static void AddStatusOutputParameters(
            SqlCommand cmd,
            out SqlParameter statusCodeParam,
            out SqlParameter statusMessageParam)
        {
            statusCodeParam = new SqlParameter("@StatusCode", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            statusMessageParam = new SqlParameter("@StatusMessage", SqlDbType.NVarChar, 250)
            {
                Direction = ParameterDirection.Output
            };

            cmd.Parameters.Add(statusCodeParam);
            cmd.Parameters.Add(statusMessageParam);
        }

        private static OperationResult ReadOperationResult(
            SqlParameter statusCodeParam,
            SqlParameter statusMessageParam)
        {
            int code = (statusCodeParam.Value != DBNull.Value && statusCodeParam.Value != null)
                ? Convert.ToInt32(statusCodeParam.Value)
                : -99;

            string message = (statusMessageParam.Value != DBNull.Value && statusMessageParam.Value != null)
                ? Convert.ToString(statusMessageParam.Value)
                : "No response message returned from database.";

            return new OperationResult
            {
                StatusCode = code,
                StatusMessage = message
            };
        }
    }
}
