using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1
{
    public partial class PrintRequest : System.Web.UI.Page
    {

        private RequestService _requestService;
        private UploadedFileService _UploadedFileService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();
            _requestService = new RequestService(context, contextGiza);
            _UploadedFileService = new UploadedFileService(new HelpDesk.Db.Giza());

            GridViewRequestDetails();
            GridRequestDetails.Enabled = false;
            UpdateAllRequestState();
            UpdateRequestDetailsState();
            UsersList();
           // InvolvedPartiesLoadData();
            if (!IsPostBack)
            {
                if (Request.QueryString["ID"] != null)
                {
                    Guid requestID = new Guid(Request.QueryString["ID"]);
                    PopulateInputFields(requestID);
                    RequestID.Text = requestID.ToString();
                    GridViewRequestDetails();
                    UsersList();
                    InvolvedPartiesLoadData();
                    BindUploadedFiles();
                    UpdateAllRequestState();
                    UpdateRequestDetailsState();
                    GridRequestDetails.Enabled = false;


                }
                RequestID.TextChanged += RequesID_TextChanged;
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "PrintAndBack",
                    @"
        window.onafterprint = function () {
            window.history.back();
        };
        window.print();
    ",
                    true
                );
            }
        }

        protected void PrintRequest_Click(object sender, EventArgs e)
        {
            Response.Redirect("PrintRequest.aspx?id=" + RequestID.Text);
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

      

        private void PopulateInputFields(Guid id)
        {
            try
            {
                var RequestData = _requestService.GetRequestDataByID(id);
                RequestNOTxt.Text = RequestData.RequestNO;
                RequestType.Text = RequestData.RequestTypeName;
                RequestTitle.Text = RequestData.RequestTitle;
                LitDescription.Text = RequestData.Description;
                LitNotes.Text = RequestData.Notes;
                StateTxt.Text = RequestData.StateTxt;
                CreatedbyTxt.Text = RequestData.Createdby;
                Priority.Text = RequestData.PriorityTxt;

                DateTime createdOnnDate;
                if (DateTime.TryParse(RequestData.CreatedOn.ToString(), out createdOnnDate))
                {
                    CreatedOnTxt.Value = createdOnnDate.ToString("dd/MM/yyyy hh:mm:ss tt");
                }
                else
                {
                    CreatedOnTxt.Value = "N/A";
                }

                ModifyByTxt.Text = RequestData.Modifyby;
                //  ModifyOnTxt.Value = RequestData.ModifyOn;

                DateTime modifyOnDate;
                if (DateTime.TryParse(RequestData.ModifyOn.ToString(), out modifyOnDate))
                {
                    ModifyOnTxt.Value = modifyOnDate.ToString("dd/MM/yyyy hh:mm:ss tt");
                }
                else
                {
                    ModifyOnTxt.Value = "N/A";
                }
                ApprovedbyTxt.Text = RequestData.Approvedby;

                DateTime approvedOnDate;
                if (DateTime.TryParse(RequestData.ApprovedOn.ToString(), out approvedOnDate))
                {
                    ApprovedOnTxt.Value = approvedOnDate.ToString("dd/MM/yyyy hh:mm:ss tt");
                }
                else
                {
                    ApprovedOnTxt.Value = "N/A";
                }

                RejectedbyTxt.Text = RequestData.Rejectedby;

                DateTime rejectedOnDate;
                if (DateTime.TryParse(RequestData.RejectedOn.ToString(), out rejectedOnDate))
                {
                    RejectedOnTxt.Value = rejectedOnDate.ToString("dd/MM/yyyy hh:mm:ss tt");
                }
                else
                {
                    RejectedOnTxt.Value = "N/A";
                }
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }


        private void BindUploadedFiles()
        {
            try
            {
                using (var context = new HelpDesk.Db.Giza())
                {
                    Guid? bifidValue = null;
                    if (Guid.TryParse(RequestID.Text, out Guid parsedBIFID))
                    {
                        bifidValue = parsedBIFID;
                    }

                    var uploadedFiles = context.UploadedFiles
                        .Where(file => file.Request_ID == bifidValue)
                        .ToList();

                    GridViewFiles.DataSource = uploadedFiles;
                    GridViewFiles.DataBind();
                }
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        public void GridViewRequestDetails()
        {
            try
            {
                Guid requestDetailsID;
                if (Guid.TryParse(RequestID.Text, out requestDetailsID))
                {
                    var data = _requestService.GetRequestDetails()
                                           .Where(item => item.Request_ID == requestDetailsID)
                                           .ToList();
                    GridRequestDetails.DataSource = data;

                    GridRequestDetails.DataBind();
                }
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        private void RequesID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRequestDetails();
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void GridRequestDetails_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                Guid requestID = Guid.Parse(RequestID.Text);
                string Description = e.NewValues["Description"] != null ? e.NewValues["Description"].ToString() : string.Empty;
                string Note = e.NewValues["Note"] != null ? e.NewValues["Note"].ToString() : string.Empty;

                bool IsDone = false;

                if (e.NewValues["IsDone"] != null)
                {
                    bool.TryParse(e.NewValues["IsDone"].ToString(), out IsDone);
                }
                _requestService.AddRequestDetails(requestID, Description, Note, IsDone, loggedInUserId);

                GridViewRequestDetails();
                e.Cancel = true;
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void GridRequestDetails_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                Guid Request_ID = (Guid)e.Keys[0];

                string Description = e.NewValues["Description"] != null ? e.NewValues["Description"].ToString() : string.Empty;
                string Note = e.NewValues["Note"] != null ? e.NewValues["Note"].ToString() : string.Empty;

                bool IsDone = false;
                if (e.NewValues["IsDone"] != null)
                {
                    bool.TryParse(e.NewValues["IsDone"].ToString(), out IsDone);
                }

                _requestService.EditRequestDetails(Request_ID, Description, Note, IsDone, loggedInUserId);
                e.Cancel = true;
                GridViewRequestDetails();
            }
            catch (Exception ex)

            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void GridRequestDetails_RowDeleting(object sender, DevExpress.Web.Data.ASPxDataDeletingEventArgs e)
        {
            try
            {
                Guid RequestDetail_ID = (Guid)e.Keys[0];
                _requestService.DeleteRequestDetails(RequestDetail_ID);
                GridViewRequestDetails();
                e.Cancel = true;
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }



        private void UsersList()
        {
            try
            {
                InvolvedPartiesLst.DataSource = _requestService.GetUsers();
                InvolvedPartiesLst.TextField = "FullName";
                InvolvedPartiesLst.ValueField = "UserId";
                InvolvedPartiesLst.DataBind();
            }
            catch (Exception ex)
            {
                //Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        protected void InvolvedPartiesLoadData()
        {
            if (string.IsNullOrEmpty(RequestID.Text))
            {
                InvolvedPartieschecK.Text = "Error: Request ID is missing.";
                return;
            }

            Guid requestId;
            if (!Guid.TryParse(RequestID.Text, out requestId))
            {
                InvolvedPartieschecK.Text = "Invalid Request ID format.";
                return;
            }

            var involvedUsers = _requestService.GetInvolvedPartiesByRequestId(requestId);

            if (involvedUsers.Any())
            {
                InvolvedPartiesLst.Value = string.Join(",", involvedUsers);
            }
            else
            {
                InvolvedPartiesLst.Value = "";
            }
        }














    }
}