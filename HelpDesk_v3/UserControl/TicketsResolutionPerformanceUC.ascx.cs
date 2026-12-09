using HelpDesk.BL.Servises;
using System;
using System.Web.UI;

namespace HelpDesk_v1.UserControl
{
    public partial class TicketsResolutionPerformanceUC : System.Web.UI.UserControl
    {
        private ReportService _reportService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();

            _reportService = new ReportService(context, contextGiza);
            YearsList();
            BindDataByYearAndQuarter();
            GridView.SummaryDisplayText += GridView_SummaryDisplayText;
            if (!IsPostBack)
            {
                BindDataByYearAndQuarter();
                GridView.SummaryDisplayText += GridView_SummaryDisplayText;
            }
        }

        private void YearsList()
        {
            try
            {
                var years = _reportService.GetUniqueYears();
                YearsLst.DataSource = years;
                YearsLst.TextField = "Year";
                YearsLst.ValueField = "Year";

                YearsLst.DataBind();
            }
            catch (Exception ex)
            {
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        private void BindQuarterList(int selectedYear)
        {
            try
            {
                var quarters = _reportService.GetUniqueQuartersByYear(selectedYear);
                QuartersLst.DataSource = quarters;
                QuartersLst.TextField = "Quarter";
                QuartersLst.ValueField = "Quarter";
                QuartersLst.DataBind();
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void YearsLst_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(YearsLst.SelectedItem?.Value?.ToString(), out int selectedYear))
            {
                BindQuarterList(selectedYear);
            }
            else
            {
                QuartersLst.DataSource = null;
                QuartersLst.DataBind();
            }
        }

        private void BindDataByYearAndQuarter()
        {
            try
            {
                if (YearsLst.SelectedItem != null && QuartersLst.SelectedItem != null)
                {
                    if (int.TryParse(YearsLst.SelectedItem.Value.ToString(), out int selectedYear))
                    {
                        string selectedQuarter = QuartersLst.SelectedItem.Value.ToString();

                        var data = _reportService.GetDataByYearAndQuarter(selectedYear, selectedQuarter);
                        GridView.DataSource = data;
                        GridView.DataBind();
                        GridView.SummaryDisplayText += GridView_SummaryDisplayText;
                        var percentage = CalculatePercentageSummary();
                        CompletionPercentageTxt.Text = $"{percentage:00.00} ";
                    }
                }

               
                else
                {
                    // Response.Write("Please select a year and quarter.");
                }
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        protected void GridView_PageIndexChanged(object sender, EventArgs e)
        {
            BindDataByYearAndQuarter();
            GridView.SummaryDisplayText += GridView_SummaryDisplayText;
        }
        protected void GridView_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "CompletionPercentage")
            {
                decimal solvingDays = e.GetListSourceFieldValue("Solving_Days") != null ? Convert.ToDecimal(e.GetListSourceFieldValue("Solving_Days")) : 0;
                decimal moreThan5Days = e.GetListSourceFieldValue("More_Than_5_Days") != null ? Convert.ToDecimal(e.GetListSourceFieldValue("More_Than_5_Days")) : 0;
                decimal dueDate = e.GetListSourceFieldValue("DueDate") != null ? Convert.ToDecimal(e.GetListSourceFieldValue("More_Than_5_Days")) : 0;

                if (solvingDays == 0 && dueDate == 0)
                {
                    e.Value = 0;
                }
                else
                {
                    if (moreThan5Days > 0)
                    {
                        e.Value = 100 - ((solvingDays / (solvingDays + moreThan5Days)) * 100);

                    }
                    else
                    {
                        e.Value = 100;
                    }
                }
            }
        }

        private string CalculatePercentageSummary()
        {
            int solvingDays = GridView.GetTotalSummaryValue(GridView.TotalSummary["Solving_Days"]) != null
                ? Convert.ToInt32(GridView.GetTotalSummaryValue(GridView.TotalSummary["Solving_Days"]))
                : 0;

            int moreThan5Days = GridView.GetTotalSummaryValue(GridView.TotalSummary["More_Than_5_Days"]) != null
                ? Convert.ToInt32(GridView.GetTotalSummaryValue(GridView.TotalSummary["More_Than_5_Days"]))
                : 0;

            if (solvingDays > 0)
            {
                double percentage = 100 - ((double)moreThan5Days / solvingDays * 100);
                return $"Completion Percentage : {Math.Round(percentage, 2)} %";
            }

            return "Completion Percentage : 0%";
        }

        protected void GridView_SummaryDisplayText(object sender, DevExpress.Web.ASPxGridViewSummaryDisplayTextEventArgs e)
        {
            if (e.Item.FieldName == "CompletionPercentage")
            {
                var percentage = CalculatePercentageSummary();
                e.Text = $"{percentage:00.00} ";

                CompletionPercentageTxt.Text = $"{percentage:00.00} ";
            }
        }

        protected void GridView_HtmlDataCellPrepared(object sender, DevExpress.Web.ASPxGridViewTableDataCellEventArgs e)
        {
            if (e.DataColumn.FieldName == "CompletionPercentage")
            {
                if (e.CellValue != null && decimal.TryParse(e.CellValue.ToString(), out decimal percentage))
                {
                    if (percentage < 100)
                    {
                        e.Cell.BackColor = System.Drawing.Color.Orange;
                    }
                    if (percentage == 0)
                    {
                        e.Cell.BackColor = System.Drawing.Color.Silver;
                    }
                    if (percentage == 100)
                    {
                        e.Cell.BackColor = System.Drawing.Color.LightGreen;
                    }
                }
            }
        }

        protected void bGenerateReportPopup_Click(object sender, EventArgs e)
        {
            PopupControl1.ShowOnPageLoad = true;
        }

        protected void bGenerateReportCancelPopup_Click(object sender, EventArgs e)
        {
            PopupControl1.ShowOnPageLoad = false;
        }

        protected void bGenerateReport_Click(object sender, EventArgs e)
        {
            PopupControl1.ShowOnPageLoad = false;
            try
            {
                int selectedYear = int.TryParse(YearsLst.SelectedItem.Value.ToString(), out int year) ? year : 0;
                string selectedQuarter = QuartersLst.SelectedItem.Value.ToString();
                if (selectedYear != 0 && !string.IsNullOrEmpty(selectedQuarter))
                {
                    _reportService.UpdateTicketsResolutionPerformance(selectedYear, selectedQuarter);
                    string script = $@"
                                <script>
                                 Swal.fire({{
                                        title: 'Data has been Generated Successfully',
                                  showClass: {{
                                      popup: 'animate__animated animate__fadeInUp animate__faster'
                                   }},
                                  hideClass: {{
                                       popup: 'animate__animated animate__fadeOutDown animate__faster'
                                    }},
                                 showConfirmButton: true,
                                  timer: 1000
                                  }}).then(function() {{
                                 }});
                               </script>
                             ";

                    Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
          
                    BindDataByYearAndQuarter();
                    GridView.SummaryDisplayText += GridView_SummaryDisplayText;
                }

                else
                {
                    Response.Write("<script>alert('Please select both Year and Quarter.');</script>");
                }
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }
    }
}