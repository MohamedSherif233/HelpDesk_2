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
    public partial class KPIsUC : System.Web.UI.UserControl
    {
        private KPIsService _kpisService;
        private TicketService _ticketService;

        protected void Page_Load(object sender, EventArgs e)
        {

            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();


            _ticketService = new TicketService(context, contextGiza);
            _kpisService = new KPIsService(context, contextGiza);


            DepartmentList();
            BindKPIsData();
            LoadKPIsData();
            LoadGridKPIsDetails();
            if (!IsPostBack)
            {
                DepartmentList();
                BindKPIsData();
                LoadKPIsData();
                LoadGridKPIsDetails();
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
     

        protected void bNewKPI_Popup_Click(object sender, EventArgs e)
        {
            PopupControl.ShowOnPageLoad = true;
        }
        private void DepartmentList()
        {
            try
            {
                DepartmentLst.DataSource = _ticketService.GetDepartment();
                DepartmentLst.TextField = "DepartmentName";
                DepartmentLst.ValueField = "DepartmentID";
                DepartmentLst.DataBind();
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        private void BindKPIsData()
        {
            var kpis = _kpisService.GetKPIs();
            var comboBoxColumn = (GridViewDataComboBoxColumn)GridKPIs.Columns["KPIs"];
            comboBoxColumn.PropertiesComboBox.DataSource = kpis;
            comboBoxColumn.PropertiesComboBox.ValueField = "ID";
            comboBoxColumn.PropertiesComboBox.TextField = "KPI_Name";
            GridKPIs.DataBind();
        }
        private void BindYearsLst()
        {
            YearsLst.Items.Clear();

            for (int i = 0; i < 5; i++)
            {
                int year = DateTime.Now.Year - i;
                YearsLst.Items.Add(year.ToString(), year);
            }

        }
        private void LoadKPIsData(bool fetchNewData = false)
        {
            GridKPIs.DataSource = _kpisService.GetKPIs(fetchNewData);
            GridKPIs.DataBind();
            BindYearsLst();

        }
        protected void GridKPIs_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            try
            {
                if (DepartmentLst.SelectedItem == null || string.IsNullOrEmpty(QuarterLst.SelectedItem?.Text))
                {
                    e.Cancel = false;
                }
                Guid loggedInUserId = GetLoggedInUserId();
                int department = Convert.ToInt32(DepartmentLst.SelectedItem.Value);
                string quarter = Convert.ToString(QuarterLst.SelectedItem.Text);
                int Year = Convert.ToInt32(YearsLst.SelectedItem.Text);
                int kpiId = e.NewValues["KPI_Name"] != null ? Convert.ToInt32(e.NewValues["KPI_Name"]) : 0;
                int kpistarget = e.NewValues["KPIsTarget"] != null ? Convert.ToInt32(e.NewValues["KPIsTarget"]) : 0;
                string formulas = e.NewValues["Formulas"] != null ? Convert.ToString(e.NewValues["Formulas"]) : string.Empty;
                int weight = e.NewValues["Weight"] != null ? Convert.ToInt32(e.NewValues["Weight"]) : 0;
                string results = e.NewValues["Results"] != null ? Convert.ToString(e.NewValues["Results"]) : string.Empty;
                int achieved = e.NewValues["Achieved"] != null ? Convert.ToInt32(e.NewValues["Achieved"]) : 0;

                _kpisService.AddKPIs(department, quarter, Year, kpiId, kpistarget, formulas, weight, results, achieved, loggedInUserId);

                LoadKPIsData(false);
                GridKPIs.DataBind();

                e.Cancel = true;
                GridKPIs.CancelEdit();
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        protected void GridKPIsDetails_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            //try
            //{
            //    int validationId = Convert.ToInt32(e.Keys["ID"]);
            //    //int department = Convert.ToInt32(DepartmentLst.SelectedItem.Value);
            //    //string quarter = Convert.ToString(QuarterLst.SelectedItem.Text);
            //    //int Year = Convert.ToInt32(YearsLst.SelectedItem.Text);
            //    int kpis = _kpisService.GetKPIs(); 
            //    var comboBoxColumn = (GridViewDataComboBoxColumn)GridKPIsValidation.Columns["KPIs"]; 
            //    comboBoxColumn.PropertiesComboBox.DataSource = kpis; 
            //    comboBoxColumn.PropertiesComboBox.ValueField = "ID"; 
            //    comboBoxColumn.PropertiesComboBox.TextField = "KPI_Name"; 
            //    GridKPIsValidation.DataBind(); 

            //    int kpiId = e.NewValues["KPI_Name"] != null ? Convert.ToInt32(e.NewValues["KPI_Name"]) : 0;
            //    int kpistarget = e.NewValues["KPIsTarget"] != null ? Convert.ToInt32(e.NewValues["KPIsTarget"]) : 0;
            //    string formulas = e.NewValues["Formulas"] != null ? Convert.ToString(e.NewValues["Formulas"]) : string.Empty;
            //    int weight = e.NewValues["Weight"] != null ? Convert.ToInt32(e.NewValues["Weight"]) : 0;
            //    string results = e.NewValues["Results"] != null ? Convert.ToString(e.NewValues["Results"]) : string.Empty;
            //    int achieved = e.NewValues["Achieved"] != null ? Convert.ToInt32(e.NewValues["Achieved"]) : 0;

            //    Guid loggedInUserId = GetLoggedInUserId();

            //    _kpisService.UpdateKPIsValidation(validationId, kpis, kpistarget, formulas, weight, results, achieved);

            //    e.Cancel = true;
            //    GridKPIsValidationDetails.CancelEdit();
            //    GridKPIsValidationDetails.DataBind();
            //}
            //catch (Exception ex)
            //{
            //    //Response.Redirect("~/Errorpage.aspx");
            //    Response.Write("An error occurred: " + ex.Message);
            //}
        }
        private void LoadGridKPIsDetails()
        {
            GridKPIsDetails.DataSource = _kpisService.GetAllKPIs();
            GridKPIsDetails.DataBind();
        }
        protected void GridKPIsDetails_RowDeleting(object sender, DevExpress.Web.Data.ASPxDataDeletingEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(e.Keys["ID"]);
                KPIsService kpisService = new KPIsService(new HelpDesk.Db.Giza(), new HelpDesk.Db.Membership.Con_GIZA());

                bool isDeleted = kpisService.DeleteKPIRecord(id);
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