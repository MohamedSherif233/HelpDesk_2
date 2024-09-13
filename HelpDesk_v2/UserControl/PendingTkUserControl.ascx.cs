using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class PendingTKUserControl : System.Web.UI.UserControl
    {
        private TicketService _ticketService;
        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();

            // Pass both instances to the TicketService constructor
            _ticketService = new TicketService(context, contextGiza);
            if (!IsPostBack)
            {
                if (!UserIsAuthorized())
                {
                    Response.Redirect("~/AccessDenied.aspx");
                }
            }
            BindMainGridView();



        }

        private bool UserIsAuthorized()
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated)
            {
                return false;
            }

            string username = HttpContext.Current.User.Identity.Name;

            using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
            {
                var user = context.aspnet_Users.FirstOrDefault(u => u.UserName == username);
                if (user != null)
                {
                    var roles = _ticketService.GetUsersInRolesDBGIZA()
                                              .Where(ur => ur.UserId == user.UserId)
                                              .Select(ur => ur.RoleId)
                                              .ToList();

                    Guid roleIdToCheck = new Guid("c70d8a2e-125b-45f9-a767-4d5e259b0551");

                    return roles.Contains(roleIdToCheck);
                }
            }

            return false;
        }
        public void BindMainGridView()
        {
            var data = _ticketService.GetPendingTickets();
            GridView.DataSource = data.ToList();
            GridView.DataBind();
        }
        protected void GridView_HtmlRowPrepared(object sender, DevExpress.Web.ASPxGridViewTableRowEventArgs e)
        {
            if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            {
                string stateValue = Convert.ToString(e.GetValue("StateTxt"));

                if (string.Equals(stateValue, "Complete", StringComparison.OrdinalIgnoreCase))
                {
                    e.Row.BackColor = System.Drawing.Color.LightGreen;
                    e.Row.ForeColor = System.Drawing.Color.Black;
                }
            }

            if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            {
                string stateValue = Convert.ToString(e.GetValue("StateTxt"));

                if (string.Equals(stateValue, "Resolved", StringComparison.OrdinalIgnoreCase))
                {
                    e.Row.BackColor = System.Drawing.Color.LightGreen;
                    e.Row.ForeColor = System.Drawing.Color.Black;

                }
            }

            if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            {
                string stateValue = Convert.ToString(e.GetValue("StateTxt"));

                if (string.Equals(stateValue, "Open", StringComparison.OrdinalIgnoreCase))
                {
                    e.Row.BackColor = System.Drawing.Color.IndianRed;
                    e.Row.ForeColor = System.Drawing.Color.White;

                }
            }
            //if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            //{
            //    string stateValue = Convert.ToString(e.GetValue("StateTxt"));

            //    if (string.Equals(stateValue, "Complete", StringComparison.OrdinalIgnoreCase))
            //    {
            //        e.Row.BackColor = System.Drawing.Color.Aquamarine;
            //        e.Row.ForeColor = System.Drawing.Color.Black;
            //    }
            //}

            //if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            //{
            //    string stateValue = Convert.ToString(e.GetValue("StateId"));

            //    if (string.Equals(stateValue, "1", StringComparison.OrdinalIgnoreCase))
            //    {
            //        e.Row.BackColor = System.Drawing.Color.Green;
            //        e.Row.ForeColor = System.Drawing.Color.White;

            //    }
            //}

            //if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            //{
            //    string stateValue = Convert.ToString(e.GetValue("StateId"));

            //    if (string.Equals(stateValue, "Resolved", StringComparison.OrdinalIgnoreCase))
            //    {
            //        e.Row.BackColor = System.Drawing.Color.Green;
            //        e.Row.ForeColor = System.Drawing.Color.White;

            //    }
            //}

            //if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            //{
            //    string stateValue = Convert.ToString(e.GetValue("State"));

            //    if (string.Equals(stateValue, "Onhold", StringComparison.OrdinalIgnoreCase))
            //    {
            //        e.Row.BackColor = System.Drawing.Color.Yellow;


            //    }
            //}

            //if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            //{
            //    string stateValue = Convert.ToString(e.GetValue("State"));

            //    if (string.Equals(stateValue, "In Progress", StringComparison.OrdinalIgnoreCase))
            //    {
            //        e.Row.BackColor = System.Drawing.Color.Aqua;
            //        //e.Row.ForeColor = System.Drawing.Color.White;


            //    }
            //}

            //if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            //{
            //    string stateValue = Convert.ToString(e.GetValue("State"));

            //    if (string.Equals(stateValue, "Deferred", StringComparison.OrdinalIgnoreCase))
            //    {
            //        e.Row.BackColor = System.Drawing.Color.Black;
            //        e.Row.ForeColor = System.Drawing.Color.White;


            //    }
            //}

        }
        protected string CalculateDaysDifference(object dataItem)
        {
            object startDateObj = DataBinder.Eval(dataItem, "StartDate");
            object dueDateObj = DataBinder.Eval(dataItem, "DueDate");

            if (startDateObj == null || dueDateObj == null)
            {
                return "Days " + "N/A " + ";" + "Hours " + "N/A " + ";" + "Minutes " + "N/A " + ";" + "Seconds " + "N/A ";
            }

            DateTime startDate = Convert.ToDateTime(startDateObj);
            DateTime dueDate = Convert.ToDateTime(dueDateObj);
            TimeSpan difference = dueDate - startDate;

            int days = difference.Days;
            int hours = difference.Hours;
            int minutes = difference.Minutes;
            int seconds = difference.Seconds;

            return $"{days} days, {hours} hours, {minutes} minutes, {seconds} seconds";
        }
    }
}