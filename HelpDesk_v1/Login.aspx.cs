using HelpDesk.BL.MembershipServises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using HelpDesk.Db;
using HelpDesk.BL.Servises;

namespace HelpDesk_v1
{
    public partial class Login : System.Web.UI.Page
    {
        private TicketService _ticketService;
        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza(); 
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA(); 

            
            _ticketService = new TicketService(context, contextGiza);
        }
        private Guid GetLoggedInUserId()
        {
            if (HttpContext.Current.User.Identity.IsAuthenticated)
            {
                string username = HttpContext.Current.User.Identity.Name;
                Guid userId = GetUserIdByUsername(username);
                return userId;
            }
            else
            {
                return Guid.Empty;
            }
        }
        private Guid GetUserIdByUsername(string username)
        {
            using (HelpDesk.Db.Giza context = new HelpDesk.Db.Giza())
            {
                var userProfile = context.aspnet_Users.FirstOrDefault(u => u.UserName == username);
                return userProfile?.UserId ?? Guid.Empty; 
            }
        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string Username = txtUsername.Text;
            string Password = txtPassword.Text;

            if (Membership.ValidateUser(Username, Password))
            {
                FormsAuthentication.SetAuthCookie(Username, false);
                Session["UserName"] = Username;
                Guid userId = GetUserIdByUsername(Username);
                using (HelpDesk.Db.Giza context = new HelpDesk.Db.Giza())
                {
                    var userRoles = _ticketService.GetUsersInRoles() 
                        .Where(ur => ur.UserId == userId)
                        .Select(ur => ur.RoleId)
                        .ToList();

                    if (userRoles.Contains(new Guid("abd08f13-90d5-4beb-a247-313855ef62a2")))
                    {
                        Response.Redirect("~/Default.aspx");
                    }
                    else if (userRoles.Contains(new Guid("b37cebad-0c75-44ea-934c-5cd8305dca43")))
                    {
                        Response.Redirect("~/DefaultAdmin.aspx");
                    }
                    else
                    {
                        lblError.Text = "User does not have the appropriate role. Please contact support.";
                    }
                }
            }
            else
            {
                lblError.Text = "Invalid username or password";
            }
        }

    }
}