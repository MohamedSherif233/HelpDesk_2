using DevExpress.Web;
using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class PriorityUC : System.Web.UI.UserControl
    {
        private TicketService _ticketService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();
            _ticketService = new TicketService(context, contextGiza);

            BindMainGridView();
           BindIssueTypeDropDown();

            if (!IsPostBack)
            {
              BindMainGridView();
               BindIssueTypeDropDown();

            }

        }

        protected void bSave_Click(object sender, EventArgs e)
        {
            try
            {

                var Priority = PriorityTxt.Text;
             


                _ticketService.AddPriority(
                  Priority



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
            var data = _ticketService.GetPriority();
            GridView.DataSource = data.ToList();
            GridView.DataBind();
            BindIssueTypeDropDown();

        }

        private void BindIssueTypeDropDown()
        {
            var issueTypes = _ticketService.GetIssueTypes();
            var comboBoxColumn = GridView.Columns["IssueTypeId"] as GridViewDataComboBoxColumn;

            if (comboBoxColumn != null)
            {
                comboBoxColumn.PropertiesComboBox.DataSource = issueTypes;
                comboBoxColumn.PropertiesComboBox.TextField = "IssueTypeName";
                comboBoxColumn.PropertiesComboBox.ValueField = "IssueTypeId";
                comboBoxColumn.PropertiesComboBox.ValueType = typeof(int);
            }
        }
        protected void GridView_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            try
            {
                int PriorityId = (int)e.Keys[0];
                string Priority = e.NewValues["PriorityTxt"] != null ? e.NewValues["PriorityTxt"].ToString() : string.Empty;
                int issueTypeId = e.NewValues["IssueTypeId"] != null ? Convert.ToInt32(e.NewValues["IssueTypeId"]) : 0;
                _ticketService.EditPriortiy(PriorityId ,Priority, issueTypeId);
                e.Cancel = true;
                BindIssueTypeDropDown();

                BindMainGridView();
            }
            catch (Exception ex)

            {
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void GridView_RowDeleting(object sender, DevExpress.Web.Data.ASPxDataDeletingEventArgs e)
        {
            try
            {
                int PriorityId = (int)e.Keys[0];
                _ticketService.DeletePriortiy(PriorityId);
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