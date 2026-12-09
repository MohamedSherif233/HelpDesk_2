using HelpDesk.Db;
using HelpDesk.Db.Membership;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v3
{
    public partial class HDAdmin : System.Web.UI.MasterPage
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new Giza();
            var contextGiza = new Con_GIZA();



          UpdateWelcomeMessage();
            if (!IsPostBack)
            {
                if (!UserIsAuthorized())
                {
                    Response.Redirect("~/AccessDenied.aspx");
                }
                UpdateWelcomeMessage();
            }
        }


        private bool UserIsAuthorized()
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated)
            {
                return false;
            }

            string username = HttpContext.Current.User.Identity.Name;

            if (Roles.IsUserInRole(username, "Administrators") || Roles.IsUserInRole(username, "IS"))
            {
                return true;
            }

            return false;
        }

        protected void UpdateWelcomeMessage()
        {
            if (HttpContext.Current.User.Identity.IsAuthenticated)
            {
                string username = HttpContext.Current.User.Identity.Name;
                string fullName = GetFullNameByUsername(username);
                Literal1.Text = fullName + "!";
            }
            else
            {
                Literal1.Text = "";
            }
        }

        private string GetFullNameByUsername(string username)
        {
            using (Con_GIZA context = new Con_GIZA())
            {
                var user = context.aspnet_Users.FirstOrDefault(u => u.UserName == username);
                if (user == null)
                    return username; 

                var userInfo = context.UsersInfoes.FirstOrDefault(ui => ui.UserId == user.UserId);
                return userInfo?.FullName ?? username; 
            }
        }


        protected void bNotifications_Click(object sender, EventArgs e)
        {
            PopupControl.ShowOnPageLoad = true;
        }

      

        protected void LoginStatus1_LoggedOut(object sender, EventArgs e)
        {
            Session.Abandon();
            FormsAuthentication.SignOut();
            Response.Redirect("~/Default.aspx");
        }
    }
}