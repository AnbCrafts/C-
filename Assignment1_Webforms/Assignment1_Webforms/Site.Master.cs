using System;
using System.Web.UI;
using Assignment1_Webforms.BLL;

namespace Assignment1_Webforms
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Context.User != null && Context.User.Identity != null && Context.User.Identity.IsAuthenticated)
            {
                pnlAuthInfo.Visible = true;
                lblCurrentUser.Text = Server.HtmlEncode(Context.User.Identity.Name);

                if (AuthHelper.IsBankEmployee())
                {
                    lblRoleBadge.Text = "BankEmployee (Read + Write)";
                    lblRoleBadge.CssClass = "badge bg-success";
                }
                else
                {
                    lblRoleBadge.Text = "User (Read-Only)";
                    lblRoleBadge.CssClass = "badge bg-secondary";
                }
            }
            else
            {
                pnlAuthInfo.Visible = false;
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            AuthHelper.SignOut();
            Response.Redirect("~/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
