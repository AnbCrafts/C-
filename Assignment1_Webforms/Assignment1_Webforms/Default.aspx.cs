using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Assignment1_Webforms.BLL;
using Assignment1_Webforms.Models;

namespace Assignment1_Webforms
{
    public partial class _Default : Page
    {
        private const string ViewStateSortExpression = "LedgerSortExpression";
        private const string ViewStateSortDirection = "LedgerSortDirection";
        private const int ActionsColumnIndex = 9;

        private readonly BankingBll _bll = new BankingBll();

        private string SortExpression
        {
            get { return ViewState[ViewStateSortExpression] as string ?? "TxnDate"; }
            set { ViewState[ViewStateSortExpression] = value; }
        }

        private string SortDirection
        {
            get { return ViewState[ViewStateSortDirection] as string ?? "DESC"; }
            set { ViewState[ViewStateSortDirection] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ApplyRolePermissions();
                BindSummary();

                if (AuthHelper.IsBankEmployee())
                {
                    BindAccountDropdowns();
                    UpdateTransferFieldVisibility();
                }

                BindGrid();
            }
        }

        private void ApplyRolePermissions()
        {
            bool isEmployee = AuthHelper.IsBankEmployee();

            pnlEntryContainer.Visible = isEmployee;
            pnlReadOnlyNotice.Visible = !isEmployee;
            gvTransactions.Columns[ActionsColumnIndex].Visible = isEmployee;

            lblSummaryScope.Text = isEmployee
                ? "Branch-Wide Live KPIs (BankEmployee · Read & Write)"
                : "My Account KPIs (User · Read-Only)";
        }

        private void BindSummary()
        {
            try
            {
                BranchSummary summary = _bll.GetBranchSummary();
                lblTotalDeposits.Text = summary.TotalDeposits.ToString("N2");
                lblTotalWithdrawals.Text = summary.TotalWithdrawals.ToString("N2");
                lblFlaggedCount.Text = summary.FlaggedCount.ToString();
                lblActiveAccounts.Text = summary.ActiveAccounts.ToString();
            }
            catch (Exception ex)
            {
                ShowGridAlert("Unable to load branch summary: " + ex.Message, isSuccess: false, isWarning: false);
            }
        }

        private void BindAccountDropdowns()
        {
            string prevSource = ddlSourceAccount.SelectedValue;
            string prevTarget = ddlTargetAccount.SelectedValue;

            List<AccountInfo> accounts = _bll.GetAccountsForTeller();

            ddlSourceAccount.DataSource = accounts;
            ddlSourceAccount.DataTextField = "DisplayText";
            ddlSourceAccount.DataValueField = "AccountId";
            ddlSourceAccount.DataBind();
            ddlSourceAccount.Items.Insert(0, new ListItem("-- Select Source Account --", string.Empty));

            ddlTargetAccount.DataSource = accounts;
            ddlTargetAccount.DataTextField = "DisplayText";
            ddlTargetAccount.DataValueField = "AccountId";
            ddlTargetAccount.DataBind();
            ddlTargetAccount.Items.Insert(0, new ListItem("-- Select Target Account --", string.Empty));

            if (!string.IsNullOrEmpty(prevSource) && ddlSourceAccount.Items.FindByValue(prevSource) != null)
            {
                ddlSourceAccount.SelectedValue = prevSource;
            }

            if (!string.IsNullOrEmpty(prevTarget) && ddlTargetAccount.Items.FindByValue(prevTarget) != null)
            {
                ddlTargetAccount.SelectedValue = prevTarget;
            }

            UpdateAccountInfoBanner();
        }

        private void UpdateAccountInfoBanner()
        {
            int accountId;
            if (!int.TryParse(ddlSourceAccount.SelectedValue, out accountId) || accountId <= 0)
            {
                pnlAccountBanner.Visible = false;
                return;
            }

            AccountInfo info = _bll.GetAccountById(accountId);
            if (info == null)
            {
                pnlAccountBanner.Visible = false;
                return;
            }

            lblBannerAccountType.Text = Server.HtmlEncode(info.AccountType);
            lblBannerStatus.Text = Server.HtmlEncode(info.AccountStatus);
            lblBannerStatus.CssClass = string.Equals(info.AccountStatus, "Active", StringComparison.OrdinalIgnoreCase)
                ? "text-success"
                : "text-danger";
            lblBannerBalance.Text = info.Balance.ToString("N2");
            lblBannerDailyLimit.Text = (info.RemainingDailyLimit < 0m ? 0m : info.RemainingDailyLimit).ToString("N2");
            pnlAccountBanner.Visible = true;
        }

        private void UpdateTransferFieldVisibility()
        {
            bool isTransfer = string.Equals(rblTxnType.SelectedValue, "Transfer", StringComparison.OrdinalIgnoreCase);

            pnlTargetAccount.Visible = isTransfer;
            ddlTargetAccount.Enabled = isTransfer;
            rfvTargetAccount.Enabled = isTransfer;
            cvDifferentAccounts.Enabled = isTransfer;

            if (!isTransfer)
            {
                ddlTargetAccount.SelectedIndex = 0;
            }
        }

        private void BindGrid()
        {
            try
            {
                DateTime? fromDate = ParseDate(txtFromDate.Text);
                DateTime? toDate = ParseDate(txtToDate.Text);

                var filter = new TransactionFilter
                {
                    AccountNumber = txtFilterAccount.Text,
                    ReferenceNo = txtFilterRef.Text,
                    TxnType = ddlFilterTxnType.SelectedValue,
                    ApprovalStatus = ddlFilterStatus.SelectedValue,
                    FromDate = fromDate,
                    ToDate = toDate,
                    SortExpression = SortExpression,
                    SortDirection = SortDirection,
                    PageIndex = gvTransactions.PageIndex,
                    PageSize = gvTransactions.PageSize
                };

                TransactionPagedResult result = _bll.GetTransactions(filter);

                gvTransactions.VirtualItemCount = result.TotalRecords;
                gvTransactions.DataSource = result.Transactions;
                gvTransactions.DataBind();

                int totalPages = (int)Math.Ceiling((double)result.TotalRecords / gvTransactions.PageSize);
                int currentPage = totalPages == 0 ? 0 : gvTransactions.PageIndex + 1;
                lblTotalRecords.Text = string.Format(
                    "Showing page {0} of {1} ({2} total records)",
                    currentPage,
                    totalPages,
                    result.TotalRecords);
            }
            catch (Exception ex)
            {
                ShowGridAlert("Error loading ledger: " + ex.Message, isSuccess: false, isWarning: false);
            }
        }

        protected void btnRefreshSummary_Click(object sender, EventArgs e)
        {
            BindSummary();
        }

        protected void ddlSourceAccount_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateAccountInfoBanner();
        }

        protected void rblTxnType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTransferFieldVisibility();
        }

        protected void btnProcessTxn_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsBankEmployee())
            {
                ShowEntryAlert("Access denied: Only BankEmployee accounts can post transactions.", isSuccess: false, isWarning: false);
                return;
            }

            if (!Page.IsValid)
            {
                return;
            }

            int accountId;
            if (!int.TryParse(ddlSourceAccount.SelectedValue, out accountId) || accountId <= 0)
            {
                ShowEntryAlert("Please select a valid source account.", isSuccess: false, isWarning: false);
                return;
            }

            int? targetAccountId = null;
            string txnType = rblTxnType.SelectedValue;
            if (string.Equals(txnType, "Transfer", StringComparison.OrdinalIgnoreCase))
            {
                int parsedTarget;
                if (!int.TryParse(ddlTargetAccount.SelectedValue, out parsedTarget) || parsedTarget <= 0)
                {
                    ShowEntryAlert("Please select a valid target account.", isSuccess: false, isWarning: false);
                    return;
                }
                targetAccountId = parsedTarget;
            }

            decimal amount;
            if (!decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out amount) || amount <= 0m)
            {
                ShowEntryAlert("Please enter a valid transaction amount.", isSuccess: false, isWarning: false);
                return;
            }

            OperationResult result = _bll.ProcessTransaction(accountId, targetAccountId, txnType, amount, txtRemarks.Text);

            if (result.IsSuccess)
            {
                ShowEntryAlert(result.StatusMessage, isSuccess: !result.IsFlagged, isWarning: result.IsFlagged);
                txtAmount.Text = string.Empty;
                txtRemarks.Text = string.Empty;

                BindAccountDropdowns();
                BindSummary();
                upSummary.Update();

                gvTransactions.PageIndex = 0;
                gvTransactions.EditIndex = -1;
                BindGrid();
                upGrid.Update();
            }
            else
            {
                ShowEntryAlert(result.StatusMessage, isSuccess: false, isWarning: false);
            }
        }

        protected void btnClearEntry_Click(object sender, EventArgs e)
        {
            ddlSourceAccount.SelectedIndex = 0;
            rblTxnType.SelectedValue = "Deposit";
            ddlTargetAccount.SelectedIndex = 0;
            txtAmount.Text = string.Empty;
            txtRemarks.Text = string.Empty;
            pnlEntryAlert.Visible = false;
            UpdateTransferFieldVisibility();
            UpdateAccountInfoBanner();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            pnlGridAlert.Visible = false;
            gvTransactions.PageIndex = 0;
            gvTransactions.EditIndex = -1;
            BindGrid();
        }

        protected void btnResetFilter_Click(object sender, EventArgs e)
        {
            txtFilterAccount.Text = string.Empty;
            txtFilterRef.Text = string.Empty;
            ddlFilterTxnType.SelectedIndex = 0;
            ddlFilterStatus.SelectedIndex = 0;
            txtFromDate.Text = string.Empty;
            txtToDate.Text = string.Empty;
            pnlGridAlert.Visible = false;
            gvTransactions.PageIndex = 0;
            gvTransactions.EditIndex = -1;
            SortExpression = "TxnDate";
            SortDirection = "DESC";
            BindGrid();
        }

        protected void gvTransactions_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTransactions.EditIndex = -1;
            gvTransactions.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        protected void gvTransactions_Sorting(object sender, GridViewSortEventArgs e)
        {
            if (string.Equals(SortExpression, e.SortExpression, StringComparison.OrdinalIgnoreCase))
            {
                SortDirection = string.Equals(SortDirection, "ASC", StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC";
            }
            else
            {
                SortExpression = e.SortExpression;
                SortDirection = "ASC";
            }

            gvTransactions.EditIndex = -1;
            gvTransactions.PageIndex = 0;
            BindGrid();
        }

        protected void gvTransactions_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow &&
                (e.Row.RowState & DataControlRowState.Edit) > 0)
            {
                var ddlEditStatus = e.Row.FindControl("ddlEditStatus") as DropDownList;
                if (ddlEditStatus != null)
                {
                    string currentStatus = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ApprovalStatus"));
                    if (ddlEditStatus.Items.FindByValue(currentStatus) != null)
                    {
                        ddlEditStatus.SelectedValue = currentStatus;
                    }
                }
            }
        }

        protected void gvTransactions_RowEditing(object sender, GridViewEditEventArgs e)
        {
            if (!AuthHelper.IsBankEmployee())
            {
                ShowGridAlert("Access denied: Only BankEmployee accounts can review transactions.", isSuccess: false, isWarning: false);
                return;
            }

            pnlGridAlert.Visible = false;
            gvTransactions.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvTransactions_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvTransactions.EditIndex = -1;
            BindGrid();
        }

        protected void gvTransactions_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            if (!AuthHelper.IsBankEmployee())
            {
                ShowGridAlert("Access denied: Only BankEmployee accounts can update transactions.", isSuccess: false, isWarning: false);
                return;
            }

            int txnId = Convert.ToInt32(gvTransactions.DataKeys[e.RowIndex].Values["TxnId"]);
            GridViewRow row = gvTransactions.Rows[e.RowIndex];

            var ddlStatus = row.FindControl("ddlEditStatus") as DropDownList;
            var txtEditRemarks = row.FindControl("txtEditRemarks") as TextBox;

            string newStatus = ddlStatus != null ? ddlStatus.SelectedValue : "Posted";
            string newRemarks = txtEditRemarks != null ? txtEditRemarks.Text : null;

            OperationResult result = _bll.UpdateTransactionReview(txnId, newStatus, newRemarks);

            if (result.IsSuccess)
            {
                gvTransactions.EditIndex = -1;
                ShowGridAlert(result.StatusMessage, isSuccess: true, isWarning: false);
                BindGrid();

                BindSummary();
                upSummary.Update();

                BindAccountDropdowns();
                upEntry.Update();
            }
            else
            {
                ShowGridAlert(result.StatusMessage, isSuccess: false, isWarning: false);
            }
        }

        protected void gvTransactions_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (!AuthHelper.IsBankEmployee())
            {
                ShowGridAlert("Access denied: Only BankEmployee accounts can void transactions.", isSuccess: false, isWarning: false);
                return;
            }

            int txnId = Convert.ToInt32(gvTransactions.DataKeys[e.RowIndex].Values["TxnId"]);
            OperationResult result = _bll.DeleteOrVoidTransaction(txnId);

            if (result.IsSuccess)
            {
                gvTransactions.EditIndex = -1;
                ShowGridAlert(result.StatusMessage, isSuccess: true, isWarning: false);
                BindGrid();

                BindSummary();
                upSummary.Update();

                BindAccountDropdowns();
                upEntry.Update();
            }
            else
            {
                ShowGridAlert(result.StatusMessage, isSuccess: false, isWarning: false);
            }
        }

        protected string GetStatusBadgeCss(object statusObj)
        {
            string status = Convert.ToString(statusObj);
            if (string.Equals(status, "Posted", StringComparison.OrdinalIgnoreCase))
            {
                return "vp-badge vp-badge-posted";
            }
            if (string.Equals(status, "Flagged", StringComparison.OrdinalIgnoreCase))
            {
                return "vp-badge vp-badge-flagged";
            }
            return "vp-badge vp-badge-reversed";
        }

        private static DateTime? ParseDate(string input)
        {
            DateTime dt;
            if (DateTime.TryParseExact(
                (input ?? string.Empty).Trim(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out dt))
            {
                return dt;
            }

            return null;
        }

        private void ShowEntryAlert(string message, bool isSuccess, bool isWarning)
        {
            lblEntryMessage.Text = Server.HtmlEncode(message);
            pnlEntryAlert.CssClass = isWarning
                ? "alert alert-warning mb-3"
                : (isSuccess ? "alert alert-success mb-3" : "alert alert-danger mb-3");
            pnlEntryAlert.Visible = true;
        }

        private void ShowGridAlert(string message, bool isSuccess, bool isWarning)
        {
            lblGridMessage.Text = Server.HtmlEncode(message);
            pnlGridAlert.CssClass = isWarning
                ? "alert alert-warning mb-3"
                : (isSuccess ? "alert alert-success mb-3" : "alert alert-danger mb-3");
            pnlGridAlert.Visible = true;
        }
    }
}
