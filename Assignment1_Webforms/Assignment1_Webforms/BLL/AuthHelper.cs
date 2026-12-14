using System;
using System.Security.Principal;
using System.Threading;
using System.Web;
using System.Web.Security;
using Assignment1_Webforms.Models;

namespace Assignment1_Webforms.BLL
{
    /// <summary>
    /// FormsAuthentication + GenericPrincipal helper for WebForms RBAC.
    /// Stores Role and optional CustomerId inside the encrypted FormsAuthenticationTicket.
    /// </summary>
    public static class AuthHelper
    {
        public static void SignIn(UserAccount user, HttpResponse response, bool rememberMe = false)
        {
            if (user == null)
            {
                throw new ArgumentNullException("user");
            }
            if (response == null)
            {
                throw new ArgumentNullException("response");
            }

            string customerPart = user.CustomerId.HasValue ? user.CustomerId.Value.ToString() : string.Empty;
            string userData = string.Format("{0}|{1}", user.Role, customerPart);

            var ticket = new FormsAuthenticationTicket(
                1,
                user.Username,
                DateTime.Now,
                DateTime.Now.AddMinutes(30),
                rememberMe,
                userData,
                FormsAuthentication.FormsCookiePath);

            string encryptedTicket = FormsAuthentication.Encrypt(ticket);
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket)
            {
                HttpOnly = true,
                Secure = FormsAuthentication.RequireSSL,
                Path = FormsAuthentication.FormsCookiePath
            };

            if (rememberMe)
            {
                cookie.Expires = ticket.Expiration;
            }

            response.Cookies.Add(cookie);
        }

        public static void SignOut()
        {
            FormsAuthentication.SignOut();
            if (HttpContext.Current != null && HttpContext.Current.Session != null)
            {
                HttpContext.Current.Session.Abandon();
            }
        }

        public static void AttachPrincipalFromContext(HttpContext context)
        {
            if (context == null || context.User == null || !context.User.Identity.IsAuthenticated)
            {
                return;
            }

            var formsIdentity = context.User.Identity as FormsIdentity;
            if (formsIdentity == null || formsIdentity.Ticket == null)
            {
                return;
            }

            string role = ParseRole(formsIdentity.Ticket.UserData);
            if (string.IsNullOrEmpty(role))
            {
                return;
            }

            var principal = new GenericPrincipal(formsIdentity, new[] { role });
            context.User = principal;
            Thread.CurrentPrincipal = principal;
        }

        public static string GetCurrentRole()
        {
            var context = HttpContext.Current;
            if (context == null || context.User == null || !context.User.Identity.IsAuthenticated)
            {
                return null;
            }

            if (context.User.IsInRole(AppRoles.BankEmployee))
            {
                return AppRoles.BankEmployee;
            }

            if (context.User.IsInRole(AppRoles.User))
            {
                return AppRoles.User;
            }

            var formsIdentity = context.User.Identity as FormsIdentity;
            return formsIdentity != null && formsIdentity.Ticket != null
                ? ParseRole(formsIdentity.Ticket.UserData)
                : null;
        }

        public static bool IsBankEmployee()
        {
            return string.Equals(GetCurrentRole(), AppRoles.BankEmployee, StringComparison.Ordinal);
        }

        public static int? GetCurrentCustomerId()
        {
            var context = HttpContext.Current;
            if (context == null || context.User == null || !context.User.Identity.IsAuthenticated)
            {
                return null;
            }

            var formsIdentity = context.User.Identity as FormsIdentity;
            if (formsIdentity == null || formsIdentity.Ticket == null || string.IsNullOrEmpty(formsIdentity.Ticket.UserData))
            {
                return null;
            }

            string[] parts = formsIdentity.Ticket.UserData.Split('|');
            int customerId;
            if (parts.Length >= 2 && int.TryParse(parts[1], out customerId) && customerId > 0)
            {
                return customerId;
            }

            return null;
        }

        private static string ParseRole(string userData)
        {
            if (string.IsNullOrWhiteSpace(userData))
            {
                return null;
            }

            string[] parts = userData.Split('|');
            string role = parts[0].Trim();
            if (string.Equals(role, AppRoles.BankEmployee, StringComparison.Ordinal))
            {
                return AppRoles.BankEmployee;
            }
            if (string.Equals(role, AppRoles.User, StringComparison.Ordinal))
            {
                return AppRoles.User;
            }

            return null;
        }
    }
}
