using HelpDesk.BL.Servises;
using HelpDesk.Db;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class DashboardUserControl : System.Web.UI.UserControl
    {
        private DashboardService _dashboardService;
        protected void Page_Load(object sender, EventArgs e)
        {
            _dashboardService = new DashboardService(new HelpDesk.Db.Giza());


            if (!IsPostBack)
            {

                GetTotalTicketsCount();
                GetTotalTicketsCompleteCountCompleted();
                GetTotalTicketsCompleteCountResolved();
                GetTotalTicketsCompleteCountInProgress();
                GetTotalTicketsCompleteCountOpen();
                GetTotalTicketsCompleteCountOnhold();
                GetTotalTicketsCompleteCountDeferred();
                GetTotalTicketsCompleteCountCanceled();
            }

        }


        public void GetTotalTicketsCount() 
        
        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCount();
            lblTotalTickets.Text = totalTickets.ToString();
        }  
        public void GetTotalTicketsCompleteCountCompleted() 
        
        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountCompleted();
            lblcompletedTickets.Text = totalTickets.ToString();
        }  
        public void GetTotalTicketsCompleteCountResolved() 
        
        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountResolved();
            lblResolvedTickets.Text = totalTickets.ToString();
        }
        public void GetTotalTicketsCompleteCountInProgress() 
        
        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountInProgress();
            lblInProgressTickets.Text = totalTickets.ToString();
        }  
        public void GetTotalTicketsCompleteCountOpen() 
        
        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountOpen();
            lblOpenTickets.Text = totalTickets.ToString();
        } 
        public void GetTotalTicketsCompleteCountOnhold() 
        
        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountOnhold();
            lblOnholdTickets.Text = totalTickets.ToString();
        }  
        public void GetTotalTicketsCompleteCountDeferred() 
        
        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountDeferred();
            lblDeferredTickets.Text = totalTickets.ToString();
        } 
        public void GetTotalTicketsCompleteCountCanceled() 
        
        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountCanceled();
            lblCanceledTickets.Text = totalTickets.ToString();
        }
    }
}