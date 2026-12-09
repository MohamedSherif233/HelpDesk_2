using System;
using System.Linq;
using System.Web;
using System.Web.Security;
using HelpDesk.Db;
using HelpDesk.Db.Membership;

namespace HelpDesk_v3
{
    public partial class HelpDesk : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new Giza();
            var contextGiza = new Con_GIZA();
            UpdateWelcomeMessage();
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


        protected void LoginStatus1_LoggedOut(object sender, EventArgs e)
        {
            Session.Abandon();
            FormsAuthentication.SignOut();
            Response.Redirect("~/Default.aspx");
        }
    }
}