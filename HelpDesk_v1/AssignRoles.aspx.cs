using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1
{
    public partial class AssignRoles : System.Web.UI.Page
    {
        private TicketService _ticketService;
        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza(); 
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA(); 

            _ticketService = new TicketService(context, contextGiza);

            UsersList();
            RolessList();
        }

        private void UsersList()
        {
            try
            {
                User.DataSource = _ticketService.GetUsers();
                User.TextField = "FullName";
                User.ValueField = "UserId";
                User.DataBind();

            }
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        private void RolessList()
        {
            try
            {
                Role.DataSource = _ticketService.GetRoles();
                Role.TextField = "FullName";
                Role.ValueField = "UserId";
                Role.DataBind();

            }
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void bSave_Click(object sender, EventArgs e)
        {
          
        }
    }
}