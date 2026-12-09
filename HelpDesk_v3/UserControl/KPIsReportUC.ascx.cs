using DevExpress.Web;
using DevExpress.Web.Data;
using HelpDesk.BL.Servises;
using HelpDesk.Db;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class KPIsReportUC : System.Web.UI.UserControl
    {
        private ReportService _reportService;
        private TicketService _ticketService;

        protected void Page_Load(object sender, EventArgs e)
        {

            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();


            _ticketService = new TicketService(context, contextGiza);
            _reportService = new ReportService(context, contextGiza);

            LoadKPIsReportData();

            if (!IsPostBack)
            {
                LoadKPIsReportData();

            }


        }

        protected void bGenerateReportPopup_Click(object sender, EventArgs e)
        {
        }

        protected void bGenerateReportCancelPopup_Click(object sender, EventArgs e)
        {
        }

        private void LoadKPIsReportData()
        {
            var reportData = _reportService.GetKPIsValidationReport();
            gridViewT.DataSource = reportData;
            gridViewT.DataBind();
        }

    }
}