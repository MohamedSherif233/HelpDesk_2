using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class TicketsDraftUC : System.Web.UI.UserControl
    {
        private TicketService _ticketService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();
            _ticketService = new TicketService(context, contextGiza);
            if (!IsPostBack)
            {
                BindMainGridView();

            }
            BindMainGridView();
        }
        public void BindMainGridView()
        {
            var data = _ticketService.GetDraftTicketsListbyuserid();
            GridView.DataSource = data.ToList();
            GridView.DataBind();
        }

    }
}
