using HelpDesk.BL.Servises;
using System;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class NewRequestUC : System.Web.UI.UserControl
    {
        private TicketService _ticketService;
        private RequestService _requestService;
        private UploadedFileService _UploadedFileService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();

            _ticketService = new TicketService(context, contextGiza);
            _requestService = new RequestService(context, contextGiza);
            _UploadedFileService = new UploadedFileService(new HelpDesk.Db.Giza());
            GridViewRequestDetails();
            GetRequestTypeList();
            GetPriorityeList();
            UpdateAllRequestState();
            UpdateRequestDetailsState();
            RequestedbyTxt.Enabled = false;

            PrintRequest.Enabled = false;

            if (Request.QueryString["ID"] != null)
            {
                Guid requestID = new Guid(Request.QueryString["ID"]);
                PopulateInputFields(requestID);
                RequestID.Text = requestID.ToString();
                GridViewRequestDetails();
                BindUploadedFiles();
                UpdateAllRequestState();
                UpdateRequestDetailsState();
                RequestedbyTxt.Enabled = false;
                RequestTypeLst.Enabled = false;
                PriorityLst.Enabled = false;
                RequestTitleTxt.Enabled = false;
                DescriptionTxt.Enabled = false;
                NotesTxt.Enabled = false;
                bSave.Enabled = false;
                PrintRequest.Enabled = true;


            }

            RequestID.TextChanged += RequesID_TextChanged;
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



        private void GetRequestTypeList()
        {
            try
            {
                RequestTypeLst.DataSource = _requestService.GetRequestType();
                RequestTypeLst.TextField = "RequestTypeName";
                RequestTypeLst.ValueField = "RequestTypeId";
                RequestTypeLst.DataBind();
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        private void GetPriorityeList()
        {
            try
            {
                PriorityLst.DataSource = _requestService.GetPriority();
                PriorityLst.TextField = "PriorityTxt";
                PriorityLst.ValueField = "PriorityId";
                PriorityLst.DataBind();
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        private void PopulateInputFields(Guid id)
        {
            try
            {
                var RequestData = _requestService.GetRequestDataByID(id);
                RequestNOTxt.Text = RequestData.RequestNO;
                RequestTypeLst.Text = RequestData.RequestTypeName;
                PriorityLst.Text = RequestData.PriorityTxt;
                RequestTitleTxt.Text = RequestData.RequestTitle;
                DescriptionTxt.Text = RequestData.Description;
                NotesTxt.Text = RequestData.Notes;
                StateTxt.Text = RequestData.StateTxt;
                CreatedbyTxt.Text = RequestData.Createdby;
                DateTime createdOnDate = DateTime.Parse(RequestData.CreatedOn.ToString());
                CreatedOnTxt.Text = createdOnDate.ToString("dd/MM/yyyy hh:mm:ss tt");
                RequestedbyTxt.Text = RequestData.Requestedby;

                UpdateStatesBasedOnRequest(id);
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void bSave_Click(object sender, EventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();

                var requestNO = RequestNOTxt.Text = _requestService.GenerateNextRequestNO();

                int requesttypelst = Convert.ToInt32(RequestTypeLst.SelectedItem.Value);
                int prioritylst = Convert.ToInt32(PriorityLst.SelectedItem.Value);
                Guid requestedby = loggedInUserId;

                Guid newID = _requestService.AddRequest(
                     requestNO,
                     requesttypelst,
                     prioritylst,
                     RequestTitleTxt.Text,
                     DescriptionTxt.Text,
                     NotesTxt.Text,
                     requestedby,
                     loggedInUserId
                 );

                if (FileUpload.HasFiles)
                {
                    var errorMessages = _UploadedFileService.RequestUploadedFiles(FileUpload.PostedFiles, newID, loggedInUserId);

                    if (errorMessages.Count > 0)
                    {
                        string errorMessage = string.Join("<br>", errorMessages);
                        ErrorLabel.Text = errorMessage;
                    }
                    else
                    {
                        SuccessLabel.Text = "Files uploaded successfully!";
                    }
                }

                string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);

                string redirectUrl = $"{currentPage}?ID={newID}";

                string script = $@"
                    <script>
                        Swal.fire({{
                            title: 'Success!',
                            text: 'Data Was Saved Successfully.',
                            icon: 'success',
                            showConfirmButton: true,
                            timer: 2000
                        }}).then(function() {{
                            window.location.href = '{redirectUrl}';
                        }});
                    </script>
                ";

                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
            }
            catch (Exception ex)
            {
                ///Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void bUpload_Click(object sender, EventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                if (string.IsNullOrWhiteSpace(RequestID.Text))
                {
                    ErrorLabel.Text = "Please enter the request details first.";
                    ErrorLabel.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                Guid newID = Guid.Parse(RequestID.Text);

                if (FileUpload.HasFiles)
                {
                    var errorMessages = _UploadedFileService.RequestUploadedFiles(FileUpload.PostedFiles, newID, loggedInUserId);

                    if (errorMessages.Count > 0)
                    {
                        string errorMessage = string.Join("<br>", errorMessages);
                        ErrorLabel.Text = errorMessage;
                    }
                    else
                    {
                        SuccessLabel.Text = "Files uploaded successfully!";
                        SuccessLabel.ForeColor = System.Drawing.Color.Green;
                    }
                }

                string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);

                string redirectUrl = $"{currentPage}?ID={newID}";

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
                BindUploadedFiles();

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


        private void UpdateStatesBasedOnRequest(Guid id)
        {
            try
            {
                var RequestData = _requestService.GetRequestDataByID(id);

                

                switch (RequestData.StateId)
                {
                    //Reject
                    case 8:
                        GridRequestDetails.Enabled = false;
                

                        break;

                    //Cancel
                    case 7:
                        GridRequestDetails.Enabled = false;
                   
                        break;

                    //Complete
                    case 2:
                        GridRequestDetails.Enabled = false;
                     
                        break;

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