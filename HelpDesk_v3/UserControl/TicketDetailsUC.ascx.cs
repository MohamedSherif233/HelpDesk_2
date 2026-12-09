using DevExpress.Web.ASPxHtmlEditor;
using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class TicketDetailsUC : System.Web.UI.UserControl
    {
        private TicketService _ticketService;
        private UploadedFileService _UploadedFileService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();

            _ticketService = new TicketService(context, contextGiza);
            _UploadedFileService = new UploadedFileService(new HelpDesk.Db.Giza());
            BusinessUnitList();
            DepartmentList();
            PriorityList();
            TookTime();
            ToDepartmentList();
            BindCardView();
            BindListBox();
            LoadTicketAuditData();
            LoadTicketLog();
            if (!IsPostBack)
            {
                LoadTicketRating();
                BusinessUnitList();
                DepartmentList();
                ToDepartmentList();
                PriorityList();
                TookTime();
                BindCardView();
                BindListBox();
                LoadTicketAuditData();
                LoadTicketLog();

                if (Request.QueryString["ID"] != null)
                {
                    Guid ticketID = new Guid(Request.QueryString["ID"]);
                    PopulateInputFields(ticketID);
                    TxtTicketID.Text = ticketID.ToString();
                    ASPxFormLayout1.Enabled = true;
                    FileUpload.Enabled = true;
                    BindUploadedFiles();
                    TookTime();
                    BindCardView();
                    BindListBox();
                    LoadTicketAuditData();
                    LoadTicketLog();
                    LoadTicketRating();
                 UpdateButtonStatesBasedOnTicket(ticketID);
                 UpdateButtonApproval(ticketID);

                }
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
        protected void PrintTicket_Click(object sender, EventArgs e)
        {
            Response.Redirect("PrintTicket.aspx?id=" + TxtTicketID.Text);
        }

        private void LoadTicketAuditData()
        {
            Guid? ticketId = null;
            if (Guid.TryParse(TxtTicketID.Text, out Guid parsedTicketId))
            {
                ticketId = parsedTicketId;
            }

            TicketLogsGridView.DataSource = _ticketService.GetTicketAudit(ticketId);
            TicketLogsGridView.DataBind();
        }
        private void LoadTicketLog()
        {
            if (Guid.TryParse(TxtTicketID.Text, out Guid parsedTicketId))
            {
                TicketLogs.DataSource = _ticketService.GetTicketLogById(parsedTicketId);
                TicketLogs.DataBind();
            }
            else
            {
                TicketLogs.DataSource = null;
                TicketLogs.DataBind();
            }
        }
        private void BusinessUnitList()
        {
            BusinessUnitLst.DataSource = _ticketService.GetBusinessUnit();
            BusinessUnitLst.TextField = "DSC";
            BusinessUnitLst.ValueField = "BID";
            BusinessUnitLst.DataBind();
        }

        private void DepartmentList()
        {
            DepartmentLst.DataSource = _ticketService.GetDepartment();
            DepartmentLst.TextField = "DepartmentName";
            DepartmentLst.ValueField = "DepartmentID";
            DepartmentLst.DataBind();
        }

        private void ToDepartmentList()
        {
            try
            {
                ToDepartmentLst.DataSource = _ticketService.GetToDepartment();
                ToDepartmentLst.TextField = "DepartmentName";
                ToDepartmentLst.ValueField = "DepartmentID";
                ToDepartmentLst.DataBind();
            }
            catch (Exception ex)
            {
              //  Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        private void PriorityList()
        {
            PriorityLst.DataSource = _ticketService.GetPriority();
            PriorityLst.TextField = "PriorityTxt";
            PriorityLst.ValueField = "Priorityid";
            PriorityLst.DataBind();
        }

        private void BindListBox()
        {
            Guid ticketId;

            if (Guid.TryParse(TxtTicketID.Text, out ticketId))
            {
                var tickets = _ticketService.GetAssignedTickets(ticketId);
                AssignToListBox.DataSource = tickets;
                AssignToListBox.TextField = "FullName";
                AssignToListBox.ValueField = "AssignTicketId";
                AssignToListBox.DataBind();
            }
            else
            {
               /// Response.Redirect("~/Errorpage.aspx");
            }
        }

        private int GetCategoryIdByName(string categoryName)
        {
            var categories = _ticketService.GetCategories();

            var category = categories.FirstOrDefault(c => c.CategoryName.Equals(categoryName, StringComparison.OrdinalIgnoreCase));

            return category?.CategoryId ?? 0;
        }

        private int GetSubCategoryIdByName(string subCategoryName, int categoryId)
        {
            var subCategories = _ticketService.GetSubCategories(categoryId);

            var subCategory = subCategories.FirstOrDefault(sc => sc.SubCategoryName.Equals(subCategoryName, StringComparison.OrdinalIgnoreCase));

            return subCategory?.SubCategoryId ?? 0;
        }

        private void TookTime()
        {
            if (StartDateTxt.Value != null && DueDateTxt.Value != null)
            {
                DateTime startDate = (DateTime)StartDateTxt.Value;
                DateTime dueDate = (DateTime)DueDateTxt.Value;

                TimeSpan duration = dueDate - startDate;

                int days = duration.Days;
                int hours = duration.Hours;
                int minutes = duration.Minutes;
                int seconds = duration.Seconds;

                Days.Text = $"Days: {days}";
                Hours.Text = $"Hours: {hours % 24}";
                Minutes.Text = $"Minutes: {minutes}";
                Seconds.Text = $"Seconds: {seconds}";
            }
            else
            {
                Days.Text = "Days: N/A";
                Hours.Text = "Hours: N/A";
                Minutes.Text = "Minutes: N/A";
                Seconds.Text = "Seconds: N/A";
            }
        }

        private void PopulateInputFields(Guid id)
        {
            try
            {
                var TicketData = _ticketService.GetTicketDataByID(id);
                TicketIDTxt.Text = TicketData.Ticket_Id.ToString();
                TicketNOTxt.Text = TicketData.Ticket_NO;
                CreatedByTxt.Text = TicketData.Createdby;
                DateTime createdOnDate = DateTime.Parse(TicketData.CreatedOn.ToString());
                CreatedOnTxt.Text = createdOnDate.ToString("dd/MM/yyyy hh:mm:ss tt");
                ModifyByTxt.Text = TicketData.Modifyby;
                DateTime modifyOnDate;
                if (DateTime.TryParse(TicketData.ModifyOn.ToString(), out modifyOnDate))
                {
                    ModifyOnTxt.Value = modifyOnDate.ToString("dd/MM/yyyy hh:mm:ss tt");
                }
                else
                {
                    ModifyOnTxt.Value = "N/A";
                }
                RequestedbyTxt.Text = TicketData.Requestedby;
                StartDateTxt.Value = TicketData.StartDate;
                DueDateTxt.Value = TicketData.DueDate;
                BusinessUnitLst.Text = TicketData.BTxt;
                DepartmentLst.Text = TicketData.DeptTxt;
                ToDepartmentLst.Text = TicketData.ToDeptTxt;
                PriorityLst.Text = TicketData.PriorityTxt;
                StateTxt.Text = TicketData.StateTxt;
                IssueTypeTxt.Text = TicketData.IssueTypeName;
                categoryTxt.Text = TicketData.CategoryName;
                SubCategoryTxt.Text = TicketData.SubCategoryName;
                ApprovedbyTxt.Text = TicketData.Approvedby;
                DateTime approvedOnDate;
                if (DateTime.TryParse(TicketData.ApprovedOn.ToString(), out approvedOnDate))
                {
                    ApprovedOnTxt.Value = approvedOnDate.ToString("dd/MM/yyyy hh:mm:ss tt");
                }
                else
                {
                    ApprovedOnTxt.Value = "N/A";
                }
                RejectedbyTxt.Text = TicketData.Rejectedby;
                DateTime rejectedOnDate;
                if (DateTime.TryParse(TicketData.RejectedOn.ToString(), out rejectedOnDate))
                {
                    RejectedOnTxt.Value = rejectedOnDate.ToString("dd/MM/yyyy hh:mm:ss tt");
                }
                else
                {
                    RejectedOnTxt.Value = "N/A";
                }
                SubjectTxt.Text = TicketData.Subject;
                DescriptionTxt.Html = TicketData.Description;
                DescriptionTxt.ActiveView = HtmlEditorView.Preview;
                NotesTxt.Text = TicketData.Notes;
                StartDateForLeadtime.Value = TicketData.LeadTimeStartDate;
                EndDateForLeadtime.Value = TicketData.LeadTimeEndDate;
                LeadtimeDays.Text = TicketData.LeadTimeDays.ToString();
                LeadtimeHours.Text = TicketData.LeadTimeHours.ToString();
                LeadtimeMinutes.Text = TicketData.LeadTimeMinutes.ToString();
                LeadtimeSeconds.Text = TicketData.LeadTimeSeconds.ToString();
                MessageTxt.Text = TicketData.Message;
                ReopenTicketNOTxt.Text = TicketData.ReopenTicket_NO;
                TookTime();
                LoadTicketRating();
                UpdateButtonStatesBasedOnTicket(id);
                UpdateButtonApproval(id);

            }
            catch (Exception ex)
            {
              //  Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void bTicketCancel_Click(object sender, EventArgs e)
        {
            try
            {

                Guid loggedInUserId = GetLoggedInUserId();
                Guid ticket_ID = new Guid(TxtTicketID.Text);

                _ticketService.UpdateTicketToCancel(ticket_ID, loggedInUserId);
                string script = $@"
                    <script>
                        Swal.fire({{
                            title: 'Success!',
                            text: 'Ticket Canceled .',
                            icon: 'warning',
                            showConfirmButton: true,
                            timer: 2000
                        }})
                    </script>
                ";


                TookTime();
                PopulateInputFields(ticket_ID);
                UpdateButtonStatesBasedOnTicket(ticket_ID);
                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);


            }
            catch (Exception ex)
            {
             //   Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void bTicketComplete_Click(object sender, EventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                string loggedInUserFullName = GetFullNameByUserId(loggedInUserId);

                Guid ticket_ID = new Guid(TxtTicketID.Text);
                _ticketService.UpdateTicketToComplete(ticket_ID, loggedInUserId);

                string script = $@"
                            <script>
                                Swal.fire({{
                                    title: 'Success!',
                                    text: 'Ticket completed .',
                                    icon: 'success',
                                    showConfirmButton: true,
                                    timer: 2000
                                }})
                            </script>
                        ";


                string GetFullNameByUserId(Guid userId)
                {
                    using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
                    {
                        var userInfo = context.UsersInfoes.FirstOrDefault(u => u.UserId == userId);
                        return userInfo?.FullName ?? "Unknown User";
                    }
                }
                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
                PopulateInputFields(ticket_ID);
                TookTime();

            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void bReply_Click(object sender, EventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                string loggedInUserFullName = GetFullNameByUserId(loggedInUserId);

                Guid ticketGuid = Guid.Parse(TxtTicketID.Text);
                Guid reply_ID = _ticketService.AddReply(ticketGuid, txtReply.Text, loggedInUserId);

                Guid? ticket_ID = null;
                if (ReplyFileUpload.HasFiles)
                {
                    if (!string.IsNullOrEmpty(TxtTicketID.Text))
                    {
                        ticket_ID = Guid.Parse(TxtTicketID.Text);
                    }
                    var errorMessages = _UploadedFileService.ReplyUplodeddFiles(ReplyFileUpload.PostedFiles, ticket_ID, reply_ID, loggedInUserId);
                    if (errorMessages.Count > 0)
                    {
                        string errorMessage = string.Join("<br>", errorMessages);
                        ErrorLabel2.Text = errorMessage;
                    }
                    else
                    {
                        SuccessLabel2.Text = "Files uploaded successfully!";
                    }
                }
                txtReply.Text = string.Empty;
                string GetFullNameByUserId(Guid userId)
                {
                    using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
                    {
                        var userInfo = context.UsersInfoes.FirstOrDefault(u => u.UserId == userId);
                        return userInfo?.FullName ?? "Unknown User";
                    }
                }
                BindCardView();
            }
            catch (Exception ex)
            {
             //   Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        private void BindCardView()
        {
            Guid ticketIdValue;

            if (Guid.TryParse(TxtTicketID.Text, out ticketIdValue))
            {
                List<HelpDesk.Db.DTO.TicketReplyingDTO> repliesData = _ticketService.GetRepliesByTicketID(ticketIdValue);

                if (repliesData.Count > 0)
                {
                    CardView.DataSource = repliesData;
                }
                else
                {
                    CardView.DataSource = null;
                }
            }
            else
            {
                CardView.DataSource = null;
            }

            CardView.DataBind();
        }

        private void BindUploadedFiles()
        {
            using (var context = new HelpDesk.Db.Giza())
            {
                Guid? bifidValue = null;
                if (Guid.TryParse(TxtTicketID.Text, out Guid parsedBIFID))
                {
                    bifidValue = parsedBIFID;
                }

                var uploadedFiles = context.UploadedFiles
                    .Where(file => file.Ticket_ID == bifidValue && file.FileCategory == 1)
                    .ToList();

                GridViewFiles.DataSource = uploadedFiles;
                GridViewFiles.DataBind();
            }
        }

        protected void bTicketApprovalPopup_Click(object sender, EventArgs e)
        {
            PopupControl.ShowOnPageLoad = true;
        }

        protected void bTicketApprovalCancelPopup_Click(object sender, EventArgs e)
        {
            PopupControl.ShowOnPageLoad = false;
        }

        protected void bTicketApproval_Click(object sender, EventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                Guid ticket_ID = new Guid(TxtTicketID.Text);
                _ticketService.TicketApproval(ticket_ID, loggedInUserId);
                PopupControl.ShowOnPageLoad = false;
                string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);
                string redirectUrl = $"{currentPage}?ID={ticket_ID}";
                string script = $@"
            <script>
                Swal.fire({{
                    title: 'Success!',
                    text: ' Ticket Approved .',
                    icon: 'success',
                    showConfirmButton: true,
                    timer: 2000
                }})
            </script>
        ";



                string GetFullNameByUserId(Guid userId)
                {
                    using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
                    {
                        var userInfo = context.UsersInfoes.FirstOrDefault(u => u.UserId == userId);
                        return userInfo?.FullName ?? "Unknown User";
                    }
                }
                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
                PopulateInputFields(ticket_ID);
            }
            catch (Exception ex)
            {
             //   Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void bTicketRatingPopup_Click(object sender, EventArgs e)
        {
            PopupControl2.ShowOnPageLoad = true;
        }

        protected void bTicketRatingCancelPopup_Click(object sender, EventArgs e)
        {
            PopupControl2.ShowOnPageLoad = false;
        }

        protected void bTicketRating_Click(object sender, EventArgs e)
        {
            Guid loggedInUserId = GetLoggedInUserId();
            Guid ticketId = Guid.Parse(TxtTicketID.Text);
            int ratingValue = (int)TicketRating.Value;

            _ticketService.SaveOrUpdateTicketRating(ticketId, ratingValue, loggedInUserId);
            PopupControl2.ShowOnPageLoad = false;

            string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);
            string redirectUrl = $"{currentPage}?ID={ticketId}";
            string script = $@"
            <script>
                Swal.fire({{
                    title: 'Success!',
                    text: ' Done .',
                    icon: 'success',
                    showConfirmButton: true,
                    timer: 1000
                }})
            </script>
        ";


            string GetFullNameByUserId(Guid userId)
            {
                using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
                {
                    var userInfo = context.UsersInfoes.FirstOrDefault(u => u.UserId == userId);
                    return userInfo?.FullName ?? "Unknown User";
                }
            }
            Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);

            LoadTicketRating();
        }

        private void LoadTicketRating()
        {
            if (Guid.TryParse(TxtTicketID.Text, out Guid ticketId))
            {
                var ratingValue = _ticketService.GetTicketRatingByTicketId(ticketId);

                if (ratingValue.HasValue)
                {
                    TicketRating.Value = ratingValue.Value;
                    TicketRatingView.Value = ratingValue.Value;
                }
                else
                {
                    TicketRating.Value = 0;
                    TicketRatingView.Value = 0;
                }
            }
            else
            {
                TicketRating.Value = 0;
                TicketRatingView.Value = 0;
            }
        }

        protected void bUpload_Click(object sender, EventArgs e)
        {
            if (FileUpload.HasFiles)
            {
                Guid loggedInUserId = GetLoggedInUserId();
                Guid? ticket_ID = null;
                if (!string.IsNullOrEmpty(TxtTicketID.Text))
                {
                    ticket_ID = Guid.Parse(TxtTicketID.Text);
                }

                var errorMessages = _UploadedFileService.TicketUploadedFiles(FileUpload.PostedFiles, ticket_ID, loggedInUserId);
                if (errorMessages.Count > 0)
                {
                    string errorMessage = string.Join("<br>", errorMessages);
                    ErrorLabel.Text = errorMessage;
                }
                else
                {
                    SuccessLabel.Text = "Files uploaded successfully!";


                    string GetFullNameByUserId(Guid userId)
                    {
                        using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
                        {
                            var userInfo = context.UsersInfoes.FirstOrDefault(u => u.UserId == userId);
                            return userInfo?.FullName ?? "Unknown User";
                        }
                    }
                }
                BindUploadedFiles();
                ASPxFormLayout1.Enabled = true;
                FileUpload.Enabled = true;
            }
        }

        protected void bReopenTicketPopup_Click(object sender, EventArgs e)
        {
            ASPxPopupControl1.ShowOnPageLoad = true;
        }

        protected void bReopenTicketCancelPopup_Click(object sender, EventArgs e)
        {
            ASPxPopupControl1.ShowOnPageLoad = false;
        }

        protected void bReopenTicket_Click(object sender, EventArgs e)
        {
            try
            {
                Guid ticket_ID = new Guid(TxtTicketID.Text);
                string ticketno = TicketNOTxt.Text;
                string teopenticketno = _ticketService.GenerateNextReopenTicketNO();
                ReopenTicketNOTxt.Text = teopenticketno;

                Guid loggedInUserId = GetLoggedInUserId();
                _ticketService.ReopenTickets(ticket_ID, ticketno, teopenticketno, loggedInUserId);
                ASPxPopupControl1.ShowOnPageLoad = false;

                string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);
                string redirectUrl = $"{currentPage}?ID={ticket_ID}";
                string script = $@"
            <script>
                Swal.fire({{
                    title: 'Success!',
                    text: ' Reopen Ticket Successfully .',
                    icon: 'success',
                    showConfirmButton: true,
                    timer: 2000
                }})
            </script>
        ";

            

                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
                PopulateInputFields(ticket_ID);
                UpdateButtonStatesBasedOnTicket(ticket_ID);
            }
            catch (Exception ex)
            {
          //    Response.Redirect("~/Errorpage.aspx");
              Response.Write("An error occurred: " + ex.Message);
            }
        }


        protected void bSendTicket_Click(object sender, EventArgs e)
        {
            try
            {

                Guid loggedInUserId = GetLoggedInUserId();
                string loggedInUserFullName = GetFullNameByUserId(loggedInUserId);

                Guid ticket_ID = new Guid(TxtTicketID.Text);
                _ticketService.SendTicket(ticket_ID);
                UpdateButtonStatesBasedOnTicket(ticket_ID);
                PopulateInputFields(ticket_ID);

                string script = $@"
                            <script>
                                Swal.fire({{
                                    title: 'Success!',
                                    text: 'Send Ticket Successfully .',
                                    icon: 'success',
                                    showConfirmButton: true,
                                    timer: 2000
                                }})
                            </script>
                        ";

                string GetFullNameByUserId(Guid userId)
                {
                    using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
                    {
                        var userInfo = context.UsersInfoes.FirstOrDefault(u => u.UserId == userId);
                        return userInfo?.FullName ?? "Unknown User";
                    }
                }
                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);


            }
            catch (Exception ex)
            {
           //     Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        private void UpdateButtonStatesBasedOnTicket(Guid id)
        {
            try
            {
                var TicketData = _ticketService.GetTicketDataByID(id);

                


                switch (TicketData.StateId)
                {
                    case 1:
                        bTicketApprovalPopup.Enabled = false;
                        bSendTicket.Enabled = false;
                        MessageTxt.Text = "⏳ Ticket Deferred" +
"  This ticket has been temporarily deferred. " +
"It will be reviewed again at a later time.";
                        MessageTxt.CssClass = "msg-box msg-info";
                        break;
                    //Complete
                    case 2:
                        bTicketApprovalPopup.Enabled = true;
                        bTicketCancel.Enabled = false;
                        bTicketComplete.Enabled = false;
                        bSendTicket.Enabled = false;
                        bReopenTicketPopup.Enabled = true;
                        MessageTxt.Text = "✅Thank you. This ticket has been completed";
                        MessageTxt.CssClass = "msg-box msg-success";
                        break;
                    //Onhold
                    case 3:
                        bTicketApprovalPopup.Enabled = false;
                        bReopenTicketPopup.Enabled = false;
                        bSendTicket.Enabled = false;
                        MessageTxt.Text = "⏸ Ticket On Hold" +
    "  This ticket is currently on hold awaiting further action or information. " +
    "You will be notified once the ticket status is updated.";
                        MessageTxt.CssClass = "msg-box msg-warning";

                        break;
                    //Resolved
                    case 4:
                        bTicketApprovalPopup.Enabled = true;
                        bTicketCancel.Enabled = false;
                        bTicketComplete.Enabled = false;
                        bSendTicket.Enabled = false;
                        MessageTxt.Text = "🛠 Ticket Resolved" +
"  The issue has been resolved successfully. " +
"If the problem persists, you may reopen this ticket.";
                        MessageTxt.CssClass = "msg-box msg-success";
                        break;
                    //Open
                    case 5:
                        bTicketApprovalPopup.Enabled = false;
                        bReopenTicketPopup.Enabled = false;
                        bSendTicket.Enabled = false;

                        break;
                    //In Progress
                    case 6:
                        bTicketApprovalPopup.Enabled = false;
                        bReopenTicketPopup.Enabled = false;
                        bSendTicket.Enabled = false;
                        MessageTxt.Text = "🔄 Ticket In Progress" +
    "  Work on this ticket is currently in progress. " +
    "Please wait until the task is completed or the State is updated.";
                        MessageTxt.CssClass = "msg-box msg-info";
                        break;
                    //Cancel
                    case 7:
                        bTicketCancel.Enabled = false;
                        bTicketComplete.Enabled = false;
                        bTicketApprovalPopup.Enabled = false;
                        bSendTicket.Enabled = false;
                        bReopenTicketPopup.Enabled = true;

                        MessageTxt.Text = "❌ Ticket Canceled" +
"  This ticket has been canceled and is no longer active. " +
"If needed, you may reopen the ticket for further action.";
                        MessageTxt.CssClass = "msg-box msg-warning";

                        break;
                    //Reject
                    case 8:
                        bTicketApprovalPopup.Enabled = false;
                        bTicketCancel.Enabled = false;
                        bTicketComplete.Enabled = false;
                        bSendTicket.Enabled = false;
                        MessageTxt.Text = "🚫 Ticket Rejected" +
"  This ticket has been reviewed and rejected. " +
"You may reopen the ticket if additional information is required.";
                        MessageTxt.CssClass = "msg-box msg-danger";
                        break;
                    //Draft
                    case 9:
                        bReopenTicketPopup.Enabled = false;
                        bTicketCancel.Enabled = false;
                        bTicketComplete.Enabled = false;
                        bTicketApprovalPopup.Enabled = false;
                        bSendTicket.Enabled = true;
                        TicketRatingPopup.Enabled = false;
                        MessageTxt.Text = "📝 Ticket Draft" +
"  This ticket is currently saved as a draft and has not been submitted yet. " +
"Please complete the required details and submit the ticket when ready.";
                        MessageTxt.CssClass = "msg-box msg-secondary";
                        break;
                    //ReopenTicket
                    case 10:
                        bReopenTicketPopup.Enabled = false;
                        bTicketApprovalPopup.Enabled = false;
                        bSendTicket.Enabled = false;
                        bTicketComplete.Enabled = true;
                        bTicketCancel.Enabled = true;
                        MessageTxt.Text = "🔄 Ticket Reopened Successfully " +
" This ticket has been reopened and is now active again. " +
"Our team will review it and take the necessary action.";
                        MessageTxt.CssClass = "msg-box msg-warning";
                        break;

                    // Created
                    case 11:
                        bTicketApprovalPopup.Enabled = false;
                        bReopenTicketPopup.Enabled = false;
                        bTicketComplete.Enabled = false;
                        bSendTicket.Enabled = false;


                        break;
                }
            }
            catch (Exception ex)
            {
              //  Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        private void UpdateButtonApproval(Guid id)
        {
            try
            {
                var TicketData = _ticketService.GetTicketDataByID(id);



                switch (TicketData.IsApproved == true)
                {

                    //Approval
                    case true:
                        bTicketApprovalPopup.Enabled = false;
                        break;

                }
            }
            catch (Exception ex)
            {
            //    Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

    }
}