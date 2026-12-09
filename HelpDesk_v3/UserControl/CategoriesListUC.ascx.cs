using HelpDesk.BL.Servises;
using System;

namespace HelpDesk_v1.UserControl
{
    public partial class CategoriesListUC : System.Web.UI.UserControl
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
            var data = _ticketService.GetCategoriesWithSubCategories();
            GridView.DataSource = data;
            GridView.DataBind();
        }

    }
}