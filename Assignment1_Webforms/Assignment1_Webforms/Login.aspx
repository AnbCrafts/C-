<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Assignment1_Webforms.Login" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Sign In - VaultPulse WebForms</title>
    <link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" />
    <link href="~/Content/Site.css" rel="stylesheet" runat="server" />
</head>
<body class="bg-light">
    <form id="formLogin" runat="server" class="vp-console">
        <asp:ScriptManager ID="smLogin" runat="server">
            <Scripts>
                <asp:ScriptReference Name="WebForms.js" Assembly="System.Web" Path="~/Scripts/WebForms/WebForms.js" />
                <asp:ScriptReference Name="WebUIValidation.js" Assembly="System.Web" Path="~/Scripts/WebForms/WebUIValidation.js" />
            </Scripts>
        </asp:ScriptManager>
        <div class="container py-5">
            <div class="row justify-content-center">
                <div class="col-md-5 col-lg-4">
                    <div class="card shadow-sm border-0">
                        <div class="card-header bg-dark text-white py-3">
                            <h5 class="mb-0 fw-semibold">VaultPulse WebForms</h5>
                            <small class="text-secondary">Branch Teller &amp; Ledger Console</small>
                        </div>
                        <div class="card-body p-4">
                            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger py-2 px-3 small">
                                <asp:Label ID="lblError" runat="server" />
                            </asp:Panel>

                            <div class="mb-3">
                                <label for="txtUsername" class="form-label fw-semibold">Username</label>
                                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" MaxLength="50" autocomplete="username" />
                                <asp:RequiredFieldValidator ID="rfvUsername" runat="server"
                                    ControlToValidate="txtUsername"
                                    ErrorMessage="Username is required."
                                    CssClass="text-danger small mt-1"
                                    Display="Dynamic"
                                    ValidationGroup="LoginGroup" />
                            </div>

                            <div class="mb-3">
                                <label for="txtPassword" class="form-label fw-semibold">Password</label>
                                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" autocomplete="current-password" />
                                <asp:RequiredFieldValidator ID="rfvPassword" runat="server"
                                    ControlToValidate="txtPassword"
                                    ErrorMessage="Password is required."
                                    CssClass="text-danger small mt-1"
                                    Display="Dynamic"
                                    ValidationGroup="LoginGroup" />
                            </div>

                            <div class="form-check mb-3">
                                <asp:CheckBox ID="chkRememberMe" runat="server" CssClass="form-check-input" />
                                <label class="form-check-label small" for="chkRememberMe">Keep me signed in</label>
                            </div>

                            <asp:Button ID="btnLogin" runat="server"
                                Text="Sign In"
                                CssClass="btn btn-primary w-100 fw-semibold"
                                ValidationGroup="LoginGroup"
                                OnClick="btnLogin_Click" />

                            <hr class="my-3" />
                            <div class="small text-muted">
                                <div class="fw-semibold text-dark mb-1">Demo Accounts (RBAC):</div>
                                <div><strong>BankEmployee (Read + Write):</strong> <code>employee1</code> / <code>Bank@123</code></div>
                                <div><strong>User (Read-Only):</strong> <code>aarav.user</code> / <code>User@123</code></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
