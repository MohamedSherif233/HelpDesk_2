using DevExpress.Web;
using DevExpress.Web.ASPxHtmlEditor;
using HelpDesk.BL.Servises;
using HelpDesk.Db;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class TicketDetailsUserControl : System.Web.UI.UserControl
    {
        private TicketService _ticketService;
        private UploadedFileService _UploadedFileService;
        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();

            // Pass both instances to the TicketService constructor
            _ticketService = new TicketService(context, contextGiza);
            _UploadedFileService = new UploadedFileService(new HelpDesk.Db.Giza());
            BusinessUnitList();
            LoadCategories();
            UsersList();
            DepartmentList();
            PriorityList();
            TookTime();
            ToDepartmentList();
            BindCardView();
            BindListBox();
            UserIsAuthorized();
            if (!IsPostBack)
            {
                LoadCategories();
                UsersList();
                BusinessUnitList();
                DepartmentList();
                ToDepartmentList();
                PriorityList();
                TookTime();
                BindCardView();
                UserIsAuthorized();
                BindListBox();
                if (Request.QueryString["ID"] != null)
                {
                    Guid ticketID = new Guid(Request.QueryString["ID"]);
                    PopulateInputFields(ticketID);
                    TicketID.Text = ticketID.ToString();
                    ASPxFormLayout1.Enabled = true;
                    FileUpload.Enabled = true;
                    BindUploadedFiles();
                    TookTime();
                    BindCardView();
                    BindListBox();
                    UserIsAuthorized();
                }
            }


        }
        private bool UserIsAuthorized()
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated)
            {
                return false;
            }

            string username = HttpContext.Current.User.Identity.Name;

            using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
            {
                var user = context.aspnet_Users.FirstOrDefault(u => u.UserName == username);
                if (user != null)
                {
                    var roles = _ticketService.GetUsersInRolesDBGIZA()
                                              .Where(ur => ur.UserId == user.UserId)
                                              .Select(ur => ur.RoleId)
                                              .ToList();

                    Guid roleIdToCheck1 = new Guid("b33af43a-fe47-48bb-8904-13c365a61e59");
                    Guid roleIdToCheck2 = new Guid("c70d8a2e-125b-45f9-a767-4d5e259b0551");

                    return roles.Contains(roleIdToCheck1) || roles.Contains(roleIdToCheck2);
                }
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
            using (HelpDesk.Db.Giza context = new HelpDesk.Db.Giza())
            {
                var userProfile = context.aspnet_Users.FirstOrDefault(u => u.UserName == username);
                return userProfile?.UserId ?? Guid.Empty; 
            }
        }
        //------------------------------------------------------------
        protected void PrintTicket_Click(object sender, EventArgs e)
        {
            Response.Redirect("PrintTicket.aspx?id="+TicketID.Text);
        }
        private void BusinessUnitList()
        {
            BusinessUnit.DataSource = _ticketService.GetBusinessUnit();
            BusinessUnit.TextField = "DSC";
            BusinessUnit.ValueField = "BID";
            BusinessUnit.DataBind();
        }
        private void DepartmentList()
        {
            Department.DataSource = _ticketService.GetDepartment();
            Department.TextField = "DepartmentName";
            Department.ValueField = "DepartmentID";
            Department.DataBind();
        }
        private void ToDepartmentList()
        {
            try
            {
                ToDepartment.DataSource = _ticketService.GetToDepartment();
                ToDepartment.TextField = "DepartmentName";
                ToDepartment.ValueField = "DepartmentID";
                ToDepartment.DataBind();

            }
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        private void PriorityList()
        {
            Priority.DataSource = _ticketService.GetPriority();
            Priority.TextField = "PriorityTxt";
            Priority.ValueField = "Priorityid";
            Priority.DataBind();
        }
        private void UsersList()
        {
            try
            {
                Requestedby.DataSource = _ticketService.GetUsers();
                Requestedby.TextField = "FullName";
                Requestedby.ValueField = "UserId";
                Requestedby.DataBind();

            }
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        private void BindListBox()
        {
            Guid ticketId;

            if (Guid.TryParse(TicketID.Text, out ticketId))
            {
                var tickets = _ticketService.GetAssignedTickets(ticketId);
                AssignToListBox.DataSource = tickets;
                AssignToListBox.TextField = "FullName";
                AssignToListBox.ValueField = "AssignTicketId";
                AssignToListBox.DataBind();
            }
            else
            {
                //Response.Redirect("~/Errorpage.aspx");
                //Response.Write("An error occurred: " + ex.Message);
            }
        }
        private void LoadCategories()
        {
            var categories = _ticketService.GetCategories();

            ddlCategory.DataSource = categories;
            ddlCategory.ValueField = "CategoryId";
            ddlCategory.TextField = "CategoryName";
            ddlCategory.DataBind();

            ddlCategory.Items.Insert(0, new ListEditItem("--Select Category--", 0));
        }
        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedCategoryId = Convert.ToInt32(ddlCategory.Value);
            LoadSubCategories(selectedCategoryId);
        }
        private void LoadSubCategories(int categoryId)
        {
            var subCategories = _ticketService.GetSubCategories(categoryId);

            ddlSubCategory.DataSource = subCategories;
            ddlSubCategory.ValueField = "SubCategoryId";
            ddlSubCategory.TextField = "SubCategoryName";
            ddlSubCategory.DataBind();

            ddlSubCategory.Items.Insert(0, new ListEditItem("--Select SubCategory--", 0));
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
                Ticket_NO.Text = TicketData.Ticket_NO;
                CreatedBy.Text = TicketData.Createdby;
                DateTime createdOnDate = DateTime.Parse(TicketData.CreatedOn.ToString());
                CreatedOn.Text = createdOnDate.ToString("dd/MM/yyyy hh:mm:ss tt");
                ModifyBy.Text = TicketData.Modifyby;
                DateTime modifyOnDate;
                if (DateTime.TryParse(TicketData.ModifyOn.ToString(), out modifyOnDate))
                {
                    ModifyOn.Value = modifyOnDate.ToString("dd/MM/yyyy hh:mm:ss tt");
                }
                else
                {
                    ModifyOn.Value = "N/A";
                }
                Requestedby.Text = TicketData.Requestedby;
                StartDate.Value = TicketData.StartDate;
                DueDate.Value = TicketData.DueDate;
                BusinessUnit.Text = TicketData.BTxt;
                Department.Text = TicketData.DeptTxt;
                ToDepartment.Text = TicketData.ToDeptTxt;
                Priority.Text = TicketData.PriorityTxt;
                State.Text = TicketData.StateTxt;
                Approvedby.Text = TicketData.Approvedby;
                DateTime approvedOnDate;
                if (DateTime.TryParse(TicketData.ApprovedOn.ToString(), out approvedOnDate))
                {
                    ApprovedOn.Value = approvedOnDate.ToString("dd/MM/yyyy hh:mm:ss tt");
                }
                else
                {
                    ApprovedOn.Value = "N/A";
                }
                Subject.Text = TicketData.Subject;
                Description.Html = TicketData.Description;
                Description.ActiveView = HtmlEditorView.Preview;
                Notes.Text = TicketData.Notes;

                int categoryId = GetCategoryIdByName(TicketData.CategoryName);

                if (categoryId != 0)
                {
                    ddlCategory.Value = categoryId.ToString();

                    LoadSubCategories(categoryId);

                    int subCategoryId = GetSubCategoryIdByName(TicketData.SubCategoryName, categoryId);

                    if (subCategoryId != 0)
                    {
                        ddlSubCategory.Value = subCategoryId.ToString();
                    }
                    else
                    {
                        ddlSubCategory.Items.Clear();
                        ddlSubCategory.Items.Insert(0, new ListEditItem("--Select SubCategory--", 0));
                    }
                }
                else
                {
                    ddlSubCategory.Items.Clear();
                    ddlSubCategory.Items.Insert(0, new ListEditItem("--Select SubCategory--", 0));
                }

            }
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        protected void bTicketCancel_Click(object sender, EventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                Guid ticket_ID = new Guid(TicketID.Text);
                _ticketService.UpdateTicketToCancel(ticket_ID, loggedInUserId);
                string script = $@"
                    <script>
                        Swal.fire({{
                            title: 'Success!',
                            text: 'Ticket Canceled .',
                            icon: 'warning',
                            showConfirmButton: true,
                            timer: 2000
                        }}).then(function() {{
                            window.location.href = 'TKDetails.aspx?ID={ticket_ID}';
                        }});
                    </script>
                ";

                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
            }
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        protected void bTicketComplete_Click(object sender, EventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                Guid ticket_ID = new Guid(TicketID.Text);
                _ticketService.UpdateTicketToComplete(ticket_ID, loggedInUserId);

                string script = $@"
                            <script>
                                Swal.fire({{
                                    title: 'Success!',
                                    text: 'Ticket completed .',
                                    icon: 'success',
                                    showConfirmButton: true,
                                    timer: 2000
                                }}).then(function() {{
                                    window.location.href = 'TKDetails.aspx?ID={ticket_ID}';
                                }});
                            </script>
                        ";

                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
            }
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        protected void bReply_Click(object sender, EventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                Guid ticketGuid = Guid.Parse(TicketID.Text);
                Guid reply_ID = _ticketService.AddReply(ticketGuid, txtReply.Text, loggedInUserId);

                Guid? ticket_ID = null;
                if (ReplyFileUpload.HasFiles)
                {
                    if (!string.IsNullOrEmpty(TicketID.Text))
                    {
                        ticket_ID = Guid.Parse(TicketID.Text);

                    }
                    var errorMessages = _UploadedFileService.ReplyUplodeddFiles(ReplyFileUpload.PostedFiles, ticket_ID, reply_ID, loggedInUserId);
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
                BindCardView();
            }


            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        private void BindCardView()
        {
            Guid ticketIdValue;

            if (Guid.TryParse(TicketID.Text, out ticketIdValue))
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
                if (Guid.TryParse(TicketID.Text, out Guid parsedBIFID))
                {
                    bifidValue = parsedBIFID;
                }

                var uploadedFiles = context.UploadedFiles
                    .Where(file => file.Ticket_ID == bifidValue)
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
                Guid ticket_ID = new Guid(TicketID.Text);
                int stateId = 0;
                _ticketService.TicketApproval(ticket_ID, loggedInUserId, stateId);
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
                }}).then(function() {{
                    window.location.href = '{redirectUrl}';
                }});
            </script>
        ";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
            }
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }
    }
}
