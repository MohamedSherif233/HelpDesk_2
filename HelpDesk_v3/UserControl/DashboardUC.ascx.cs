using DevExpress.Spreadsheet.Charts;
using DevExpress.XtraCharts;
using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using Series = DevExpress.XtraCharts.Series;

namespace HelpDesk_v2.UserControl
{
    public partial class DashboardUC : System.Web.UI.UserControl
    {
        private DashboardService _dashboardService;

        protected void Page_Load(object sender, EventArgs e)
        {
            _dashboardService = new DashboardService(new HelpDesk.Db.Giza());

            if (!IsPostBack)
            {
                LoadYearsTickets();
                //Tickets
                GetTotalTicketsCount();
                GetTotalTicketsCompleteCountCompleted();
                GetTotalTicketsCompleteCountResolved();
                GetTotalTicketsCompleteCountInProgress();
                GetTotalTicketsCompleteCountOpen();
                GetTotalTicketsCompleteCountOnhold();
                GetTotalTicketsCompleteCountDeferred();
                GetTotalTicketsCompleteCountCanceled();
                GetTotalTicketsCompleteCountRejected();
                GetTotalTicketsCompleteCountReopenTicket();
                GetTotalTicketsCompleteCountCreated();
                LoadYearsTicketsReopenTicket();
                //Requests
                LoadYearsRequests();
                GetTotalRequestsCount();
                GetTotalRequestsCompleteCountCompleted();
                GetTotalRequestsCompleteCountResolved();
                GetTotalRequestsCompleteCountInProgress();
                GetTotalRequestsCompleteCountOpen();
                GetTotalRequestsCompleteCountOnhold();
                GetTotalRequestsCompleteCountDeferred();
                GetTotalRequestsCompleteCountCanceled();
                GetTotalRequestsCompleteCountRejected();
            }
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


   
        private void LoadYearsTicketsReopenTicket()
        {
            using (var context = new HelpDesk.Db.Giza())
            {
                var years = context.Tickets
                    .Where(ticket => ticket.StartDate.HasValue)
                    .Select(ticket => ticket.StartDate.Value.Year)
                    .Distinct()
                    .OrderBy(year => year)
                    .ToList();

                YearDropDownList9.Items.Clear();
                foreach (var year in years)
                {
                    YearDropDownList9.Items.Add(new ListItem(year.ToString(), year.ToString()));
                }

                if (years.Any())
                {
                    YearDropDownList9.SelectedValue = DateTime.Now.Year.ToString();
                    PopulateChartWithTicketDataReopenTicket(DateTime.Now.Year);
                }
            }
        }
        protected void YearDropDownListReopenTicket_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedYear = int.Parse(YearDropDownList9.SelectedValue);
            PopulateChartWithTicketDataReopenTicket(selectedYear);
        }
        //private void PopulateChartWithTicketDataReopenTicket(int year)
        //{
        //    Guid loggedInUserId = GetLoggedInUserId();

        //    using (var context = new HelpDesk.Db.Giza())
        //    {
        //        var filteredAudits = (from audit in context.TicketAudits
        //                              join state in context.States on audit.StateId equals state.StateId
        //                              join ticket in context.Tickets on audit.Ticket_Id equals ticket.Ticket_Id
        //                              where audit.StateId == 10 &&
        //                                    audit.ActionType == "Update to" &&
        //                                    audit.AuditDate.HasValue &&
        //                                    audit.AuditDate.Value.Year == year &&
        //                                     audit.Createdby == loggedInUserId
        //                              select new
        //                              {
        //                                  audit.Ticket_Id,
        //                                  ticket.Ticket_NO,
        //                                  audit.AuditDate,
        //                                  state.StateTxt,
        //                              }).ToList();

        //        var groupedTickets = filteredAudits
        //            .GroupBy(a => a.Ticket_Id)
        //            .Select(g => g.OrderBy(a => a.AuditDate).First())
        //            .GroupBy(a => new { Month = a.AuditDate.Value.Month, a.StateTxt })
        //            .Select(g => new
        //            {
        //                Month = g.Key.Month,
        //                StateTxt = g.Key.StateTxt,
        //                TicketNOs = g.Select(x => x.Ticket_NO).Distinct().ToList()
        //            })
        //            .OrderBy(d => d.Month)
        //            .ToList();

        //        WebChartControl4.Series.Clear();

        //        Series totalSeries = new Series($"Total Tickets for {year}", ViewType.Bar);

        //        for (int month = 1; month <= 12; month++)
        //        {
        //            var ticketData = groupedTickets.FirstOrDefault(data => data.Month == month);
        //            int totalTickets = ticketData?.TicketNOs.Count ?? 0;
        //        }

        //        WebChartControl4.Series.Add(totalSeries);

        //        var stateColors = new Dictionary<string, Color>
        //{
        //    { "ReopenTicket", Color.Red },
        //};

        //        var distinctStates = groupedTickets.Select(t => t.StateTxt).Distinct();

        //        foreach (var stateTxt in distinctStates)
        //        {
        //            Series stateSeries = new Series($" {stateTxt} Tickets", ViewType.StackedBar);

        //            if (stateColors.ContainsKey(stateTxt))
        //            {
        //                stateSeries.View.Color = stateColors[stateTxt];
        //            }

        //            for (int month = 1; month <= 12; month++)
        //            {
        //                var ticketData = groupedTickets.FirstOrDefault(d => d.Month == month && d.StateTxt == stateTxt);
        //                var ticketNOs = ticketData?.TicketNOs ?? new List<string>();

        //                string tooltip = string.Join(", ", ticketNOs);

        //                string monthName = new DateTime(year, month, 1).ToString("MMMM");
        //                SeriesPoint point = new SeriesPoint(monthName, ticketNOs.Count);
        //                point.ToolTipHint = $"Ticket NOs: {tooltip}";

        //                point.Argument = $"{monthName} ({string.Join(", ", ticketNOs)})";

        //                stateSeries.Points.Add(point);
        //            }

        //            WebChartControl4.Series.Add(stateSeries);
        //        }

        //        XYDiagram diagram = WebChartControl4.Diagram as XYDiagram;
        //        if (diagram != null)
        //        {
        //            diagram.AxisX.Title.Text = "Months";
        //            diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
        //            diagram.AxisX.Label.TextPattern = "{A}";
        //            diagram.AxisY.Visible = false;
        //        }

        //        WebChartControl4.DataBind();
        //    }
        //}


        private void PopulateChartWithTicketDataReopenTicket(int year)
        {
            Guid loggedInUserId = GetLoggedInUserId();

            using (var context = new HelpDesk.Db.Giza())
            {
                var filteredAudits = (from audit in context.TicketAudits
                                      join state in context.States on audit.StateId equals state.StateId
                                      join ticket in context.Tickets on audit.Ticket_Id equals ticket.Ticket_Id
                                      where audit.StateId == 10 &&
                                            audit.ActionType == "Update to" &&
                                            audit.AuditDate.HasValue &&
                                            audit.AuditDate.Value.Year == year &&
                                            audit.Createdby == loggedInUserId
                                      select new
                                      {
                                          audit.Ticket_Id,
                                          ticket.Ticket_NO,
                                          audit.AuditDate,
                                          state.StateTxt
                                      }).ToList();

                var ticketData = filteredAudits
                    .GroupBy(a => a.Ticket_Id)
                    .Select(g => g.OrderBy(a => a.AuditDate).First())
                    .GroupBy(a => new { Month = a.AuditDate.Value.Month, a.StateTxt })
                    .Select(g => new
                    {
                        Month = g.Key.Month,
                        StateTxt = g.Key.StateTxt,
                        TicketNOs = g.Select(x => x.Ticket_NO).Distinct().ToList()
                    })
                    .OrderBy(d => d.Month)
                    .ToList();

                WebChartControl4.Series.Clear();

                Series totalSeries = new Series($"Total Reopen Tickets for {year}", ViewType.Bar);

                for (int month = 1; month <= 12; month++)
                {
                    int totalTickets = ticketData
                        .Where(d => d.Month == month)
                        .Sum(d => d.TicketNOs.Count);

                    string monthName = new DateTime(year, month, 1).ToString("MMMM");
                    totalSeries.Points.Add(new SeriesPoint(monthName, totalTickets));
                }

                WebChartControl4.Series.Add(totalSeries);

                var stateColors = new Dictionary<string, Color>
        {
            { "ReopenTicket", Color.Red }
        };

                var distinctStates = ticketData.Select(t => t.StateTxt).Distinct();

                foreach (var stateTxt in distinctStates)
                {
                    Series stateSeries = new Series($"{stateTxt} Tickets", ViewType.StackedBar);

                    if (stateColors.ContainsKey(stateTxt))
                        stateSeries.View.Color = stateColors[stateTxt];

                    for (int month = 1; month <= 12; month++)
                    {
                        var monthData = ticketData
                            .FirstOrDefault(d => d.Month == month && d.StateTxt == stateTxt);

                        var ticketNOs = monthData?.TicketNOs ?? new List<string>();

                        string monthName = new DateTime(year, month, 1).ToString("MMMM");

                        SeriesPoint point = new SeriesPoint(monthName, ticketNOs.Count);
                        point.ToolTipHint = ticketNOs.Count > 0
                            ? $"Ticket NOs:\n{string.Join(", ", ticketNOs)}"
                            : "No Tickets";

                        stateSeries.Points.Add(point);
                    }

                    WebChartControl4.Series.Add(stateSeries);
                }

                XYDiagram diagram = WebChartControl4.Diagram as XYDiagram;
                if (diagram != null)
                {
                    diagram.AxisX.Title.Text = "Months";
                    diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                    diagram.AxisX.Label.TextPattern = "{A}";
                    diagram.AxisY.Visible = false;
                }

                WebChartControl4.DataBind();
            }
        }







        private void LoadYearsTickets()
        {
            using (var context = new HelpDesk.Db.Giza())
            {
                var years = context.Tickets
                    .Where(ticket => ticket.StartDate.HasValue)
                    .Select(ticket => ticket.StartDate.Value.Year)
                    .Distinct()
                    .OrderBy(year => year)
                    .ToList();

                YearDropDownList.Items.Clear();
                foreach (var year in years)
                {
                    YearDropDownList.Items.Add(new ListItem(year.ToString(), year.ToString()));
                }

                if (years.Any())
                {
                    YearDropDownList.SelectedValue = DateTime.Now.Year.ToString();
                    PopulateChartWithTicketData(DateTime.Now.Year);
                }
            }
        }

        protected void YearDropDownList_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedYear = int.Parse(YearDropDownList.SelectedValue);
            PopulateChartWithTicketData(selectedYear);
        }
        private void PopulateChartWithTicketData(int year)
        {
            Guid loggedInUserId = GetLoggedInUserId();

            using (var context = new HelpDesk.Db.Giza())
            {
                var ticketData = (from ticket in context.Tickets
                                  join state in context.States on ticket.StateId equals state.StateId
                                  where ticket.CreatedOn.HasValue
                                        && ticket.CreatedOn.Value.Year == year
                                        && (ticket.Createdby == loggedInUserId)
                                  group new { ticket, state } by new { ticket.CreatedOn.Value.Month, state.StateTxt } into groupData
                                  select new
                                  {
                                      Month = groupData.Key.Month,
                                      StateTxt = groupData.Key.StateTxt,
                                      TicketCount = groupData.Count()
                                  })
                                  .OrderBy(data => data.Month)
                                  .ToList();

                WebChartControl1.Series.Clear();

                Series totalSeries = new Series($"Total Tickets for {year}", ViewType.Bar);

                for (int month = 1; month <= 12; month++)
                {
                    int totalTickets = ticketData
                        .Where(data => data.Month == month)
                        .Sum(data => data.TicketCount);

                    string monthName = new DateTime(year, month, 1).ToString("MMMM");
                    totalSeries.Points.Add(new SeriesPoint(monthName, totalTickets));
                }

                WebChartControl1.Series.Add(totalSeries);

                var stateColors = new Dictionary<string, Color>
        {
            { "Deferred", Color.Gray },
            { "Complete", Color.SpringGreen },
            { "Onhold", Color.Orange },
            { "Resolved", Color.PaleGreen },
            { "Open", Color.Red },
            { "In Progress", Color.Purple },
            { "Canceled", Color.Brown },
            { "Rejected", Color.Black },
        };

                var distinctStateTxts = ticketData.Select(t => t.StateTxt).Distinct();

                foreach (var stateTxt in distinctStateTxts)
                {
                    Series stateSeries = new Series($" {stateTxt} Tickets", ViewType.StackedBar);

                    if (stateColors.ContainsKey(stateTxt))
                    {
                        stateSeries.View.Color = stateColors[stateTxt];
                    }

                    for (int month = 1; month <= 12; month++)
                    {
                        var ticketCount = ticketData
                            .FirstOrDefault(d => d.Month == month && d.StateTxt == stateTxt)?.TicketCount ?? 0;

                        string monthName = new DateTime(year, month, 1).ToString("MMMM");
                        stateSeries.Points.Add(new SeriesPoint(monthName, ticketCount));
                    }

                    WebChartControl1.Series.Add(stateSeries);
                }

                XYDiagram diagram = WebChartControl1.Diagram as XYDiagram;
                if (diagram != null)
                {
                    diagram.AxisX.Title.Text = "Months";
                    diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                    diagram.AxisX.Label.TextPattern = "{A}";
                    diagram.AxisY.Visible = false;

                }

                WebChartControl1.DataBind();
            }
        }


        public void GetTotalTicketsCount()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCountbyUserId();
            lblTotalTickets.Text = totalTickets.ToString() ;
            ;
        }

        public void GetTotalTicketsCompleteCountCompleted()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountCompletedbyUserId();
            lblcompletedTickets.Text = totalTickets.ToString();
        }

        public void GetTotalTicketsCompleteCountResolved()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountResolvedbyUserId();
            lblResolvedTickets.Text = totalTickets.ToString();
        }

        public void GetTotalTicketsCompleteCountInProgress()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountInProgressbyUserId();
            lblInProgressTickets.Text = totalTickets.ToString();
        }

        public void GetTotalTicketsCompleteCountOpen()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountOpenbyUserId();
            lblOpenTickets.Text = totalTickets.ToString();
        }

        public void GetTotalTicketsCompleteCountOnhold()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountOnholdbyUserId();
            lblOnholdTickets.Text = totalTickets.ToString();
        }

        public void GetTotalTicketsCompleteCountDeferred()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountDeferredbyUserId();
            lblDeferredTickets.Text = totalTickets.ToString();
        }

        public void GetTotalTicketsCompleteCountCanceled()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountCanceledbyUserId();
            lblCanceledTickets.Text = totalTickets.ToString();
        }


        public void GetTotalTicketsCompleteCountRejected()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountRejectedbyUserId();
            lblRejectedTickets.Text = totalTickets.ToString();
        }

        public void GetTotalTicketsCompleteCountReopenTicket()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountReopenTicketbyUserId();
            lblReopenTickets.Text = totalTickets.ToString();
        }

        public void GetTotalTicketsCompleteCountCreated()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountCreatedbyUserId();
            lblCreatedTickets.Text = totalTickets.ToString();
        }

        //Requests



        private void LoadYearsRequests()
        {
            using (var context = new HelpDesk.Db.Giza())
            {
                var years = context.Requests
                    .Where(request => request.CreatedOn.HasValue)
                    .Select(request => request.CreatedOn.Value.Year)
                    .Distinct()
                    .OrderBy(year => year)
                    .ToList();

                YearDropDownList2.Items.Clear();
                foreach (var year in years)
                {
                    YearDropDownList2.Items.Add(new ListItem(year.ToString(), year.ToString()));
                }

                if (years.Any())
                {
                    YearDropDownList2.SelectedValue = DateTime.Now.Year.ToString();
                    PopulateChartWithRequestData(DateTime.Now.Year);
                }
            }
        }

        protected void YearDropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedYear = int.Parse(YearDropDownList2.SelectedValue);
            PopulateChartWithRequestData(selectedYear);
        }

        private void PopulateChartWithRequestData(int year)
        {
            Guid loggedInUserId = GetLoggedInUserId();

            using (var context = new HelpDesk.Db.Giza())
            {
                var requestData = (from request in context.Requests
                                   join state in context.States on request.StateId equals state.StateId
                                   where request.CreatedOn.HasValue
                                         && request.CreatedOn.Value.Year == year
                                         && request.Createdby == loggedInUserId
                                   group new { request, state } by new { request.CreatedOn.Value.Month, state.StateTxt } into groupData
                                   select new
                                   {
                                       Month = groupData.Key.Month,
                                       StateTxt = groupData.Key.StateTxt,
                                       RequestCount = groupData.Count()
                                   })
                                   .OrderBy(data => data.Month)
                                   .ToList();

                WebChartControl2.Series.Clear();

                Series totalSeries = new Series($"Total Requests for {year}", ViewType.Bar);

                for (int month = 1; month <= 12; month++)
                {
                    int totalRequests = requestData
                        .Where(data => data.Month == month)
                        .Sum(data => data.RequestCount);

                    string monthName = new DateTime(year, month, 1).ToString("MMMM");
                    totalSeries.Points.Add(new SeriesPoint(monthName, totalRequests));
                }

                WebChartControl2.Series.Add(totalSeries);

                var stateColors = new Dictionary<string, Color>
        {
            { "Deferred", Color.Gray },
            { "Complete", Color.SpringGreen },
            { "Onhold", Color.Orange },
            { "Resolved", Color.PaleGreen },
            { "Open", Color.Red },
            { "In Progress", Color.Purple },
            { "Canceled", Color.Brown },
            { "Rejected", Color.Black },
        };

                var distinctStateTxts = requestData.Select(r => r.StateTxt).Distinct();

                foreach (var stateTxt in distinctStateTxts)
                {
                    Series stateSeries = new Series($" {stateTxt} Requests", ViewType.StackedBar);

                    if (stateColors.ContainsKey(stateTxt))
                    {
                        stateSeries.View.Color = stateColors[stateTxt];
                    }

                    for (int month = 1; month <= 12; month++)
                    {
                        var requestCount = requestData
                            .FirstOrDefault(d => d.Month == month && d.StateTxt == stateTxt)?.RequestCount ?? 0;

                        string monthName = new DateTime(year, month, 1).ToString("MMMM");
                        stateSeries.Points.Add(new SeriesPoint(monthName, requestCount));
                    }

                    WebChartControl2.Series.Add(stateSeries);
                }

                XYDiagram diagram = WebChartControl2.Diagram as XYDiagram;
                if (diagram != null)
                {
                    diagram.AxisX.Title.Text = "Months";
                    diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                    diagram.AxisX.Label.TextPattern = "{A}";
                    diagram.AxisY.Visible = false;

                }

                WebChartControl2.DataBind();
            }
        }

        
        public void GetTotalRequestsCount()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCountbyUserId();
            lblTotalRequests.Text = totalRequests.ToString();
        }

        public void GetTotalRequestsCompleteCountCompleted()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountCompletedbyUserId();
            lblcompletedRequests.Text = totalRequests.ToString();
        }

        public void GetTotalRequestsCompleteCountResolved()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountResolvedbyUserId();
            lblResolvedRequests.Text = totalRequests.ToString();
        }

        public void GetTotalRequestsCompleteCountInProgress()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountInProgressbyUserId();
            lblInProgressRequests.Text = totalRequests.ToString();
        }

        public void GetTotalRequestsCompleteCountOpen()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountOpenbyUserId();
            lblOpenRequests.Text = totalRequests.ToString();
        }

        public void GetTotalRequestsCompleteCountOnhold()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountOnholdbyUserId();
            lblOnholdRequests.Text = totalRequests.ToString();
        }

        public void GetTotalRequestsCompleteCountDeferred()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountDeferredbyUserId();
            lblDeferredRequests.Text = totalRequests.ToString();
        }

        public void GetTotalRequestsCompleteCountCanceled()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountCanceledbyUserId();
            lblCanceledRequests.Text = totalRequests.ToString();
        }


        public void GetTotalRequestsCompleteCountRejected()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountRejectedbyUserId();
            lblRejectedRequests.Text = totalRequests.ToString();
        }
    }
}