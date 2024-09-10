using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1
{
    public partial class Admin : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           // UpdateWelcomeMessage();
            if (!IsPostBack)
            {
                UpdateWelcomeMessage();
            }
        }

        protected void UpdateWelcomeMessage()
        {
            if (HttpContext.Current.User.Identity.IsAuthenticated)
            {
                string username = HttpContext.Current.User.Identity.Name;

                string fullName = GetFullNameByUsername(username);
                lblWelcome.Text = "Welcome : " + fullName + "!";
            }
            else
            {
                lblWelcome.Text = "";
            }
        }

        private string GetFullNameByUsername(string username)
        {
            using (HelpDesk.Db.Giza context = new HelpDesk.Db.Giza())
            {
                var userProfile = context.aspnet_Users.FirstOrDefault(u => u.UserName == username);
                return userProfile?.FullName ?? username;
            }
        }

        protected void LogOut_Click(object sender, EventArgs e)
        {
            //LogOut from system
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
           Response.Redirect("~/Login.aspx");
        }
    }
}