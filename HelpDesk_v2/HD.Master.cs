using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;

namespace HelpDesk_v2
{
    public partial class HD : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //if (!IsPostBack)
            //{
            //    if (!System.Web.HttpContext.Current.User.Identity.IsAuthenticated)
            //    {
            //        Response.Redirect("~/login.aspx");
            //    }

            //    else
            //    {
            //        // Response.Redirect("~/default.aspx");
            //    }
            //}
        }

        protected void LoginStatus1_LoggedOut(object sender, EventArgs e)
        {
            Session.Abandon();
            FormsAuthentication.SignOut();
            Response.Redirect("~/Default.aspx");
        }
    }
}