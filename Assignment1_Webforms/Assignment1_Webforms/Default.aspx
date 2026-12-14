<%@ Page Title="Branch Teller & Ledger" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Assignment1_Webforms._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Global Async Loading Indicator -->
    <asp:UpdateProgress ID="upProgress" runat="server" DisplayAfter="80">
        <ProgressTemplate>
            <div class="vp-progress-banner">
                <span class="spinner-border spinner-border-sm text-light" role="status" aria-hidden="true"></span>
                <span>Processing banking operation...</span>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>

    <!-- =================================================================== -->
    <!-- ZONE 1: Branch KPI Summary (Conditional UpdatePanel)                -->
    <!-- =================================================================== -->
    <asp:UpdatePanel ID="upSummary" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="d-flex justify-content-between align-items-center mb-2">
                <div>
                    <h4 class="mb-0 fw-bold text-dark">VaultPulse Branch Console</h4>
                    <asp:Label ID="lblSummaryScope" runat="server" CssClass="text-muted small" />
                </div>
                <asp:Button ID="btnRefreshSummary" runat="server"
                    Text="Refresh Metrics"
                    CssClass="btn btn-outline-secondary btn-sm"
                    CausesValidation="false"
                    OnClick="btnRefreshSummary_Click" />
            </div>

            <div class="row g-3 mb-4">
                <div class="col-sm-6 col-lg-3">
                    <div class="vp-kpi-card p-3">
                        <div class="vp-kpi-label">Total Deposits</div>
                        <div class="vp-kpi-value text-success">
                            &#8377;<asp:Label ID="lblTotalDeposits" runat="server" Text="0.00" />
                        </div>
                    </div>
                </div>
                <div class="col-sm-6 col-lg-3">
                    <div class="vp-kpi-card p-3">
                        <div class="vp-kpi-label">Total Withdrawals</div>
                        <div class="vp-kpi-value text-primary">
                            &#8377;<asp:Label ID="lblTotalWithdrawals" runat="server" Text="0.00" />
                        </div>
                    </div>
                </div>
                <div class="col-sm-6 col-lg-3">
                    <div class="vp-kpi-card p-3">
                        <div class="vp-kpi-label">Flagged High-Value (&gt; &#8377;50k)</div>
                        <div class="vp-kpi-value text-warning">
                            <asp:Label ID="lblFlaggedCount" runat="server" Text="0" />
                        </div>
                    </div>
                </div>
                <div class="col-sm-6 col-lg-3">
                    <div class="vp-kpi-card p-3">
                        <div class="vp-kpi-label">Active Accounts</div>
                        <div class="vp-kpi-value">
                            <asp:Label ID="lblActiveAccounts" runat="server" Text="0" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <!-- =================================================================== -->
    <!-- ZONE 2: Teller Transaction Entry (Conditional UpdatePanel + RBAC)   -->
    <!-- =================================================================== -->
    <asp:UpdatePanel ID="upEntry" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Panel ID="pnlReadOnlyNotice" runat="server" Visible="false" CssClass="alert alert-info mb-4">
                <strong>Read-Only Mode (User Role):</strong> You are signed in with read-only access. You can inspect account metrics, search, sort, and paginate the transaction ledger below, while teller posting and supervisor review actions are restricted to <code>BankEmployee</code>.
            </asp:Panel>

            <asp:Panel ID="pnlEntryContainer" runat="server" CssClass="card shadow-sm border-0 mb-4">
                <div class="card-header bg-white py-3 d-flex justify-content-between align-items-center">
                    <h5 class="mb-0 fw-semibold">Teller Transaction Entry</h5>
                    <span class="badge bg-light text-dark border">Threshold: &gt; &#8377;50,000 auto-flagged | Savings Min: &#8377;1,000</span>
                </div>
                <div class="card-body">
                    <asp:Panel ID="pnlEntryAlert" runat="server" Visible="false" CssClass="alert mb-3">
                        <asp:Label ID="lblEntryMessage" runat="server" />
                    </asp:Panel>

                    <div class="row g-3">
                        <div class="col-md-6">
                            <label for="ddlSourceAccount" class="form-label fw-semibold">Source Account</label>
                            <asp:DropDownList ID="ddlSourceAccount" runat="server"
                                CssClass="form-select"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlSourceAccount_SelectedIndexChanged" />
                            <asp:RequiredFieldValidator ID="rfvSourceAccount" runat="server"
                                ControlToValidate="ddlSourceAccount"
                                InitialValue=""
                                ErrorMessage="Please select a source account."
                                CssClass="text-danger small mt-1"
                                Display="Dynamic"
                                ValidationGroup="TellerEntry" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label fw-semibold d-block">Transaction Type</label>
                            <asp:RadioButtonList ID="rblTxnType" runat="server"
                                RepeatDirection="Horizontal"
                                CssClass="vp-rbl-horizontal mt-1"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="rblTxnType_SelectedIndexChanged">
                                <asp:ListItem Text="Deposit" Value="Deposit" Selected="True" />
                                <asp:ListItem Text="Withdrawal" Value="Withdrawal" />
                                <asp:ListItem Text="Transfer" Value="Transfer" />
                            </asp:RadioButtonList>
                        </div>

                        <!-- Dynamic Account Info Banner -->
                        <div class="col-12">
                            <asp:Panel ID="pnlAccountBanner" runat="server" Visible="false" CssClass="vp-account-banner">
                                <div class="row g-2 small">
                                    <div class="col-sm-3">
                                        <span class="text-muted d-block">Account Type</span>
                                        <strong><asp:Label ID="lblBannerAccountType" runat="server" /></strong>
                                    </div>
                                    <div class="col-sm-3">
                                        <span class="text-muted d-block">Account Status</span>
                                        <strong><asp:Label ID="lblBannerStatus" runat="server" /></strong>
                                    </div>
                                    <div class="col-sm-3">
                                        <span class="text-muted d-block">Available Balance</span>
                                        <strong class="vp-tabular text-primary">&#8377;<asp:Label ID="lblBannerBalance" runat="server" /></strong>
                                    </div>
                                    <div class="col-sm-3">
                                        <span class="text-muted d-block">Remaining Daily Withdrawal Limit</span>
                                        <strong class="vp-tabular">&#8377;<asp:Label ID="lblBannerDailyLimit" runat="server" /></strong>
                                    </div>
                                </div>
                            </asp:Panel>
                        </div>

                        <!-- Conditional Target Account (only for Transfer) -->
                        <asp:Panel ID="pnlTargetAccount" runat="server" Visible="false" CssClass="col-md-6">
                            <label for="ddlTargetAccount" class="form-label fw-semibold">Target Account (Intra-Bank Transfer)</label>
                            <asp:DropDownList ID="ddlTargetAccount" runat="server" CssClass="form-select" Enabled="false" />
                            <asp:RequiredFieldValidator ID="rfvTargetAccount" runat="server"
                                ControlToValidate="ddlTargetAccount"
                                InitialValue=""
                                ErrorMessage="Please select a target account for transfer."
                                CssClass="text-danger small mt-1"
                                Display="Dynamic"
                                Enabled="false"
                                ValidationGroup="TellerEntry" />
                            <asp:CompareValidator ID="cvDifferentAccounts" runat="server"
                                ControlToValidate="ddlTargetAccount"
                                ControlToCompare="ddlSourceAccount"
                                Operator="NotEqual"
                                Type="String"
                                ErrorMessage="Self-transfer is not allowed. Choose a different target account."
                                CssClass="text-danger small mt-1"
                                Display="Dynamic"
                                Enabled="false"
                                ValidationGroup="TellerEntry" />
                        </asp:Panel>

                        <div class="col-md-3">
                            <label for="txtAmount" class="form-label fw-semibold">Amount (&#8377;)</label>
                            <asp:TextBox ID="txtAmount" runat="server" CssClass="form-control" placeholder="e.g. 5000.00" />
                            <asp:RequiredFieldValidator ID="rfvAmount" runat="server"
                                ControlToValidate="txtAmount"
                                ErrorMessage="Amount is required."
                                CssClass="text-danger small mt-1"
                                Display="Dynamic"
                                ValidationGroup="TellerEntry" />
                            <asp:RangeValidator ID="rvAmount" runat="server"
                                ControlToValidate="txtAmount"
                                Type="Double"
                                MinimumValue="1"
                                MaximumValue="10000000"
                                ErrorMessage="Enter a valid amount between ₹1 and ₹1,00,00,000."
                                CssClass="text-danger small mt-1"
                                Display="Dynamic"
                                ValidationGroup="TellerEntry" />
                        </div>

                        <div class="col-md-3">
                            <label for="txtRemarks" class="form-label fw-semibold">Remarks (Optional)</label>
                            <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="250" placeholder="Counter narration" />
                        </div>

                        <div class="col-12 d-flex gap-2">
                            <asp:Button ID="btnProcessTxn" runat="server"
                                Text="Process Transaction"
                                CssClass="btn btn-primary fw-semibold"
                                ValidationGroup="TellerEntry"
                                OnClick="btnProcessTxn_Click" />
                            <asp:Button ID="btnClearEntry" runat="server"
                                Text="Clear"
                                CssClass="btn btn-outline-secondary"
                                CausesValidation="false"
                                OnClick="btnClearEntry_Click" />
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>

    <!-- =================================================================== -->
    <!-- ZONE 3: Live Audit Ledger GridView (Conditional UpdatePanel)        -->
    <!-- =================================================================== -->
    <asp:UpdatePanel ID="upGrid" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="card shadow-sm border-0">
                <div class="card-header bg-white py-3 d-flex justify-content-between align-items-center">
                    <h5 class="mb-0 fw-semibold">Live Transaction Audit Ledger</h5>
                    <asp:Label ID="lblTotalRecords" runat="server" CssClass="text-muted small" />
                </div>
                <div class="card-body">
                    <!-- Filter Bar -->
                    <div class="row g-2 align-items-end mb-3 pb-3 border-bottom">
                        <div class="col-sm-6 col-md-2">
                            <label class="form-label small fw-semibold mb-1">Account No</label>
                            <asp:TextBox ID="txtFilterAccount" runat="server" CssClass="form-control form-control-sm" placeholder="e.g. VP1001" />
                        </div>
                        <div class="col-sm-6 col-md-2">
                            <label class="form-label small fw-semibold mb-1">Reference No</label>
                            <asp:TextBox ID="txtFilterRef" runat="server" CssClass="form-control form-control-sm" placeholder="TXN-..." />
                        </div>
                        <div class="col-sm-6 col-md-2">
                            <label class="form-label small fw-semibold mb-1">Txn Type</label>
                            <asp:DropDownList ID="ddlFilterTxnType" runat="server" CssClass="form-select form-select-sm">
                                <asp:ListItem Text="All Types" Value="" />
                                <asp:ListItem Text="Deposit" Value="Deposit" />
                                <asp:ListItem Text="Withdrawal" Value="Withdrawal" />
                                <asp:ListItem Text="Transfer" Value="Transfer" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-6 col-md-2">
                            <label class="form-label small fw-semibold mb-1">Status</label>
                            <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="form-select form-select-sm">
                                <asp:ListItem Text="All Statuses" Value="" />
                                <asp:ListItem Text="Posted" Value="Posted" />
                                <asp:ListItem Text="Flagged" Value="Flagged" />
                                <asp:ListItem Text="Reversed" Value="Reversed" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-sm-6 col-md-2">
                            <label class="form-label small fw-semibold mb-1">From Date</label>
                            <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control form-control-sm" TextMode="Date" />
                        </div>
                        <div class="col-sm-6 col-md-2">
                            <label class="form-label small fw-semibold mb-1">To Date</label>
                            <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control form-control-sm" TextMode="Date" />
                        </div>
                        <div class="col-12 d-flex gap-2 mt-2">
                            <asp:Button ID="btnFilter" runat="server"
                                Text="Apply Filters"
                                CssClass="btn btn-dark btn-sm"
                                CausesValidation="false"
                                OnClick="btnFilter_Click" />
                            <asp:Button ID="btnResetFilter" runat="server"
                                Text="Reset"
                                CssClass="btn btn-outline-secondary btn-sm"
                                CausesValidation="false"
                                OnClick="btnResetFilter_Click" />
                        </div>
                    </div>

                    <asp:Panel ID="pnlGridAlert" runat="server" Visible="false" CssClass="alert mb-3">
                        <asp:Label ID="lblGridMessage" runat="server" />
                    </asp:Panel>

                    <div class="table-responsive">
                        <asp:GridView ID="gvTransactions" runat="server"
                            CssClass="table table-hover table-bordered align-middle mb-0 vp-grid small"
                            HeaderStyle-CssClass="table-light"
                            AutoGenerateColumns="False"
                            DataKeyNames="TxnId,ApprovalStatus"
                            AllowPaging="True"
                            AllowCustomPaging="True"
                            PageSize="10"
                            AllowSorting="True"
                            EmptyDataText="No transactions match the selected filters."
                            OnPageIndexChanging="gvTransactions_PageIndexChanging"
                            OnSorting="gvTransactions_Sorting"
                            OnRowDataBound="gvTransactions_RowDataBound"
                            OnRowEditing="gvTransactions_RowEditing"
                            OnRowUpdating="gvTransactions_RowUpdating"
                            OnRowCancelingEdit="gvTransactions_RowCancelingEdit"
                            OnRowDeleting="gvTransactions_RowDeleting">
                            <PagerStyle CssClass="pagination-ys" HorizontalAlign="Right" />
                            <Columns>
                                <asp:BoundField DataField="ReferenceNo" HeaderText="Reference No" ReadOnly="True" SortExpression="ReferenceNo" ItemStyle-CssClass="vp-tabular fw-semibold" />
                                <asp:BoundField DataField="TxnDate" HeaderText="Date &amp; Time" ReadOnly="True" DataFormatString="{0:dd-MMM-yyyy HH:mm}" SortExpression="TxnDate" ItemStyle-CssClass="vp-tabular" />

                                <asp:TemplateField HeaderText="Source Account" SortExpression="AccountNumber">
                                    <ItemTemplate>
                                        <div class="fw-semibold vp-tabular"><%# Server.HtmlEncode(Convert.ToString(Eval("SourceAccountNumber"))) %></div>
                                        <div class="text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("CustomerName"))) %></div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Target Account">
                                    <ItemTemplate>
                                        <span class="vp-tabular"><%# Eval("TargetAccountNumber") == DBNull.Value ? "—" : Server.HtmlEncode(Convert.ToString(Eval("TargetAccountNumber"))) %></span>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="TxnType" HeaderText="Type" ReadOnly="True" SortExpression="TxnType" />
                                <asp:BoundField DataField="Amount" HeaderText="Amount (&#8377;)" ReadOnly="True" DataFormatString="{0:N2}" SortExpression="Amount" HeaderStyle-CssClass="text-end" ItemStyle-CssClass="vp-tabular text-end fw-semibold" />
                                <asp:BoundField DataField="ClosingBalance" HeaderText="Closing Bal (&#8377;)" ReadOnly="True" DataFormatString="{0:N2}" SortExpression="ClosingBalance" HeaderStyle-CssClass="text-end" ItemStyle-CssClass="vp-tabular text-end" />

                                <asp:TemplateField HeaderText="Status" SortExpression="ApprovalStatus">
                                    <ItemTemplate>
                                        <span class='<%# GetStatusBadgeCss(Eval("ApprovalStatus")) %>'>
                                            <%# Server.HtmlEncode(Convert.ToString(Eval("ApprovalStatus"))) %>
                                        </span>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList ID="ddlEditStatus" runat="server" CssClass="form-select form-select-sm">
                                            <asp:ListItem Text="Posted" Value="Posted" />
                                            <asp:ListItem Text="Flagged" Value="Flagged" />
                                            <asp:ListItem Text="Reversed" Value="Reversed" />
                                        </asp:DropDownList>
                                    </EditItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Remarks">
                                    <ItemTemplate>
                                        <%# Server.HtmlEncode(Convert.ToString(Eval("Remarks") == DBNull.Value ? "" : Eval("Remarks"))) %>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtEditRemarks" runat="server"
                                            Text='<%# Bind("Remarks") %>'
                                            CssClass="form-control form-control-sm"
                                            MaxLength="250" />
                                    </EditItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Supervisor Actions">
                                    <ItemTemplate>
                                        <div class="d-flex gap-1">
                                            <asp:LinkButton ID="lnkEdit" runat="server"
                                                CommandName="Edit"
                                                Text="Review"
                                                CssClass="btn btn-outline-primary btn-sm"
                                                CausesValidation="false" />
                                            <asp:LinkButton ID="lnkDelete" runat="server"
                                                CommandName="Delete"
                                                Text="Void"
                                                CssClass="btn btn-outline-danger btn-sm"
                                                CausesValidation="false"
                                                OnClientClick="return confirm('Attempt to void/delete this transaction?');" />
                                        </div>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <div class="d-flex gap-1">
                                            <asp:LinkButton ID="lnkUpdate" runat="server"
                                                CommandName="Update"
                                                Text="Save"
                                                CssClass="btn btn-success btn-sm"
                                                CausesValidation="false" />
                                            <asp:LinkButton ID="lnkCancel" runat="server"
                                                CommandName="Cancel"
                                                Text="Cancel"
                                                CssClass="btn btn-secondary btn-sm"
                                                CausesValidation="false" />
                                        </div>
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
