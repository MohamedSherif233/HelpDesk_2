using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class HolidaysUC : System.Web.UI.UserControl
    {
        private TicketService _ticketService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();
            _ticketService = new TicketService(context, contextGiza);

            BindMainGridView();

            if (!IsPostBack)
            {
                BindMainGridView();
            }

        }

        protected void bSave_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime holidaydate;
                if (DateTime.TryParse(HolidayDate.Date.ToString(), out holidaydate))
                {
                    var holidayName = HolidayNameTxt.Text;
                    _ticketService.AddHolidays(holidaydate, holidayName);

                    string script = $@"
                <script>
                    Swal.fire({{
                        title: 'Success!',
                        text: 'Data Was Saved Successfully.',
                        icon: 'success',
                        showConfirmButton: true,
                        timer: 2000
                    }})
                </script>
            ";

                    Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
                    BindMainGridView();
                }
                else
                {
                    Response.Write("An error occurred: Invalid date format.");
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(
                    this,
                    this.GetType(),
                    "alert",
                    "alert('Holiday Date already exists');",
                    true
                );
            }


        }


        public void BindMainGridView()
        {
            var data = _ticketService.GetHolidays();
            GridView.DataSource = data.ToList();
            GridView.DataBind();
        }


        protected void GridView_RowDeleting(object sender, DevExpress.Web.Data.ASPxDataDeletingEventArgs e)
        {
            try
            {
                DateTime HolidayDate = (DateTime)e.Keys[0];
                _ticketService.DeleteHoliday(HolidayDate);
                BindMainGridView();
                e.Cancel = true;
            }
            catch (Exception ex)
            {
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        protected void bNew_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.Url.AbsolutePath);
        }
    }
}