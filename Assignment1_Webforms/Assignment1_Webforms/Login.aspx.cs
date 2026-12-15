using System;
using System.Web.Security;
using Assignment1_Webforms.BLL;
using Assignment1_Webforms.Models;

namespace Assignment1_Webforms
{
    public partial class Login : System.Web.UI.Page
    {
        private readonly BankingBll _bll = new BankingBll();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && User != null && User.Identity != null && User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                UserAccount user = _bll.AuthenticateUser(txtUsername.Text, txtPassword.Text);
                if (user == null)
                {
                    ShowError("Invalid username or password, or account is inactive.");
                    return;
                }

                AuthHelper.SignIn(user, Response, chkRememberMe.Checked);

                string returnUrl = FormsAuthentication.GetRedirectUrl(user.Username, chkRememberMe.Checked);
                if (string.IsNullOrWhiteSpace(returnUrl) ||
                    returnUrl.IndexOf("Login", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    returnUrl = "~/Default.aspx";
                }

                Response.Redirect(returnUrl, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                ShowError("Sign-in error: " + ex.Message);
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = Server.HtmlEncode(message);
            pnlError.Visible = true;
        }
    }
}
