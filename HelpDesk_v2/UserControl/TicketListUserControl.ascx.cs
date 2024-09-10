using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class TicketListUserControl : System.Web.UI.UserControl
    {
        private TicketService _ticketService;
        protected void Page_Load(object sender, EventArgs e)
        {
            _ticketService = new TicketService(new HelpDesk.Db.Giza());
<<<<<<< HEAD

            BindMainGridView();
        }
        public void BindMainGridView()
        {
            var data = _ticketService.GetTickets();
=======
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

            using (HelpDesk.Db.Giza context = new HelpDesk.Db.Giza())
            {
                var user = context.aspnet_Users.FirstOrDefault(u => u.UserName == username);
                if (user != null)
                {
                    var roles = _ticketService.GetUsersInRoles()
                                              .Where(ur => ur.UserId == user.UserId)
                                              .Select(ur => ur.RoleId)
                                              .ToList();

                    Guid roleIdToCheck1 = new Guid("abd08f13-90d5-4beb-a247-313855ef62a2");
                    Guid roleIdToCheck2 = new Guid("b37cebad-0c75-44ea-934c-5cd8305dca43");

                    return roles.Contains(roleIdToCheck1) || roles.Contains(roleIdToCheck2);
                }
            }

            return false;
        }

        //-----------------------------------------------
        public void BindMainGridView()
        {
            var data = _ticketService.GetTicketsbyuserid();
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
            GridView.DataSource = data.ToList();
            GridView.DataBind();
        }
        protected void GridView_HtmlRowPrepared(object sender, DevExpress.Web.ASPxGridViewTableRowEventArgs e)
        {

<<<<<<< HEAD
            if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            {
                string stateValue = Convert.ToString(e.GetValue("State"));

                if (string.Equals(stateValue, "Open", StringComparison.OrdinalIgnoreCase))
                {
                    e.Row.BackColor = System.Drawing.Color.Red;
                    e.Row.ForeColor = System.Drawing.Color.White;
                }
            }

            if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            {
                string stateValue = Convert.ToString(e.GetValue("State"));

                if (string.Equals(stateValue, "Complete", StringComparison.OrdinalIgnoreCase))
                {
                    e.Row.BackColor = System.Drawing.Color.Green;
                    e.Row.ForeColor = System.Drawing.Color.White;

=======

            if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            {
                string stateValue = Convert.ToString(e.GetValue("StateTxt"));

                if (string.Equals(stateValue, "Complete", StringComparison.OrdinalIgnoreCase))
                {
                    e.Row.BackColor = System.Drawing.Color.LightGreen;
                    e.Row.ForeColor = System.Drawing.Color.Black;
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                }
            }

            if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            {
<<<<<<< HEAD
                string stateValue = Convert.ToString(e.GetValue("State"));

                if (string.Equals(stateValue, "Resolved", StringComparison.OrdinalIgnoreCase))
                {
                    e.Row.BackColor = System.Drawing.Color.Green;
=======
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
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                    e.Row.ForeColor = System.Drawing.Color.White;

                }
            }

<<<<<<< HEAD
            if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            {
                string stateValue = Convert.ToString(e.GetValue("State"));

                if (string.Equals(stateValue, "Onhold", StringComparison.OrdinalIgnoreCase))
                {
                    e.Row.BackColor = System.Drawing.Color.Yellow;


                }
            }

            if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            {
                string stateValue = Convert.ToString(e.GetValue("State"));

                if (string.Equals(stateValue, "In Progress", StringComparison.OrdinalIgnoreCase))
                {
                    e.Row.BackColor = System.Drawing.Color.Aqua;
                    //e.Row.ForeColor = System.Drawing.Color.White;


                }
            }

            if (e.RowType == DevExpress.Web.GridViewRowType.Data)
            {
                string stateValue = Convert.ToString(e.GetValue("State"));

                if (string.Equals(stateValue, "Deferred", StringComparison.OrdinalIgnoreCase))
                {
                    e.Row.BackColor = System.Drawing.Color.Black;
                    e.Row.ForeColor = System.Drawing.Color.White;


                }
            }
=======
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
            //    string stateValue = Convert.ToString(e.GetValue("State"));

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
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1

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