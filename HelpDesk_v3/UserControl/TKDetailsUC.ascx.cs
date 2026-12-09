using HelpDesk.BL.Servises;
using HelpDesk.Db;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class TKDetailsUC : System.Web.UI.UserControl
    {
        private TicketService _ticketService;
        private UploadedFileService _UploadedFileService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();

            _ticketService = new TicketService(context, contextGiza);
            _UploadedFileService = new UploadedFileService(new HelpDesk.Db.Giza());

            if (!UserIsAuthorized())
            {
                Response.Redirect("~/AccessDenied.aspx");
            }
            categoryList();
            BusinessUnitList();
            UsersList();
            DepartmentList();
            StateList();
            TookTime();
            ToDepartmentList();
            BindCardView();
            BindListBox();
            BindComboBoxList();
            LoadTicketAuditData();
            LoadTicketLog();
            IssueTypesList();
            BindPriorityList();
            BindSubCategoryList();
     


            if (!IsPostBack)
            {
                BindPriorityList();
                BindSubCategoryList();

                UsersList();
                LoadTicketRating();
                categoryList();
                BusinessUnitList();
                DepartmentList();
                ToDepartmentList();
                StateList();
                IssueTypesList();
                TookTime();
                BindCardView();
                BindComboBox();
                BindListBox();
                BindComboBoxList();
                LoadTicketAuditData();
                LoadTicketLog();


                Guid ticketID2 = new Guid(Request.QueryString["ID"]);
                PopulateInputFields(ticketID2);
                if (!UserIsAuthorized())
                {
                    Response.Redirect("~/AccessDenied.aspx");
                }
                if (Request.QueryString["ID"] != null)
                {
                    Guid ticketID = new Guid(Request.QueryString["ID"]);
                    PopulateInputFields(ticketID);
                    TxtTicketID.Text = ticketID.ToString();
                    ASPxFormLayout1.Enabled = true;
                    FileUpload.Enabled = true;
                    categoryList();
                    BindUploadedFiles();
                    TookTime();
                    BindCardView();
                    BindComboBox();
                    BindListBox();
                    BindComboBoxList();
                    GetLoggedInUserId();
                    LoadTicketAuditData();
                    LoadTicketLog();
                    LoadTicketRating();
                    IssueTypesList();
                    BindPriorityList();
                    BindSubCategoryList();
                    UpdateButtonStatesBasedOnTicket(ticketID);
                    UpdateButtonApproval(ticketID);
                    if (!UserIsAuthorized())
                    {
                        Response.Redirect("~/AccessDenied.aspx");
                    }
                }
            }
        }

        private void LoadTicketAuditData()
        {
            Guid? ticketId = null;
            if (Guid.TryParse(TxtTicketID.Text, out Guid parsedTicketId))
            {
                ticketId = parsedTicketId;
            }

            TicketHistory.DataSource = _ticketService.GetTicketAudit(ticketId);
            TicketHistory.DataBind();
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


        private bool UserIsAuthorized()
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated)
            {
                return false;
            }

            string username = HttpContext.Current.User.Identity.Name;

            if (Roles.IsUserInRole(username, "Administrators") || Roles.IsUserInRole(username, "IS"))
            {
                return true;
            }

            return false;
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
            Response.Redirect("~/TKDetails.aspx?id=" + TxtTicketID.Text);
        }
        private void categoryList()
        {
            try
            {
                categoryLst.DataSource = _ticketService.GetCategories();
                categoryLst.TextField = "CategoryName";
                categoryLst.ValueField = "CategoryId";
                categoryLst.DataBind();

                categoryLst.SelectedIndexChanged += categoryLst_SelectedIndexChanged;
                categoryLst.AutoPostBack = true;
            }
            catch (Exception ex)
            {
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);

            }
        }

        private void categoryLst_SelectedIndexChanged(object sender, EventArgs e)
        {
            int categoryId = Convert.ToInt32(categoryLst.Value);
            PopulateSubCategoryList(categoryId);
        }

        private void PopulateSubCategoryList(int categoryId)
        {
            try
            {
                SubCategoryLst.DataSource = _ticketService.GetSubCategories(categoryId);
               // SubCategoryLst.TextField = "SubCategoryName";
                SubCategoryLst.ValueField = "SubCategoryId";
                SubCategoryLst.DataBind();
            }
            catch (Exception ex)
            {
                //Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);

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
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        private void IssueTypesList()
        {
            IssueTypeLst.DataSource = _ticketService.GetIssueTypess();
            IssueTypeLst.TextField = "IssueTypeName";
            IssueTypeLst.ValueField = "IssueTypeId";
            IssueTypeLst.DataBind();

            IssueTypeLst.SelectedIndexChanged += IssueTypesLst_SelectedIndexChanged;
            IssueTypeLst.AutoPostBack = true;
        }

        private void IssueTypesLst_SelectedIndexChanged(object sender, EventArgs e)
        {
            int IssueTypeId = Convert.ToInt32(IssueTypeLst.Value);
            PopulatePriorityList(IssueTypeId);
        }
        private void PopulatePriorityList(int IssueTypeId)
        {
            try
            {
                PriorityLst.DataSource = _ticketService.GetPriorityy(IssueTypeId);
                PriorityLst.TextField = "PriorityTxt";
                PriorityLst.ValueField = "PriorityId";
                PriorityLst.DataBind();
            }
            catch (Exception ex)
            {
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        private void BindPriorityList()
        {
            if (IssueTypeLst.SelectedItem != null)
            {
                int selectedIssueTypeId = Convert.ToInt32(IssueTypeLst.Value);
                PopulatePriorityList(selectedIssueTypeId);

                PriorityLst.DataSource = _ticketService.GetPriorityy(selectedIssueTypeId);
                PriorityLst.TextField = "PriorityTxt";
                PriorityLst.ValueField = "PriorityId";
                PriorityLst.DataBind();
            }
            else
            {
                PopulatePriorityList(0);
            }
        }

        private void BindSubCategoryList()
        {
            if (categoryLst.SelectedItem != null)
            {
                int selectedCategoryId = Convert.ToInt32(categoryLst.Value);
                PopulateSubCategoryList(selectedCategoryId);

                SubCategoryLst.DataSource = _ticketService.GetSubCategories(selectedCategoryId);
                SubCategoryLst.TextField = "SubCategoryName";
                SubCategoryLst.ValueField = "SubCategoryId";
                SubCategoryLst.DataBind();
            }
            else
            {
                PopulateSubCategoryList(0);
            }
        }

        private void StateList()
        {
            StateLst.DataSource = _ticketService.GetState();
            StateLst.TextField = "StateTxt";
            StateLst.ValueField = "Stateid";
            StateLst.DataBind();
        }
        private void UsersList()
        {
            try
            {
                RequestedbyLst.DataSource = _ticketService.GetUsers();
                RequestedbyLst.TextField = "FullName";
                RequestedbyLst.ValueField = "UserId";
                RequestedbyLst.DataBind();
            }
            catch (Exception ex)
            {
                //Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        private void BindComboBox()
        {
            AssignComboBoxLst.DataSource = _ticketService.GetUsersAdmin();
            AssignComboBoxLst.TextField = "FullName";
            AssignComboBoxLst.ValueField = "UserId";
            AssignComboBoxLst.DataBind();
        }

        private void BindComboBoxList()
        {
            AssignComboBoxLst2.DataSource = _ticketService.GetUsersAdmin();
            AssignComboBoxLst2.TextField = "FullName";
            AssignComboBoxLst2.ValueField = "UserId";
            AssignComboBoxLst2.DataBind();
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
                Guid ticket_ID = new Guid(TxtTicketID.Text);
                Guid assign;
                if (!Guid.TryParse(AssignComboBoxLst.SelectedItem.Value.ToString(), out assign))
                {
                    throw new InvalidCastException("Value is not a valid Guid.");
                }
                Guid newID = _ticketService.AssignTicket(ticket_ID, assign, loggedInUserId);
                if (newID == Guid.Empty)
                {
                    AssignchecK.Text = "User is already assigned to this ticket.";
                    AssignchecK.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    AssignchecK.Text = "Ticket assigned successfully.";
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
               // Response.Redirect("~/Errorpage.aspx");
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
            if (StartDate.Value != null && DueDate.Value != null)
            {
                DateTime startDate = (DateTime)StartDate.Value;
                DateTime dueDate = (DateTime)DueDate.Value;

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

                if (TicketData == null)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "TicketNotFound",
                        "alert('Warning: Ticket_Id does not exist in Tickets table!');", true);
                    return;
                }

                BindPriorityList();
                BindSubCategoryList();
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

                RequestedbyLst.Text = TicketData.Requestedby;
                StartDate.Value = TicketData.StartDate;
                DueDate.Value = TicketData.DueDate;
                BusinessUnitLst.Text = TicketData.BTxt;
                DepartmentLst.Text = TicketData.DeptTxt;
                ToDepartmentLst.Text = TicketData.ToDeptTxt;
                PriorityLst.Value = TicketData.PriorityId;
                PriorityLst.Text = TicketData.PriorityTxt;
                StateLst.Text = TicketData.StateTxt;
                IssueTypeLst.Value = TicketData.IssueTypeId;
                IssueTypeLst.Text = TicketData.IssueTypeName;
                categoryLst.Value = TicketData.CategoryId;
                categoryLst.Text = TicketData.CategoryName;
                SubCategoryLst.Value = TicketData.SubCategoryId;
                SubCategoryLst.Text = TicketData.SubCategoryName;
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
                DescriptionTextOutput.Text = TicketData.DescriptionText;
                NotesTxt.Text = TicketData.Notes;
                StartDateForLeadtime.Value = TicketData.LeadTimeStartDate;
                EndDateForLeadtime.Value = TicketData.LeadTimeEndDate;
                LeadtimeDays.Text = TicketData.LeadTimeDays.ToString();
                LeadtimeHours.Text = TicketData.LeadTimeHours.ToString();
                LeadtimeMinutes.Text = TicketData.LeadTimeMinutes.ToString();
                LeadtimeSeconds.Text = TicketData.LeadTimeSeconds.ToString();
                MessageTxt.Text = TicketData.Message;
                ReopenTicketNOTxt.Text = TicketData.ReopenTicket_NO;


                UpdateButtonStatesBasedOnTicket(id);
                UpdateButtonApproval(id);
                LoadTicketRating();
                LoadTicketLog();


            }
            catch (Exception ex)
            {
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void bTicketCancel_Click(object sender, EventArgs e)
        {



            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                string loggedInUserFullName = GetFullNameByUserId(loggedInUserId);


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
               // Response.Redirect("~/Errorpage.aspx");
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
            }
            catch (Exception ex)
            {
                //Response.Redirect("~/Errorpage.aspx");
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
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void bUpdateTicket_Click(object sender, EventArgs e)
        {
            PopupControl1.ShowOnPageLoad = false;
            try
            {
                ReplaceDescriptionHtmlEditorToText();
                Guid loggedInUserId = GetLoggedInUserId();
                string loggedInUserFullName = GetFullNameByUserId(loggedInUserId);
                Guid ticket_ID = new Guid(TxtTicketID.Text);

                int businessUnit = Convert.ToInt32(BusinessUnitLst.SelectedItem.Value);
                int department = Convert.ToInt32(DepartmentLst.SelectedItem.Value);
                int priority = 0;

                if (IssueTypeLst.SelectedItem.Value != null  )
                {
                    int selectedIssueTypeId = Convert.ToInt32(IssueTypeLst.Value);
                    PopulatePriorityList(selectedIssueTypeId);
                    PriorityLst.DataSource = _ticketService.GetPriorityy(selectedIssueTypeId);
                    PriorityLst.TextField = "PriorityTxt";
                    PriorityLst.ValueField = "PriorityId";
                    PriorityLst.DataBind();

                    if (PriorityLst.SelectedItem != null && !string.IsNullOrEmpty(PriorityLst.SelectedItem.Value?.ToString()))
                    {
                        priority = Convert.ToInt32(PriorityLst.SelectedItem.Value);
                        PriorityLst.Value = priority;
                    }
                }
                else
                {
                    PopulatePriorityList(0);
                }






                int category = categoryLst.SelectedItem != null && !string.IsNullOrEmpty(categoryLst.SelectedItem.Value?.ToString())
                ? Convert.ToInt32(categoryLst.SelectedItem.Value)
                 : 0;

                int subcategory = SubCategoryLst.SelectedItem != null && !string.IsNullOrEmpty(SubCategoryLst.SelectedItem.Value?.ToString())
                                  ? Convert.ToInt32(SubCategoryLst.SelectedItem.Value)
                                  : 0;

                int issuetype = IssueTypeLst.SelectedItem != null && !string.IsNullOrEmpty(IssueTypeLst.SelectedItem.Value?.ToString())
                 ? Convert.ToInt32(IssueTypeLst.SelectedItem.Value.ToString())
                 : 0;


                int state = Convert.ToInt32(StateLst.SelectedItem.Value);

                Guid requestedby = Guid.Parse(RequestedbyLst.SelectedItem.Value.ToString());

                string subject = SubjectTxt.Text;
                string description = DescriptionTxt.Html;
                string notes = NotesTxt.Text;
                string descriptiontext = DescriptionTextOutput.Text;
                DateTime? startDate = null;
                if (StartDate.Value != null)
                {
                    startDate = (DateTime)StartDate.Value;
                }

                DateTime? dueDate = null;
                if (DueDate.Value != null)
                {
                    dueDate = (DateTime)DueDate.Value;
                }

                _ticketService.UpdateTicket(ticket_ID, businessUnit, department,priority, category, subcategory, state, issuetype,
                    requestedby, subject, description, descriptiontext, notes, startDate, dueDate, loggedInUserId);
                if (FileUpload.HasFiles)
                {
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
                    }
                    BindUploadedFiles();
                    ASPxFormLayout1.Enabled = true;
                    FileUpload.Enabled = true;
                }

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

        protected void bUpdateTicketPopup_Click(object sender, EventArgs e)
        {
            PopupControl1.ShowOnPageLoad = true;
        }

        protected void bUpdateTicketCancelPopup_Click(object sender, EventArgs e)
        {
            PopupControl1.ShowOnPageLoad = false;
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

                string loggedInUserFullName = GetFullNameByUserId(loggedInUserId);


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
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        public void ReplaceDescriptionHtmlEditorToText()

        {
            string htmlContent = DescriptionTxt.Html;

            string plainTextContent = System.Text.RegularExpressions.Regex.Replace(htmlContent, "<.*?>", string.Empty);

            plainTextContent = System.Web.HttpUtility.HtmlDecode(plainTextContent).Trim();

            plainTextContent = plainTextContent.Replace("<", "").Replace(">", "");

            DescriptionTextOutput.Text = plainTextContent;
        }

        protected void bUpdateScheduleTime_Click(object sender, EventArgs e)
        {
            Guid loggedInUserId = GetLoggedInUserId();
            Guid ticketGuid = Guid.Parse(TxtTicketID.Text);

            DateTime? startDate = null;
            if (StartDateForLeadtime.Value != null)
            {
                startDate = (DateTime)StartDateForLeadtime.Value;
            }

            DateTime? endDate = null;
            if (EndDateForLeadtime.Value != null)
            {
                endDate = (DateTime)EndDateForLeadtime.Value;
            }

            _ticketService.AddOrUpdateLeadTime(ticketGuid, startDate, endDate, loggedInUserId);

            Guid ticketID = new Guid(Request.QueryString["ID"]);
            PopulateInputFields(ticketID);
        }

        protected void bTicketRatingPopup_Click(object sender, EventArgs e)
        {
            PopupControl2.ShowOnPageLoad = true;
        }

        protected void bTicketRatingCancelPopup_Click(object sender, EventArgs e)
        {
            PopupControl2.ShowOnPageLoad = false;
        }


        protected void bTicketRejectPopup_Click(object sender, EventArgs e)
        {
            PopupControl3.ShowOnPageLoad = true;
        }

        protected void bRejectTicketCancelPopup_Click(object sender, EventArgs e)
        {
            PopupControl3.ShowOnPageLoad = false;
        }

        protected void bRejectTicket_Click(object sender, EventArgs e)
        {
            try
            {
                PopupControl3.ShowOnPageLoad = false;
                Guid loggedInUserId = GetLoggedInUserId();
                Guid ticket_ID = new Guid(TxtTicketID.Text);
                int stateId = 8;
                _ticketService.RejectTicket(ticket_ID, loggedInUserId, stateId);
                PopupControl.ShowOnPageLoad = false;
                string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);
                string redirectUrl = $"{currentPage}?ID={ticket_ID}";
                string script = $@"
            <script>
                Swal.fire({{
                    title: 'Success!',
                    text: ' Ticket Rejected .',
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
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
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
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }


        protected void bopenTicketPopup_Click(object sender, EventArgs e)
        {
            PopupControl6.ShowOnPageLoad = true;
        }

        protected void bopenTicketCancelPopup_Click(object sender, EventArgs e)
        {
            PopupControl6.ShowOnPageLoad = false;
        }

        protected void bopenTicket_Click(object sender, EventArgs e)
        {
            try
            {
                if (AssignComboBoxLst2.SelectedItem == null)
                {
                    AssignchecK.Text = "Please select user";
                    AssignchecK.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                Guid loggedInUserId = GetLoggedInUserId();
                Guid ticket_ID = new Guid(TxtTicketID.Text);
                Guid assign;
                if (!Guid.TryParse(AssignComboBoxLst2.SelectedItem.Value.ToString(), out assign))
                {
                    throw new InvalidCastException("Value is not a valid Guid.");
                }
                Guid newID = _ticketService.AssignTicket(ticket_ID, assign, loggedInUserId);
                if (newID == Guid.Empty)
                {
                    AssignchecK2.Text = "User is already assigned to this ticket.";
                    AssignchecK2.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    AssignchecK2.Text = "Ticket assigned successfully.";
                    AssignchecK2.ForeColor = System.Drawing.Color.Green;
                }
                BindListBox();
                PopulateInputFields(ticket_ID);

            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                AssignchecK.Text = "An error occurred: " + ex.Message;
                AssignchecK.ForeColor = System.Drawing.Color.Red;
            }

            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                string loggedInUserFullName = GetFullNameByUserId(loggedInUserId);


                Guid ticket_ID = new Guid(TxtTicketID.Text);
                _ticketService.OpenTicket(ticket_ID);
                PopupControl6.ShowOnPageLoad = false;

                string script = $@"
                               <script>
                                 Swal.fire({{
                                        title: 'Ticket Open successfully',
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


                string GetFullNameByUserId(Guid userId)
                {
                    using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
                    {
                        var userInfo = context.UsersInfoes.FirstOrDefault(u => u.UserId == userId);
                        return userInfo?.FullName ?? "Unknown User";
                    }
                }

                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);

                LoadTicketLog();
                PopulateInputFields(ticket_ID);


            }
            catch (Exception ex)
            {
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }



        }
        private void UpdateButtonStatesBasedOnTicket(Guid id)
        {
            try
            {
                var TicketData = _ticketService.GetTicketDataByID(id);

                if (TicketData == null)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "TicketNotFound",
                        "alert('Warning: Ticket_Id does not exist in Tickets table!');", true);
                    return;
                }


                switch (TicketData.StateId)
                {

                    //Deferred
                    case 1:
                        bTicketApprovalPopup.Enabled = false;
                        bReopenTicketPopup.Enabled = false;
                        bopenTicketPopup.Enabled = false;

                        MessageTxt.Text = "⏳ Ticket Deferred" +
     "  This ticket has been temporarily deferred. " +
     "It will be reviewed again at a later time.";
                        MessageTxt.CssClass = "msg-box msg-info";
                        break;

                    //Complete
                    case 2:
                        bTicketApprovalPopup.Enabled = false;
                        bTicketCancel.Enabled = false;
                        bTicketRejectPopup.Enabled = false;
                        bTicketComplete.Enabled = false;
                        bReopenTicketPopup.Enabled = true;
                        bopenTicketPopup.Enabled = false;

                        MessageTxt.Text = "✅Thank you. This ticket has been completed";
                        MessageTxt.CssClass = "msg-box msg-success";

                        break;

                    //Onhold
                    case 3:
                        bTicketApprovalPopup.Enabled = false;
                        bopenTicketPopup.Enabled = false;
                        MessageTxt.Text = "⏸ Ticket On Hold" +
    "  This ticket is currently on hold awaiting further action or information. " +
    "You will be notified once the ticket status is updated.";
                        MessageTxt.CssClass = "msg-box msg-warning";
                        break;


                    //Resolved
                    case 4:
                        bTicketApprovalPopup.Enabled = false;
                        bTicketCancel.Enabled = false;
                        bTicketRejectPopup.Enabled = false;
                        bTicketComplete.Enabled = false;
                        bReopenTicketPopup.Enabled = true;
                        bopenTicketPopup.Enabled = false;
                        MessageTxt.Text = "🛠 Ticket Resolved"  +
                  "  The issue has been resolved successfully. " +
                  "If the problem persists, you may reopen this ticket.";
                        MessageTxt.CssClass = "msg-box msg-success";
                        break;

                    //Open
                    case 5:
                        bTicketApprovalPopup.Enabled = false;
                        bReopenTicketPopup.Enabled = false;
                        bopenTicketPopup.Enabled = false;
                        bTicketCancel.Enabled = true;
                        bTicketRejectPopup.Enabled = true;
                        bTicketComplete.Enabled = true;
                        bTicketRejectPopup.Enabled = false;

                        break;

                    //In Progress
                    case 6:
                        bTicketApprovalPopup.Enabled = false;
                        bReopenTicketPopup.Enabled = false;
                        bopenTicketPopup.Enabled = false;
                        MessageTxt.Text = "🔄 Ticket In Progress" +
    "  Work on this ticket is currently in progress. " +
    "Please wait until the task is completed or the State is updated.";
                        MessageTxt.CssClass = "msg-box msg-info";
                        break;

                    //Cancel
                    case 7:
                        bTicketCancel.Enabled = false;
                        bTicketRejectPopup.Enabled = false;
                        bTicketComplete.Enabled = false;
                        bTicketApprovalPopup.Enabled = false;
                        bReopenTicketPopup.Enabled = true;
                        bopenTicketPopup.Enabled = false;
                        MessageTxt.Text = "❌ Ticket Canceled" +
    "  This ticket has been canceled and is no longer active. " +
    "If needed, you may reopen the ticket for further action.";
                        MessageTxt.CssClass = "msg-box msg-warning";
                        break;

                    //Reject
                    case 8:
                        bTicketRejectPopup.Enabled = false;
                        bTicketApprovalPopup.Enabled = false;
                        bTicketCancel.Enabled = false;
                        bTicketComplete.Enabled = false;
                        bReopenTicketPopup.Enabled = true;
                        bopenTicketPopup.Enabled = false;
                        MessageTxt.Text = "🚫 Ticket Rejected" +
    "  This ticket has been reviewed and rejected. " +
    "You may reopen the ticket if additional information is required.";
                        MessageTxt.CssClass = "msg-box msg-danger";
                        break;


                    //Draft
                    case 9:
                        bTicketRejectPopup.Enabled = false;
                        bTicketApprovalPopup.Enabled = false;
                        bTicketCancel.Enabled = false;
                        bTicketComplete.Enabled = false;
                        bReopenTicketPopup.Enabled = false;
                        bopenTicketPopup.Enabled = false;
                        MessageTxt.Text = "📝 Ticket Draft" +
      "  This ticket is currently saved as a draft and has not been submitted yet. " +
      "Please complete the required details and submit the ticket when ready.";
                        MessageTxt.CssClass = "msg-box msg-secondary";
                        break;




                    //ReopenTicket
                    case 10:
                        bTicketRejectPopup.Enabled = false;
                        bTicketApprovalPopup.Enabled = false;
                        bTicketCancel.Enabled = false;
                        bTicketComplete.Enabled = false;
                        bReopenTicketPopup.Enabled = false;
                        bopenTicketPopup.Enabled = false;
                        MessageTxt.Text = "🔄 Ticket Reopened Successfully " +
                  " This ticket has been reopened and is now active again. " +
                  "Our team will review it and take the necessary action.";
                        MessageTxt.CssClass = "msg-box msg-warning";
                        break;

                    //Created
                    case 11:

                        bTicketApprovalPopup.Enabled = false;
                        bReopenTicketPopup.Enabled = false;
                        bopenTicketPopup.Enabled = true;
                        bTicketComplete.Enabled = false;

                        break;
                }
            }
            catch (Exception ex)
            {
               /// Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }


        private void UpdateButtonApproval(Guid id)
        {
            try
            {
                var TicketData = _ticketService.GetTicketDataByID(id);

                if (TicketData == null)
                {
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "TicketNotFound",
                        "alert('Warning: Ticket_Id does not exist in Tickets table!!');", true);
                    return;
                }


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
               // Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }


    }
}