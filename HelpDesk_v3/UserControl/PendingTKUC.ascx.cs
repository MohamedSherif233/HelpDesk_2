using HelpDesk.BL.Servises;
using System;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class PendingTKUC : System.Web.UI.UserControl
    {
        private TicketService _ticketService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();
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

            if (Roles.IsUserInRole(username, "Administrators") || Roles.IsUserInRole(username, "IS"))
            {
                return true;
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
                    e.Row.BackColor = System.Drawing.Color.Green;
                    e.Row.ForeColor = System.Drawing.Color.White;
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

            if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            {
                string stateValue = Convert.ToString(e.GetValue("StateTxt"));

                if (string.Equals(stateValue, "Created", StringComparison.OrdinalIgnoreCase))
                {
                    e.Row.BackColor = System.Drawing.Color.IndianRed;
                    e.Row.ForeColor = System.Drawing.Color.White;
                }
            }


            if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            {
                string stateValue = Convert.ToString(e.GetValue("StateTxt"));

                if (string.Equals(stateValue, "ReopenTicket", StringComparison.OrdinalIgnoreCase))
                {
                    e.Row.BackColor = System.Drawing.Color.IndianRed;
                    e.Row.ForeColor = System.Drawing.Color.White;
                }
            }

            if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            {
                string stateValue = Convert.ToString(e.GetValue("StateTxt"));

                if (string.Equals(stateValue, "Onhold", StringComparison.OrdinalIgnoreCase))
                {
                    e.Row.BackColor = System.Drawing.Color.Beige;
                    e.Row.ForeColor = System.Drawing.Color.Black;
                }
            }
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