using DevExpress.XtraCharts;
using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class AdminDashboardUC : System.Web.UI.UserControl
    {
        private DashboardService _dashboardService;
        private HelpDesk.Db.Giza _context;

        protected void Page_Load(object sender, EventArgs e)
        {
            _dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            _context = new HelpDesk.Db.Giza();

            if (!IsPostBack)
            {


                if (!UserIsAuthorized())

                {
                    Response.Redirect("~/AccessDenied.aspx");
                }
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
                LoadYearsTickets();
                LoadYearsTicketsReopenTicket();
                LoadYearsTicketDetails();

                //Requests
                GetTotalRequestsCount();
                GetTotalRequestsCompleteCountCompleted();
                GetTotalRequestsCompleteCountResolved();
                GetTotalRequestsCompleteCountInProgress();
                GetTotalRequestsCompleteCountOpen();
                GetTotalRequestsCompleteCountOnhold();
                GetTotalRequestsCompleteCountDeferred();
                GetTotalRequestsCompleteCountCanceled();
                GetTotalRequestsCompleteCountRejected();
                LoadYearsRequests();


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
        private void LoadYearsTicketDetails()
        {
            using (var context = new HelpDesk.Db.Giza())
            {
                var years = context.Tickets
                    .Where(ticket => ticket.StartDate.HasValue)
                    .Select(ticket => ticket.StartDate.Value.Year)
                    .Distinct()
                    .OrderBy(year => year)
                    .ToList();

                YearDropDownList3.Items.Clear();
                foreach (var year in years)
                {
                    YearDropDownList3.Items.Add(new ListItem(year.ToString(), year.ToString()));
                }

                if (years.Any())
                {
                    YearDropDownList3.SelectedValue = DateTime.Now.Year.ToString();
                    PopulateChartWithTicketDataDetails(DateTime.Now.Year, QuarterDropDownList.SelectedValue);
                }
            }
        }
        protected void YearDropDownList3_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedYear = int.Parse(YearDropDownList3.SelectedValue);
            string selectedQuarter = QuarterDropDownList.SelectedValue;
            PopulateChartWithTicketDataDetails(selectedYear, selectedQuarter);
        }
        protected void QuarterDropDownList_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedYear = int.Parse(YearDropDownList3.SelectedValue);
            string selectedQuarter = QuarterDropDownList.SelectedValue;
            PopulateChartWithTicketDataDetails(selectedYear, selectedQuarter);
        }
        //private void PopulateChartWithTicketDataDetails(int year, string quarter)
        //{
        //    WebChartControl3.Series.Clear(); 

        //    DateTime startDate = DateTime.MinValue;
        //    DateTime endDate = DateTime.MinValue;

        //    switch (quarter)
        //    {
        //        case "Q1":
        //            startDate = new DateTime(year, 1, 1);
        //            endDate = new DateTime(year, 3, 31);
        //            break;
        //        case "Q2":
        //            startDate = new DateTime(year, 4, 1);
        //            endDate = new DateTime(year, 6, 30);
        //            break;
        //        case "Q3":
        //            startDate = new DateTime(year, 7, 1);
        //            endDate = new DateTime(year, 9, 30);
        //            break;
        //        case "Q4":
        //            startDate = new DateTime(year, 10, 1);
        //            endDate = new DateTime(year, 12, 31);
        //            break;
        //        default:
        //            return;
        //    }

        //    using (var context = new HelpDesk.Db.Giza())
        //    {
        //        var ticketData = (from ticket in context.Tickets
        //                          where ticket.StartDate.HasValue &&
        //                                ticket.StartDate.Value >= startDate &&
        //                                ticket.StartDate.Value <= endDate
        //                          select new
        //                          {
        //                              ticket.Ticket_Id,
        //                              ticket.Ticket_NO,
        //                              ticket.DueDate,
        //                              ticket.ResolvedDate
        //                          }).ToList();
        
        //        WebChartControl3.Series.Clear();
        //        int countBeforeDue = 0;
        //        int countAfterDue = 0;
        //        int countOnDue = 0;
        //        int countNoData = 0;
        //        int totalTickets = ticketData.Count;

        //        Series totalSeries = new Series($"Tickets for {year} {quarter} (Total: {totalTickets})", ViewType.Bar);

        //        foreach (var ticket in ticketData.OrderBy(t => t.Ticket_NO))
        //        {
        //            string ticketLabel = ticket.Ticket_NO.ToString();
        //            string tooltip = "⛔ No date data available";
        //            Color pointColor = Color.Gray;

        //            if (ticket.DueDate.HasValue && ticket.ResolvedDate.HasValue)
        //            {
        //                if (ticket.DueDate.Value < ticket.ResolvedDate.Value)
        //                {
        //                    tooltip = "✅ Resolved before the due date";
        //                    pointColor = Color.Green;
        //                    countBeforeDue++;

        //                }
        //                else if (ticket.DueDate.Value > ticket.ResolvedDate.Value)
        //                {
        //                    tooltip = "⚠️ Resolved after the due date";
        //                    pointColor = Color.Orange;
        //                    countAfterDue++;

        //                }
        //                else
        //                {
        //                    tooltip = "📅 Resolved on the due date";
        //                    pointColor = Color.Blue;
        //                    countOnDue++;

        //                }
        //            }

        //            else
        //            {
        //                countNoData++;
        //            }

        //            SeriesPoint point = new SeriesPoint(ticketLabel, 1)
        //            {
        //                Color = pointColor,
        //                ToolTipHint = tooltip
        //            };

        //            totalSeries.Points.Add(point);
        //        }

        //      WebChartControl3.Series.Add(totalSeries);

        //       XYDiagram diagram = WebChartControl3.Diagram as XYDiagram;
        //        if (diagram != null)
        //        {
        //            diagram.AxisX.Title.Text = "Tickets NO";
        //            diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
        //            diagram.AxisX.Label.TextPattern = "{A}";
        //            diagram.AxisX.Label.Angle = -50;
        //            diagram.AxisY.Visible = false;

        //            diagram.AxisY.Title.Text = "Number of Tickets";
        //            diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
        //            diagram.AxisY.Label.TextPattern = "{V}";
        //            diagram.AxisY.Visible = false;
        //        }

        //        WebChartControl3.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Left;
        //        WebChartControl3.Legend.AlignmentVertical = LegendAlignmentVertical.Top;
        //        WebChartControl3.Legend.Direction = LegendDirection.TopToBottom;
        //        WebChartControl3.Legend.CustomItems.Clear();

        //        WebChartControl3.Legend.CustomItems.Add(new CustomLegendItem($"🧾Total Tickets: ({totalTickets}) ") { MarkerColor = Color.Black });
        //        WebChartControl3.Legend.CustomItems.Add(new CustomLegendItem($"✅Resolved before the due date ({countBeforeDue})") { MarkerColor = Color.Green });
        //        WebChartControl3.Legend.CustomItems.Add(new CustomLegendItem($"⚠️Resolved after the due date ({countAfterDue})") { MarkerColor = Color.Orange });
        //        WebChartControl3.Legend.CustomItems.Add(new CustomLegendItem($"📅Resolved on the due date ({countOnDue})") { MarkerColor = Color.Blue });
        //        WebChartControl3.Legend.CustomItems.Add(new CustomLegendItem($"⛔No date data available ({countNoData})" ) { MarkerColor = Color.Gray });

        //        WebChartControl3.DataBind();
        //    }
        //}

        private void PopulateChartWithTicketDataDetails(int year, string quarter)
        {
            WebChartControl3.Series.Clear();

            DateTime startDate = DateTime.MinValue;
            DateTime endDate = DateTime.MinValue;

            switch (quarter)
            {
                case "Q1":
                    startDate = new DateTime(year, 1, 1);
                    endDate = new DateTime(year, 3, 31);
                    break;
                case "Q2":
                    startDate = new DateTime(year, 4, 1);
                    endDate = new DateTime(year, 6, 30);
                    break;
                case "Q3":
                    startDate = new DateTime(year, 7, 1);
                    endDate = new DateTime(year, 9, 30);
                    break;
                case "Q4":
                    startDate = new DateTime(year, 10, 1);
                    endDate = new DateTime(year, 12, 31);
                    break;
                default:
                    return;
            }

            using (var context = new HelpDesk.Db.Giza())
            {
                var ticketData = (from ticket in context.Tickets
                                  where ticket.StartDate.HasValue &&
                                        ticket.StartDate.Value >= startDate &&
                                        ticket.StartDate.Value <= endDate
                                  select new
                                  {
                                      ticket.Ticket_Id,
                                      ticket.Ticket_NO,
                                      ticket.DueDate,
                                      ticket.ResolvedDate
                                  }).ToList();

                WebChartControl3.Series.Clear();

                if (ticketData.Count == 0)
                {
                    Series emptySeries = new Series("No Tickets Data", ViewType.Bar);
                    SeriesPoint emptyPoint = new SeriesPoint("No Data", 1)
                    {
                        Color = Color.Gray,
                        ToolTipHint = "⛔ No data available"
                    };
                    emptySeries.Points.Add(emptyPoint);
                    WebChartControl3.Series.Add(emptySeries);

                    XYDiagram diagram = WebChartControl3.Diagram as XYDiagram;
                    if (diagram != null)
                    {
                        diagram.AxisX.Title.Text = "Tickets NO";
                        diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                        diagram.AxisX.Label.Angle = -50;
                        diagram.AxisY.Visible = false;
                        diagram.AxisY.Title.Text = "Number of Tickets";
                        diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                        diagram.AxisY.Visible = false;
                    }

                    WebChartControl3.Legend.CustomItems.Clear();
                    WebChartControl3.Legend.CustomItems.Add(new CustomLegendItem("⛔ No data available") { MarkerColor = Color.Gray });
                    WebChartControl3.DataBind();
                    return;
                }

                int countBeforeDue = 0;
                int countAfterDue = 0;
                int countOnDue = 0;
                int countNoData = 0;
                int totalTickets = ticketData.Count;

                Series totalSeries = new Series($"Tickets for {year} {quarter} (Total: {totalTickets})", ViewType.Bar);

                foreach (var ticket in ticketData.OrderBy(t => t.Ticket_NO))
                {
                    string ticketLabel = ticket.Ticket_NO?.ToString() ?? "N/A";
                    string tooltip = "⛔ No date data available";
                    Color pointColor = Color.Gray;

                    if (ticket.DueDate.HasValue && ticket.ResolvedDate.HasValue)
                    {
                        if (ticket.DueDate.Value > ticket.ResolvedDate.Value)
                        {
                            tooltip = "✅ Resolved before the due date";
                            pointColor = Color.Green;
                            countBeforeDue++;
                        }
                        else if (ticket.DueDate.Value < ticket.ResolvedDate.Value)
                        {
                            tooltip = "⚠️ Resolved after the due date";
                            pointColor = Color.Orange;
                            countAfterDue++;
                        }
                        else
                        {
                            tooltip = "📅 Resolved on the due date";
                            pointColor = Color.Blue;
                            countOnDue++;
                        }
                    }
                    else
                    {
                        countNoData++;
                    }

                    SeriesPoint point = new SeriesPoint(ticketLabel, 1)
                    {
                        Color = pointColor,
                        ToolTipHint = tooltip
                    };

                    totalSeries.Points.Add(point);
                }

                WebChartControl3.Series.Add(totalSeries);

                XYDiagram diagram2 = WebChartControl3.Diagram as XYDiagram;
                if (diagram2 != null)
                {
                    // إعداد محور X
                    diagram2.AxisX.Title.Text = "Tickets NO";
                    diagram2.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                    diagram2.AxisX.Label.TextPattern = "{A}";
                    diagram2.AxisX.Label.Angle = -50; 
                    diagram2.AxisX.Label.ResolveOverlappingOptions.AllowHide = false; 
                    diagram2.AxisX.Label.ResolveOverlappingOptions.AllowRotate = true; 
                    diagram2.AxisX.Label.ResolveOverlappingOptions.MinIndent = 0; 

                    // إعداد محور Y
                    diagram2.AxisY.Visible = false;
                    diagram2.AxisY.Title.Text = "Number of Tickets";
                    diagram2.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                    diagram2.AxisY.Label.TextPattern = "{V}";
                }


                WebChartControl3.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Left;
                WebChartControl3.Legend.AlignmentVertical = LegendAlignmentVertical.Top;
                WebChartControl3.Legend.Direction = LegendDirection.TopToBottom;
                WebChartControl3.Legend.CustomItems.Clear();

                WebChartControl3.Legend.CustomItems.Add(new CustomLegendItem($"🧾Total Tickets: ({totalTickets}) ") { MarkerColor = Color.Black });
                WebChartControl3.Legend.CustomItems.Add(new CustomLegendItem($"✅Resolved before the due date ({countBeforeDue})") { MarkerColor = Color.Green });
                WebChartControl3.Legend.CustomItems.Add(new CustomLegendItem($"⚠️Resolved after the due date ({countAfterDue})") { MarkerColor = Color.Orange });
                WebChartControl3.Legend.CustomItems.Add(new CustomLegendItem($"📅Resolved on the due date ({countOnDue})") { MarkerColor = Color.Blue });
                WebChartControl3.Legend.CustomItems.Add(new CustomLegendItem($"⛔No date data available ({countNoData})") { MarkerColor = Color.Gray });

                WebChartControl3.DataBind();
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
        private void PopulateChartWithTicketDataReopenTicket(int year)
        {

            using (var context = new HelpDesk.Db.Giza())
            {
                var filteredAudits = (from audit in context.TicketAudits
                                      join state in context.States on audit.StateId equals state.StateId
                                      join ticket in context.Tickets on audit.Ticket_Id equals ticket.Ticket_Id
                                      where audit.StateId == 10 &&
                                            audit.ActionType == "Update to" &&
                                            audit.AuditDate.HasValue &&
                                            audit.AuditDate.Value.Year == year 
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
            using (var context = new HelpDesk.Db.Giza())
            {
                var ticketData = (from ticket in context.Tickets
                                  join state in context.States on ticket.StateId equals state.StateId
                                  where ticket.StartDate.HasValue && ticket.StartDate.Value.Year == year
                                  group new { ticket, state } by new { ticket.StartDate.Value.Month, state.StateTxt } into groupData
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


        public void GetTotalTicketsCompleteCountRejected()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountRejected();
            lblRejectedTickets.Text = totalTickets.ToString();
        }

        public void GetTotalTicketsCompleteCountReopenTicket()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountReopenTicket();
            lblReopenTickets.Text = totalTickets.ToString();
        }

        public void GetTotalTicketsCompleteCountCreated()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalTickets = dashboardService.GetTotalTicketsCompleteCountCreated();
            lblCreatedTickets.Text = totalTickets.ToString();
        }

        //Requests

        private void LoadYearsRequests()
        {
            using (var context = new HelpDesk.Db.Giza())
            {
                var years = context.Requests
                    .Where(request => request.CreatedOn.HasValue)
                    .Select(ticket => ticket.CreatedOn.Value.Year)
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
                    YearDropDownList.SelectedValue = DateTime.Now.Year.ToString();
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

            using (var context = new HelpDesk.Db.Giza())
            {
                var requestData = (from request in context.Requests
                                   join state in context.States on request.StateId equals state.StateId
                                   where request.CreatedOn.HasValue
                                         && request.CreatedOn.Value.Year == year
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
            int totalRequests = dashboardService.GetTotalRequestsCount();
            lblTotalRequests.Text = totalRequests.ToString();
        }

        public void GetTotalRequestsCompleteCountCompleted()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountCompleted();
            lblcompletedRequests.Text = totalRequests.ToString();
        }

        public void GetTotalRequestsCompleteCountResolved()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountResolved();
            lblResolvedRequests.Text = totalRequests.ToString();
        }

        public void GetTotalRequestsCompleteCountInProgress()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountInProgress();
            lblInProgressRequests.Text = totalRequests.ToString();
        }

        public void GetTotalRequestsCompleteCountOpen()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountOpen();
            lblOpenRequests.Text = totalRequests.ToString();
        }

        public void GetTotalRequestsCompleteCountOnhold()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountOnhold();
            lblOnholdRequests.Text = totalRequests.ToString();
        }

        public void GetTotalRequestsCompleteCountDeferred()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountDeferred();
            lblDeferredRequests.Text = totalRequests.ToString();
        }

        public void GetTotalRequestsCompleteCountCanceled()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountCanceled();
            lblCanceledRequests.Text = totalRequests.ToString();
        }

        public void GetTotalRequestsCompleteCountRejected()

        {
            DashboardService dashboardService = new DashboardService(new HelpDesk.Db.Giza());
            int totalRequests = dashboardService.GetTotalRequestsCompleteCountRejected();
            lblRejectedRequests.Text = totalRequests.ToString();
        }
    }
}