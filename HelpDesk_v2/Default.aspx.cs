using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;

namespace HelpDesk_v2
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //if (!System.Web.HttpContext.Current.User.Identity.IsAuthenticated)
            //{
            //    Response.Redirect("~/login.aspx");
            //}

            //else
            //{
            //    if (Roles.IsUserInRole("Admin"))
            //    {
            //        Response.Redirect("~/default_Admin.aspx");
            //    }
            //}
        }
    }
}