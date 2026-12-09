using DevExpress.Web;
using HelpDesk.BL.Servises;
using System;

namespace HelpDesk_v1.UserControl
{
    public partial class SelectTicketCategoryUC : System.Web.UI.UserControl
    {
        private TicketService _ticketService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();
            _ticketService = new TicketService(context, contextGiza);
            GetCategoriesWithSubCategories();
        }

        private void GetCategoriesWithSubCategories()
        {
            PopupControl1.ShowOnPageLoad = true;
            var data = _ticketService.GetCategoriesWithSubCategories();
            GridView.DataSource = data;
            GridView.DataBind();
        }


        protected void GridView_HtmlDataCellPrepared(object sender, ASPxGridViewTableDataCellEventArgs e)
        {
            if (e.DataColumn.FieldName == "SubCategoryName")
            {
                var subCategoryId = e.GetValue("SubCategoryId")?.ToString();
                var subCategoryName = e.GetValue("SubCategoryName")?.ToString();
                var categoryId = e.GetValue("CategoryId")?.ToString();
                var categoryName = e.GetValue("CategoryName")?.ToString();

                string navigateUrl = $"CreateNewTicket.aspx?SubCategoryId={subCategoryId}&SubCategoryName={subCategoryName}&CategoryId={categoryId}&CategoryName={categoryName}";

                e.Cell.Attributes["onclick"] = $"location.href='{navigateUrl}'";
                e.Cell.Style["cursor"] = "pointer";
            }
        }
    }
}