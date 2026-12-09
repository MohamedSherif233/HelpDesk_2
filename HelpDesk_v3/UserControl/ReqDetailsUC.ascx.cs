using HelpDesk.BL.Servises;
using HelpDesk.Db;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace HelpDesk_v1.UserControl
{
    public partial class ReqDetailsUC : System.Web.UI.UserControl
    {

        private RequestService _requestService;
        private UploadedFileService _UploadedFileService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();
            _requestService = new RequestService(context, contextGiza);
            _UploadedFileService = new UploadedFileService(new HelpDesk.Db.Giza());
            RequestedList();
            UsersList();
            BindListBox();
            BindComboBox();
            StateList();
            GridViewRequestDetails();
            GetRequestTypeList();
            GetPriorityeList();
            UpdateAllRequestState();
            UpdateRequestDetailsState();
            if (!IsPostBack)
            {
                LoadRequestRating();
                if (Request.QueryString["ID"] != null)
                {
                    Guid requestID = new Guid(Request.QueryString["ID"]);
                    PopulateInputFields(requestID);
                    TxtRequestID.Text = requestID.ToString();
                    GridViewRequestDetails();
                    StateList();
                    BindUploadedFiles();
                    UpdateAllRequestState();
                    UpdateRequestDetailsState();
                    LoadRequestRating();
                    BindComboBox();
                    BindListBox();
                    UsersList();
                    RequestedList();
                    InvolvedPartiesLoadData();
                    UpdateButtonStatesBasedOnRequest(requestID);
                    UpdateButtonApproval(requestID);


                }
                TxtRequestID.TextChanged += RequesID_TextChanged;
            }
        }

        protected void PrintRequest_Click(object sender, EventArgs e)
        {
            Response.Redirect("PrintRequest.aspx?id=" + TxtRequestID.Text);
        }
        public void UpdateRequestDetailsState()
        {
            try
            {
                _requestService.UpdateRequestDetailsState();
            }
            catch (Exception ex)
            {
               // Response.Redirect("~/Errorpage.aspx");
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
              //  Response.Redirect("~/Errorpage.aspx");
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
              //  Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Guid.TryParse(TxtRequestID.Text, out Guid request_ID))
                {
                    InvolvedPartieschecK.Text = "Error: Request ID is missing.";
                    return;
                }

                //if (InvolvedPartiesLst.Value == null || string.IsNullOrEmpty(InvolvedPartiesLst.Value.ToString()))
                //{
                //    InvolvedPartieschecK.Text = "Please select at least one user.";
                //    return;
                //}

                List<Guid> selectedUsers = InvolvedPartiesLst.Value
                    .ToString()
                    .Split(',')
                    .Select(value => Guid.TryParse(value, out Guid userId) ? userId : Guid.Empty)
                    .Where(userId => userId != Guid.Empty)
                    .ToList();

                //if (!selectedUsers.Any())
                //{
                //    InvolvedPartieschecK.Text = "Invalid user selection.";
                //    return;
                //}

                Guid loggedInUserId = GetLoggedInUserId();

                _requestService.SaveInvolvedParties(request_ID, loggedInUserId, selectedUsers);

                InvolvedPartieschecK.Text = "Saved successfully!";
            }
            catch (Exception ex)
            {
                var innerException = ex;
                while (innerException.InnerException != null)
                {
                    innerException = innerException.InnerException;
                }

                InvolvedPartieschecK.Text = "Error saving involved parties: " + innerException.Message;
            }
        }

        protected void InvolvedPartiesLst_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (!Guid.TryParse(TxtRequestID.Text, out Guid request_ID))
                    return;

                Guid loggedInUserId = GetLoggedInUserId();

                var oldValues = ViewState["OldTokens"] != null
                    ? ViewState["OldTokens"].ToString().Split(',').Where(x => !string.IsNullOrEmpty(x)).ToList()
                    : new List<string>();

                var newValues = InvolvedPartiesLst.Value != null
                    ? InvolvedPartiesLst.Value.ToString().Split(',').Where(x => !string.IsNullOrEmpty(x)).ToList()
                    : new List<string>();

                var removedValues = oldValues.Except(newValues).ToList();

                foreach (var val in removedValues)
                {
                    if (Guid.TryParse(val, out Guid userIdToRemove))
                    {
                        _requestService.RemoveInvolvedParty(request_ID, userIdToRemove);
                    }
                }

                ViewState["OldTokens"] = InvolvedPartiesLst.Value != null ? InvolvedPartiesLst.Value.ToString() : "";
            }
            catch (Exception ex)
            {
                InvolvedPartieschecK.Text = "Error: " + ex.Message;
            }
        }

        protected void InvolvedPartiesLoadData()
        {
            if (string.IsNullOrEmpty(TxtRequestID.Text))
            {
                InvolvedPartieschecK.Text = "Error: Request ID is missing.";
                return;
            }

            Guid requestId;
            if (!Guid.TryParse(TxtRequestID.Text, out requestId))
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
               // Response.Redirect("~/Errorpage.aspx");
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
              //  Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        private void StateList()
        {
            StateLst.DataSource = _requestService.GetState();
            StateLst.TextField = "StateTxt";
            StateLst.ValueField = "Stateid";
            StateLst.DataBind();
        }

        private void RequestedList()
        {
            try
            {
                RequestedbyLst.DataSource = _requestService.GetUsers();
                RequestedbyLst.TextField = "FullName";
                RequestedbyLst.ValueField = "UserId";
                RequestedbyLst.DataBind();
            }
            catch (Exception ex)
            {
              //  Response.Redirect("~/Errorpage.aspx");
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
                StateLst.Text = RequestData.StateTxt;
                CreatedbyTxt.Text = RequestData.Createdby;
                RequestedbyLst.Text = RequestData.Requestedby;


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
                LoadRequestRating();
                UpdateButtonStatesBasedOnRequest(id);
                UpdateButtonApproval(id);


            }
            catch (Exception ex)
            {
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void bUpload_Click(object sender, EventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                if (string.IsNullOrWhiteSpace(TxtRequestID.Text))
                {
                    ErrorLabel.Text = "Please enter the request details first.";
                    ErrorLabel.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                Guid newID = Guid.Parse(TxtRequestID.Text);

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
              //  Response.Redirect("~/Errorpage.aspx");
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
                    if (Guid.TryParse(TxtRequestID.Text, out Guid parsedBIFID))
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
              //  Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        public void GridViewRequestDetails()
        {
            try
            {
                Guid requestDetailsID;
                if (Guid.TryParse(TxtRequestID.Text, out requestDetailsID))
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
               // Response.Redirect("~/Errorpage.aspx");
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
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void GridRequestDetails_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                Guid requestID = Guid.Parse(TxtRequestID.Text);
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
               // Response.Redirect("~/Errorpage.aspx");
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
              //  Response.Redirect("~/Errorpage.aspx");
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
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }


        protected void bRequestComplete_Click(object sender, EventArgs e)
        {
            try
            {
                PopupControl2.ShowOnPageLoad = false;
                Guid loggedInUserId = GetLoggedInUserId();
                Guid request_ID = new Guid(TxtRequestID.Text);
                _requestService.UpdateRequestToComplete(request_ID, loggedInUserId);
                string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);
                string redirectUrl = $"{currentPage}?ID={request_ID}";
                string script = $@"
            <script>
                Swal.fire({{
                    title: 'Success!',
                    text: ' Request Complete .',
                    icon: 'success',
                    showConfirmButton: true,
                    timer: 2000
                }})
            </script>
        ";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);

                PopulateInputFields(request_ID);
            }
            catch (Exception ex)
            {
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void bRequestcancel_Click(object sender, EventArgs e)
        {
            try
            {
                PopupControl1.ShowOnPageLoad = false;
                Guid loggedInUserId = GetLoggedInUserId();
                Guid request_ID = new Guid(TxtRequestID.Text);
                _requestService.UpdateRequestToCancel(request_ID, loggedInUserId);
                string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);
                string redirectUrl = $"{currentPage}?ID={request_ID}";
                string script = $@"
                    <script>
                        Swal.fire({{
                            title: 'Success!',
                            text: 'Request Canceled .',
                            icon: 'warning',
                            showConfirmButton: true,
                            timer: 2000
                        }})
                    </script>
                ";

                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);

                PopulateInputFields(request_ID);

            }
            catch (Exception ex)
            {
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }



        protected void bRequestCancelPopup_Click(object sender, EventArgs e)
        {
            PopupControl1.ShowOnPageLoad = true;
        }

        protected void bRequestCanceledCancelPopup_Click(object sender, EventArgs e)
        {
            PopupControl1.ShowOnPageLoad = false;
        }

        protected void bRequestCompletePopup_Click(object sender, EventArgs e)
        {
            PopupControl2.ShowOnPageLoad = true;
        }

        protected void bRequestCompleteCancelPopup_Click(object sender, EventArgs e)
        {
            PopupControl2.ShowOnPageLoad = false;
        }

        protected void bRequestRatingPopup_Click(object sender, EventArgs e)
        {
            PopupControl3.ShowOnPageLoad = true;
        }

        protected void bRequestRatingCancelPopup_Click(object sender, EventArgs e)
        {
            PopupControl3.ShowOnPageLoad = false;
        }

        protected void bRequestRating_Click(object sender, EventArgs e)
        {
            Guid loggedInUserId = GetLoggedInUserId();
            Guid requestId = Guid.Parse(TxtRequestID.Text);
            int ratingValue = (int)RequestRating.Value;

            _requestService.SaveOrUpdateRequestRating(requestId, ratingValue, loggedInUserId);
            PopupControl3.ShowOnPageLoad = false;

            string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);
            string redirectUrl = $"{currentPage}?ID={requestId}";
            string script = $@"
            <script>
                Swal.fire({{
                    title: 'Success!',
                    text: ' Done .',
                    icon: 'success',
                    showConfirmButton: true,
                    timer: 1000
                }})
        ";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);

            PopulateInputFields(requestId);

        }

        private void LoadRequestRating()
        {
            if (Guid.TryParse(TxtRequestID.Text, out Guid requestId))
            {
                var ratingValue = _requestService.GetRequestRatingByRequestId(requestId);

                if (ratingValue.HasValue)
                {
                    RequestRating.Value = ratingValue.Value;
                    RequestRatingView.Value = ratingValue.Value;
                }
                else
                {
                    RequestRating.Value = 0;
                    RequestRatingView.Value = 0;
                }
            }
            else
            {
                RequestRating.Value = 0;
                RequestRatingView.Value = 0;
            }
        }

        protected void bRequestApprovalPopup_Click(object sender, EventArgs e)
        {
            PopupControl.ShowOnPageLoad = true;
        }

        protected void bRequestApprovalCancelPopup_Click(object sender, EventArgs e)
        {
            PopupControl.ShowOnPageLoad = false;
        }

        protected void bRequestApproval_Click(object sender, EventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                Guid request_ID = new Guid(TxtRequestID.Text);
                _requestService.RequestApproval(request_ID, loggedInUserId);
                PopupControl.ShowOnPageLoad = false;
                string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);
                string redirectUrl = $"{currentPage}?ID={request_ID}";
                string script = $@"
            <script>
                Swal.fire({{
                    title: 'Success!',
                    text: ' Request Approved .',
                    icon: 'success',
                    showConfirmButton: true,
                    timer: 2000
                }})
            </script>
        ";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
                PopulateInputFields(request_ID);

            }
            catch (Exception ex)
            {
             //   Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        protected void bRequestRejectPopup_Click(object sender, EventArgs e)
        {
            PopupControl6.ShowOnPageLoad = true;
        }

        protected void bRejectRequestCancelPopup_Click(object sender, EventArgs e)
        {
            PopupControl6.ShowOnPageLoad = false;
        }

        protected void bRejectRequest_Click(object sender, EventArgs e)
        {
            try
            {
                PopupControl6.ShowOnPageLoad = false;
                Guid loggedInUserId = GetLoggedInUserId();
                Guid request_ID = new Guid(TxtRequestID.Text);
                int stateId = 8;
                _requestService.RejectRequest(request_ID, loggedInUserId, stateId);
                PopupControl.ShowOnPageLoad = false;
                string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);
                string redirectUrl = $"{currentPage}?ID={request_ID}";
                string script = $@"
            <script>
                Swal.fire({{
                    title: 'Success!',
                    text: ' Request Rejected .',
                    icon: 'success',
                    showConfirmButton: true,
                    timer: 2000
                }})
            </script>
        ";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);

                PopulateInputFields(request_ID);

            }
            catch (Exception ex)
            {
              //  Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        protected void bUpdateRequestPopup_Click(object sender, EventArgs e)
        {
            PopupControl5.ShowOnPageLoad = true;
        }

        protected void bUpdateRequestCancelPopup_Click(object sender, EventArgs e)
        {
            PopupControl5.ShowOnPageLoad = false;
        }


        protected void bUpdateRequest_Click(object sender, EventArgs e)
        {
            PopupControl5.ShowOnPageLoad = false;
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                Guid requestID = new Guid(TxtRequestID.Text);

                int requestType = Convert.ToInt32(RequestTypeLst.SelectedItem.Value);
                int priority = Convert.ToInt32(PriorityLst.SelectedItem.Value);
                int State = Convert.ToInt32(StateLst.SelectedItem.Value);
                string requesttitle = RequestTitleTxt.Text;
                string description = DescriptionTxt.Text;
                string Notes = NotesTxt.Text;
                Guid requestedby = new Guid(RequestedbyLst.Value.ToString());


                _requestService.UpdateRequest(requestID, requestType, priority, State, requesttitle, description, Notes, requestedby, loggedInUserId);


                string script = $@"
                                <script>
                                 Swal.fire({{
                                        title: 'Data has been modified successfully',
                                  showClass: {{
                                      popup: 'animate__animated animate__fadeInUp animate__faster'
                                   }},
                                  hideClass: {{
                                       popup: 'animate__animated animate__fadeOutDown animate__faster'
                                    }},
                                 showConfirmButton: true,
                                  timer: 1800
                                  }})
                               </script>
                             ";

                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
                PopulateInputFields(requestID);
                UpdateButtonStatesBasedOnRequest(requestID);
            }
            catch (Exception ex)
            {
              //  Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void AssignButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (AssignComboBoxLst.SelectedItem == null)
                {
                    AssignchecK.Text = "Please select user";
                    AssignchecK.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                Guid loggedInUserId = GetLoggedInUserId();
                Guid request_ID = new Guid(TxtRequestID.Text);
                Guid assign;
                if (!Guid.TryParse(AssignComboBoxLst.SelectedItem.Value.ToString(), out assign))
                {
                    throw new InvalidCastException("Value is not a valid Guid.");
                }
                Guid newID = _requestService.AssignRequest(request_ID, assign, loggedInUserId);
                if (newID == Guid.Empty)
                {
                    AssignchecK.Text = "User is already assigned to this request.";
                    AssignchecK.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    AssignchecK.Text = "Request assigned successfully.";
                    AssignchecK.ForeColor = System.Drawing.Color.Green;
                }
                BindListBox();
            }
            catch (Exception ex)
            {
              //  Response.Redirect("~/Errorpage.aspx");
                AssignchecK.Text = "An error occurred: " + ex.Message;
                AssignchecK.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void BindListBox()
        {
            Guid requestId;

            if (Guid.TryParse(TxtRequestID.Text, out requestId))
            {
                var request = _requestService.GetAssignedRequests(requestId);
                AssignToListBox.DataSource = request;
                AssignToListBox.TextField = "FullName";
                AssignToListBox.ValueField = "AssignRequestId";
                AssignToListBox.DataBind();
            }
            else
            {
               // Response.Redirect("~/Errorpage.aspx");
            }
        }

        private void BindComboBox()
        {
            AssignComboBoxLst.DataSource = _requestService.GetUsersAdmin();
            AssignComboBoxLst.TextField = "FullName";
            AssignComboBoxLst.ValueField = "UserId";
            AssignComboBoxLst.DataBind();
        }
        private void UpdateButtonStatesBasedOnRequest(Guid id)
        {
            try
            {
                var RequestData = _requestService.GetRequestDataByID(id);



                switch (RequestData.StateId)
                {
                    //Deferred
                    case 1:
                        bRequestCancelPopup.Enabled = false;
                        bRequestCompletePopup.Enabled = false;
                        bRequestApprovalPopup.Enabled = true;
                        bRequestRejectPopup.Enabled = false;
                        bAssignButton.Enabled = false;
                        InvolvedPartiesLst.Enabled = false;
                        btnSave.Enabled = false;
                        FileUpload.Enabled = false;
                        bUpload.Enabled = false;
                        MessageTxt.Enabled = false;
                        GridRequestDetails.Enabled = false;

                        break;


                    //Complete
                    case 2:
                        bRequestCompletePopup.Enabled = false;
                        bRequestCancelPopup.Enabled = false;
                        bRequestRejectPopup.Enabled = false;
                        bAssignButton.Enabled = false;
                        InvolvedPartiesLst.Enabled = false;
                        btnSave.Enabled = false;
                        FileUpload.Enabled = false;
                        bUpload.Enabled = false;
                        bRequestApprovalPopup.Enabled = true;
                        GridRequestDetails.Enabled = false;

                        MessageTxt.Text = "✅Thank you. This Request has been completed";
                        MessageTxt.CssClass = "msg-box msg-success";
                        break;

                    //Onhold
                    case 3:
                        bRequestCancelPopup.Enabled = false;
                        bRequestCompletePopup.Enabled = false;
                        bRequestApprovalPopup.Enabled = true;
                        bRequestRejectPopup.Enabled = false;
                        bAssignButton.Enabled = false;
                        InvolvedPartiesLst.Enabled = false;
                        btnSave.Enabled = false;
                        FileUpload.Enabled = false;
                        bUpload.Enabled = false;
                        GridRequestDetails.Enabled = false;

                        MessageTxt.Enabled = false;
                        break;

                    //Resolved
                    case 4:
                        bRequestCancelPopup.Enabled = false;
                        bRequestCompletePopup.Enabled = false;
                        bRequestApprovalPopup.Enabled = true;
                        bRequestRejectPopup.Enabled = false;
                        bAssignButton.Enabled = false;
                        InvolvedPartiesLst.Enabled = false;
                        btnSave.Enabled = false;
                        FileUpload.Enabled = false;
                        bUpload.Enabled = false;
                        GridRequestDetails.Enabled = false;
                        MessageTxt.Enabled = false;

                        break;


                    //Open
                    case 5:
                        bRequestApprovalPopup.Enabled = false;
                        bRequestCancelPopup.Enabled = true;
                        bRequestCompletePopup.Enabled = true;
                        bRequestRejectPopup.Enabled = true;
                        bAssignButton.Enabled = true;
                        InvolvedPartiesLst.Enabled = true;
                        btnSave.Enabled = true;
                        bUpload.Enabled = true;
                        GridRequestDetails.Enabled = true;
                        MessageTxt.Text = "⚠️ This request is currently open and still under processing.";
                        MessageTxt.CssClass = "msg-box msg-warning";
                        break;


                    //In Progress   
                    case 6:
                        bRequestCancelPopup.Enabled = false;
                        bRequestCompletePopup.Enabled = false;
                        bRequestApprovalPopup.Enabled = true;
                        bRequestRejectPopup.Enabled = false;
                        bAssignButton.Enabled = false;
                        InvolvedPartiesLst.Enabled = false;
                        btnSave.Enabled = false;
                        FileUpload.Enabled = false;
                        bUpload.Enabled = false;
                        GridRequestDetails.Enabled = false;

                        MessageTxt.Enabled = false;
                        break;



                    //Cancel
                    case 7:
                        bRequestCancelPopup.Enabled = false;
                        bRequestCompletePopup.Enabled = false;
                        bRequestApprovalPopup.Enabled = true;
                        bRequestRejectPopup.Enabled = false;
                        bAssignButton.Enabled = false;
                        InvolvedPartiesLst.Enabled = false;
                        btnSave.Enabled = false;
                        FileUpload.Enabled = false;
                        bUpload.Enabled = false;
                        GridRequestDetails.Enabled = false;

                        MessageTxt.Enabled = false;
                        break;

                    //Reject
                    case 8:
                        bRequestCancelPopup.Enabled = false;
                        bRequestCompletePopup.Enabled = false;
                        bRequestApprovalPopup.Enabled = false;
                        bRequestRejectPopup.Enabled = false;
                        bAssignButton.Enabled = false;
                        InvolvedPartiesLst.Enabled = false;
                        btnSave.Enabled = false;
                        FileUpload.Enabled = false;
                        bUpload.Enabled = false;
                        GridRequestDetails.Enabled = false;
                        MessageTxt.Text = "❌ Your request has been rejected. Please contact support for more details.";
                        MessageTxt.CssClass = "msg-box msg-danger";

                        break;

                    //Draft
                    case 9:
                        bRequestCancelPopup.Enabled = false;
                        bRequestCompletePopup.Enabled = false;
                        bRequestApprovalPopup.Enabled = true;
                        bRequestRejectPopup.Enabled = false;
                        bAssignButton.Enabled = false;
                        InvolvedPartiesLst.Enabled = false;
                        btnSave.Enabled = false;
                        FileUpload.Enabled = false;
                        bUpload.Enabled = false;
                        MessageTxt.Enabled = false;
                        break;

                    //ReopenTicket
                    case 10:
                        bRequestCancelPopup.Enabled = false;
                        bRequestCompletePopup.Enabled = false;
                        bRequestApprovalPopup.Enabled = true;
                        bRequestRejectPopup.Enabled = false;
                        bAssignButton.Enabled = false;
                        InvolvedPartiesLst.Enabled = false;
                        btnSave.Enabled = false;
                        FileUpload.Enabled = false;
                        bUpload.Enabled = false;
                        MessageTxt.Enabled = false;
                        GridRequestDetails.Enabled = false;

                        break;

                    //Created
                    case 11:
                        bRequestCancelPopup.Enabled = false;
                        bRequestCompletePopup.Enabled = false;
                        bRequestApprovalPopup.Enabled = true;
                        bRequestRejectPopup.Enabled = false;
                        bAssignButton.Enabled = false;
                        InvolvedPartiesLst.Enabled = false;
                        btnSave.Enabled = false;
                        FileUpload.Enabled = false;
                        bUpload.Enabled = false;
                        MessageTxt.Enabled = false;

                        break;

                }
            }
            catch (Exception ex)
            {
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }


        }

        private void UpdateButtonApproval(Guid id)
        {
            try
            {
                var TicketData = _requestService.GetRequestDataByID(id);



                switch (TicketData.IsApproved == true)
                {

                    //Approval
                    case true:
                        bRequestApprovalPopup.Enabled = false;
                        break;

                }
            }
            catch (Exception ex)
            {
                //Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

    }
}