using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class WHBTR_ReportUC : System.Web.UI.UserControl
    {
        private ReportService _reportService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();

            _reportService = new ReportService(context, contextGiza);

            if (!IsPostBack)
            {
                GetYearsList();
            }
            else
            {
                if (YearsLst.SelectedItem != null)
                {
                    int selectedYear = int.TryParse(YearsLst.SelectedItem.Value.ToString(), out int year) ? year : 0;
                    if (selectedYear != 0)
                    {
                        BindDataByYear();
                    }
                }
            }
        }

        private void GetYearsList()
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

        protected void bGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                int selectedYear = int.TryParse(YearsLst.SelectedItem.Value.ToString(), out int year) ? year : 0;
                if (selectedYear != 0)
                {
                    var reportData = _reportService.GetWorkHourBasedTicketResolutionReport(selectedYear);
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
                        }});
               </script>";

                    Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);

                    BindDataByYear();
                }
                else
                {
                    Response.Write("<script>alert('Please select both Year and Quarter.');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        private void BindDataByYear()
        {
            try
            {
                int selectedYear = int.TryParse(YearsLst.SelectedItem.Value.ToString(), out int year) ? year : 0;

                if (selectedYear != 0)
                {
                    var reportData = _reportService.GetWorkHourBasedTicketResolutionReport(selectedYear);

                    GridView.DataSource = reportData;
                    GridView.DataBind();
                }
                else
                {
                    Response.Write("<script>alert('Please select a year.');</script>");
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

