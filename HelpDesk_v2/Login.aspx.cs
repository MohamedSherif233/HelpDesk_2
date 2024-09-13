using HelpDesk.BL.MembershipServises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using HelpDesk.Db.Membership;
using HelpDesk.BL.Servises;
using System.Data.SqlClient;

namespace HelpDesk_v1
{
    public partial class Login : System.Web.UI.Page
    {
        private TicketService _ticketService;
        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza(); 
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA(); 

            // Pass both instances to the TicketService constructor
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
            using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
            {
                var userProfile = context.aspnet_Users.FirstOrDefault(u => u.UserName == username);
                return userProfile?.UserId ?? Guid.Empty;
            }
        }
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            //if (!System.Web.HttpContext.Current.User.Identity.IsAuthenticated)
            //{

            //    Response.Redirect("~/Default.aspx");
            //}

            //else
            //{
            //    Response.Redirect("~/login.aspx");
            //}


            string Username = txtUsername.Text;
            string Password = txtPassword.Text;

            if (Membership.ValidateUser(Username, Password))
            {
                FormsAuthentication.SetAuthCookie(Username, false);
                Session["UserName"] = Username;
                Guid userId = GetUserIdByUsername(Username);
                using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
                {
                    var userRoles = _ticketService.GetUsersInRolesDBGIZA()
                        .Where(ur => ur.UserId == userId)
                        .Select(ur => ur.RoleId)
                        .ToList();

                    if (userRoles.Contains(new Guid("b33af43a-fe47-48bb-8904-13c365a61e59")))
                    {
                        Response.Redirect("~/Default.aspx");
                    }
                    else if (userRoles.Contains(new Guid("c70d8a2e-125b-45f9-a767-4d5e259b0551")))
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
