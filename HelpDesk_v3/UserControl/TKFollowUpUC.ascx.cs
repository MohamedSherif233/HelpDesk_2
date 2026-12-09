using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;

namespace HelpDesk_v1.UserControl
{
    public partial class TKFollowUpUC : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var conGiza = new HelpDesk.Db.Membership.Con_GIZA();

            BindGrid(context, conGiza);

            if (!IsPostBack)
            {
                if (!UserIsAuthorized())
                {
                    Response.Redirect("~/AccessDenied.aspx");
                }
                BindGrid(context, conGiza);
            }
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

        private void BindGrid(HelpDesk.Db.Giza context, HelpDesk.Db.Membership.Con_GIZA conGiza)
        {
            var reportService = new ReportService(context, conGiza);
            var data = reportService.GetTicketTrackingReport();

            TicketTrackingReport.DataSource = data;
            TicketTrackingReport.DataBind();
        }

        protected void GridView_HtmlDataCellPrepared(object sender, DevExpress.Web.ASPxGridViewTableDataCellEventArgs e)
        {
            var columnColors = new Dictionary<string, (System.Drawing.Color backColor, System.Drawing.Color foreColor)>()
    {
        { "OpenTickets", (System.Drawing.Color.LightYellow, System.Drawing.Color.DarkBlue) },
        { "ResolvedTickets", (System.Drawing.Color.LightGreen, System.Drawing.Color.DarkGreen) },
        { "CompleteTickets", (System.Drawing.Color.LightCyan, System.Drawing.Color.Navy) },
        { "InProgressTickets", (System.Drawing.Color.LightBlue, System.Drawing.Color.DarkBlue) },
        { "OnholdTickets", (System.Drawing.Color.LightPink, System.Drawing.Color.DarkRed) },
        { "DeferredTickets", (System.Drawing.Color.LightSalmon, System.Drawing.Color.Maroon) },
        { "CanceledTickets", (System.Drawing.Color.LightGray, System.Drawing.Color.Black) },
        { "RejectedTickets", (System.Drawing.Color.MistyRose, System.Drawing.Color.Red) }
    };

            if (columnColors.ContainsKey(e.DataColumn.FieldName))
            {
                string value = Convert.ToString(e.CellValue);

                if (int.TryParse(value, out int count) && count > 0)
                {
                    var colors = columnColors[e.DataColumn.FieldName];
                    e.Cell.BackColor = colors.backColor;
                    e.Cell.ForeColor = colors.foreColor;
                }
            }
        }
    }
}