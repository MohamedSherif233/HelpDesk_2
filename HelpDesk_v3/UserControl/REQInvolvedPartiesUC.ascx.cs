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
    public partial class REQInvolvedPartiesUC : System.Web.UI.UserControl
    {
        private RequestService _requestService;
        private UploadedFileService _UploadedFileService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();

            _requestService = new RequestService(context, contextGiza);
            _UploadedFileService = new UploadedFileService(new HelpDesk.Db.Giza());
            UpdateAllRequestState();
            UpdateRequestDetailsState();
            BindMainGridView();
            if (!IsPostBack)
            {
            }
        }

        public void UpdateRequestDetailsState()
        {
            try
            {
                _requestService.UpdateRequestDetailsState();
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        public void UpdateAllRequestState()
        {
            try
            {
                _requestService.UpdateAllRequestsState();
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        public void BindMainGridView()
        {
            try
            {
                var data = _requestService.GetRequestsInvolvedPartiesbyuserid();

                grid.DataSource = data.ToList();

                grid.DataBind();
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void grid_DetailRowExpandedChanged1(object sender, ASPxGridViewDetailRowEventArgs e)
        {
            try
            {
                if (e.Expanded)
                {
                    var grid = sender as ASPxGridView;
                    var requestID = (Guid)grid.GetRowValues(e.VisibleIndex, "Request_ID");
                    var RequestDetails = _requestService.GetRequestDetailsByRequestID(requestID);
                    var requestDetailGridView = grid.FindDetailRowTemplateControl(e.VisibleIndex, "RequestDetailGridView") as ASPxGridView;
                    requestDetailGridView.DataSource = RequestDetails.ToList();
                    requestDetailGridView.DataBind();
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