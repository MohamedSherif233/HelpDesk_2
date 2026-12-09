using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class IssueTypesUC : System.Web.UI.UserControl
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

                var issuetypes = IssueTypeTxt.Text;
                var description = DescriptionTxt.Text;
                var message = MessageTxt.Text;
                int days = Convert.ToInt32(DaysTxt.Value);
                int hours = Convert.ToInt32(HoursTxt.Value);
                int minutes = Convert.ToInt32(MinutesTxt.Value);


                _ticketService.AddIssueType(
                  issuetypes,
                  description,
                  message,
                  days,
                  hours,
                  minutes


               );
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
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        public void BindMainGridView()
        {
            var data = _ticketService.GetIssueTypes();
            GridView.DataSource = data.ToList();
            GridView.DataBind();
        }

        protected void GridView_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            try
            {
                int IssueTypeId = (int)e.Keys[0];

                string IssueTypeName = e.NewValues["IssueTypeName"] != null ? e.NewValues["IssueTypeName"].ToString() : string.Empty;
                string Description = e.NewValues["Description"] != null ? e.NewValues["Description"].ToString() : string.Empty;
                string Message = e.NewValues["Message"] != null ? e.NewValues["Message"].ToString() : string.Empty;
                int Days = e.NewValues["Days"] != null ? Convert.ToInt32(e.NewValues["Days"]) : 0;
                int Hours = e.NewValues["Hours"] != null ? Convert.ToInt32(e.NewValues["Hours"]) : 0;
                int Minutes = e.NewValues["Minutes"] != null ? Convert.ToInt32(e.NewValues["Minutes"]) : 0;


                _ticketService.EditIssueType(IssueTypeId, IssueTypeName, Description, Message , Days , Hours , Minutes);
                e.Cancel = true;

                BindMainGridView();
            }
            catch (Exception ex)

            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void GridView_RowDeleting(object sender, DevExpress.Web.Data.ASPxDataDeletingEventArgs e)
        {
            try
            {
                int IssueTypeId = (int)e.Keys[0];
                _ticketService.DeleteIssueType(IssueTypeId);
                BindMainGridView();
               e.Cancel = true;
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }
    }
}