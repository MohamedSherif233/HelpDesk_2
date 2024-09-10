<<<<<<< HEAD
﻿using HelpDesk.BL.Servises;
=======
﻿using DevExpress.Web;
using DevExpress.Web.ASPxHtmlEditor;
using HelpDesk.BL.Servises;
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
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
            _ticketService = new TicketService(new HelpDesk.Db.Giza());
            _UploadedFileService = new UploadedFileService(new HelpDesk.Db.Giza());
            BusinessUnitList();
<<<<<<< HEAD
            DepartmentList();
            PriorityList();
            StateList();
            TookTime();
            BindCardView();

            FileUpload.Enabled = false;
            if (!IsPostBack)
            {
                if (State.Value != null && State.Value.ToString() == "Canceled")
                {
                    bUpdateTicket.Enabled = false;
                    bTicketComplete.Enabled = false;
                    bTicketCancel.Enabled = false;
                }

                BusinessUnitList();
                DepartmentList();
                PriorityList();
                StateList();
                TookTime();
                BindCardView();

=======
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
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                if (Request.QueryString["ID"] != null)
                {
                    Guid ticketID = new Guid(Request.QueryString["ID"]);
                    PopulateInputFields(ticketID);
<<<<<<< HEAD


=======
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                    TicketID.Text = ticketID.ToString();
                    ASPxFormLayout1.Enabled = true;
                    FileUpload.Enabled = true;
                    BindUploadedFiles();
                    TookTime();
                    BindCardView();
<<<<<<< HEAD

=======
                    BindListBox();
                    UserIsAuthorized();
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                }
            }


        }
<<<<<<< HEAD


        private string GetLoggedInUserFullName()
=======
        private bool UserIsAuthorized()
        {
            if (!HttpContext.Current.User.Identity.IsAuthenticated)
            {
                return false;
            }

            string username = HttpContext.Current.User.Identity.Name;

            using (HelpDesk.Db.Giza context = new HelpDesk.Db.Giza())
            {
                var user = context.aspnet_Users.FirstOrDefault(u => u.UserName == username);
                if (user != null)
                {
                    var roles = _ticketService.GetUsersInRoles()
                                              .Where(ur => ur.UserId == user.UserId)
                                              .Select(ur => ur.RoleId)
                                              .ToList();

                    Guid roleIdToCheck1 = new Guid("abd08f13-90d5-4beb-a247-313855ef62a2");
                    Guid roleIdToCheck2 = new Guid("b37cebad-0c75-44ea-934c-5cd8305dca43");

                    return roles.Contains(roleIdToCheck1) || roles.Contains(roleIdToCheck2);
                }
            }

            return false;
        }
        private Guid GetLoggedInUserId()
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
        {
            if (HttpContext.Current.User.Identity.IsAuthenticated)
            {
                string username = HttpContext.Current.User.Identity.Name;
<<<<<<< HEAD
                string fullName = GetFullNameByUsername(username);
                return fullName;
            }
            else
            {
                return "";
            }
        }
        private string GetFullNameByUsername(string username)
=======
                Guid userId = GetUserIdByUsername(username);
                return userId;
            }
            else
            {
                return Guid.Empty; 
            }
        }
        private Guid GetUserIdByUsername(string username)
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
        {
            using (HelpDesk.Db.Giza context = new HelpDesk.Db.Giza())
            {
                var userProfile = context.aspnet_Users.FirstOrDefault(u => u.UserName == username);
<<<<<<< HEAD
                return userProfile?.FullName ?? username;
            }
        }

        //private void BindCardView()
        //{
        //    try
        //    {
        //        HelpDesk.Db.Giza context = new HelpDesk.Db.Giza();
        //        TicketService ticketService = new TicketService(context);
        //        UploadedFileService uploadedFileService = new UploadedFileService(context);

        //        Guid ticketIdValue;
        //        if (Guid.TryParse(TicketID.Text, out ticketIdValue))
        //        {
        //            List<Replying> repliesData = context.Replyings
        //                .Where(r => r.Ticket_ID == ticketIdValue)
        //                .ToList();

        //            if (repliesData.Count > 0)
        //            {
        //                var replyIds = repliesData.Select(r => r.Reply_ID).ToList();

        //                List<HelpDesk.Db.UploadedFile> uploadedFilesData = context.UploadedFiles
        //                    .Where(u => u.Reply_ID.HasValue && replyIds.Contains(u.Reply_ID.Value))
        //                    .ToList();

        //                var combinedData = from reply in repliesData
        //                                   join uploadedFile in uploadedFilesData
        //                                   on reply.Reply_ID equals uploadedFile.Reply_ID
        //                                   select new
        //                                   {
        //                                       reply.Ticket_ID,
        //                                       reply.Reply_ID,
        //                                       reply.Reply,
        //                                       reply.CreatedDate,
        //                                       uploadedFile.FileName,
        //                                       uploadedFile.HashFileName,
        //                                       uploadedFile.Extension,
        //                                       uploadedFile.filepath,
        //                                       UploadedFileCreatedDate = uploadedFile.CreatedDate
        //                                   };

        //                CardView.DataSource = combinedData.ToList();
        //            }
        //            else
        //            {
        //                CardView.DataSource = null;
        //            }
        //        }
        //        else
        //        {
        //            CardView.DataSource = null;
        //        }

        //        CardView.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log or output the exception details for debugging
        //        Console.WriteLine("Exception: " + ex.Message);
        //    }
        //}



        private void BindCardView()
        {
            HelpDesk.Db.Giza context = new HelpDesk.Db.Giza();
            TicketService ticketService = new TicketService(context);
            Guid ticketIdValue;
            if (Guid.TryParse(TicketID.Text, out ticketIdValue))
            {
                List<Replying> repliesData = context.Replyings
                    .Where(r => r.Ticket_ID == ticketIdValue)
                    .ToList();
=======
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
            BusinessUnit.TextField = "BTxt";
            BusinessUnit.ValueField = "BID";
            BusinessUnit.DataBind();
        }
        private void DepartmentList()
        {
            Department.DataSource = _ticketService.GetDepartment();
            Department.TextField = "DeptTxt";
            Department.ValueField = "DeptId";
            Department.DataBind();
        }
        private void ToDepartmentList()
        {
            try
            {
                ToDepartment.DataSource = _ticketService.GetToDepartment();
                ToDepartment.TextField = "DeptTxt";
                ToDepartment.ValueField = "DeptId";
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

>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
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
<<<<<<< HEAD






        private void BusinessUnitList()
        {
            BusinessUnit.DataSource = _ticketService.GetBusinessUnit();
            BusinessUnit.TextField = "Business_unit";
            BusinessUnit.ValueField = "BU_ID";
            BusinessUnit.DataBind();
        }
        private void DepartmentList()
        {
            Department.DataSource = _ticketService.GetDepartment();
            Department.TextField = "Department_Name";
            Department.ValueField = "Dept_ID";
            Department.DataBind();
        }
        private void PriorityList()
        {
            Priority.DataSource = _ticketService.GetPriority();
            Priority.TextField = "Priority_Name";
            Priority.ValueField = "ID";
            Priority.DataBind();
        }
        private void StateList()
        {
            State.DataSource = _ticketService.GetState();
            State.TextField = "State_Name";
            State.ValueField = "ID";
            State.DataBind();
        }
        private void PopulateInputFields(Guid id)
        {
            var TicketData = _ticketService.GetTicketDataByID(id);
            Ticket_NO.Text = TicketData.Ticket_NO;
            CreatedBy.Text = TicketData.CreatedBy;
            CreatedDate.Value = TicketData.CreatedDate;
            ModifyBy.Text = TicketData.ModifyBy;
            ModifyDate.Value = TicketData.ModifyDate;
            BusinessUnit.Text = TicketData.BusinessUnit;
            Department.Text = TicketData.Department;
            ToDepartment.Text = TicketData.ToDepartment;
            Priority.Text = TicketData.Priority;
            State.Text = TicketData.State;
            Subject.Text = TicketData.Subject;
            Description.Text = TicketData.Description;
            Notes.Text = TicketData.Notes;
            StartDate.Value = TicketData.StartDate;
            DueDate.Value = TicketData.DueDate;
        }
=======
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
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
<<<<<<< HEAD
        

        protected void bReply_Click(object sender, EventArgs e)
        {
            try
            {
                string loggedInUserFullName = GetLoggedInUserFullName();
                Guid ticketGuid = Guid.Parse(TicketID.Text);
                Guid reply_ID = _ticketService.AddReply(ticketGuid, txtReply.Text, loggedInUserFullName);

                Guid? ticket_ID = null;
                if (ReplyFileUpload.HasFiles)
                {
                    if (!string.IsNullOrEmpty(TicketID.Text))
                    {
                        ticket_ID = Guid.Parse(TicketID.Text);

                    }
                    var errorMessages = _UploadedFileService.ReplyUplodeddFiles(ReplyFileUpload.PostedFiles, ticket_ID, reply_ID, loggedInUserFullName);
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
                string script = $@"
                    <script>
                        Swal.fire({{
                            title: 'Success!',
                            text: 'Data Was Saved Successfully.',
                            icon: 'success',
                            showConfirmButton: true,
                            timer: 2000
                        }}).then(function() {{
                            window.location.href = 'TicketDetails.aspx?ID={ticketGuid}';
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



        protected void bUpdateTicket_Click(object sender, EventArgs e)
        {
            try
            {
                string loggedInUserFullName = GetLoggedInUserFullName();

                Guid ticket_ID = new Guid(TicketID.Text);
                string businessUnit = BusinessUnit.SelectedItem.Text;
                string department = Department.SelectedItem.Text;
                string toDepartment = ToDepartment.SelectedItem.Text;
                string priority = Priority.SelectedItem.Text;
                string state = State.SelectedItem.Text;
                string subject = Subject.Text;
                string description = Description.Text;
                string notes = Notes.Text;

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

                _ticketService.UpdateTicket(ticket_ID, businessUnit, department, toDepartment, priority, state,
                    subject, description, notes, startDate, dueDate, loggedInUserFullName);

                //ASPxFormLayout1.Enabled = true;
                // FileUpload.Enabled = true;

                if (FileUpload.HasFiles)
                {
                    // Guid? ticket_ID = null;
                    if (!string.IsNullOrEmpty(TicketID.Text))
                    {
                        ticket_ID = Guid.Parse(TicketID.Text);
                    }

                    var errorMessages = _UploadedFileService.TicketUploadedFiles(FileUpload.PostedFiles, ticket_ID, loggedInUserFullName);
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
                          }}).then(function() {{
                         window.location.href = 'TicketDetails.aspx?ID={ticket_ID}';
                         }});
                       </script>
                     ";

                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);

                //Response.Redirect("~/View/Marketing/CRM/TicketDetails.aspx?ID=" + ticket_ID);

            }

            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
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
                Hours.Text = $"Hours: {hours % 12}"; // Use modulo 12 to get 12-hour format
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
        protected void bTicketComplete_Click(object sender, EventArgs e)
        {
            try
            {
                string loggedInUserFullName = GetLoggedInUserFullName();
                Guid ticket_ID = new Guid(TicketID.Text);
                _ticketService.UpdateTicketToComplete(ticket_ID, loggedInUserFullName);

                string script = $@"
                    <script>
                        Swal.fire({{
                            title: 'Success!',
                            text: 'Ticket completed .',
                            icon: 'success',
                            showConfirmButton: true,
                            timer: 2000
                        }}).then(function() {{
                            window.location.href = 'TicketDetails.aspx?ID={ticket_ID}';
                        }});
                    </script>
                ";

                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
                //Response.Redirect("~/View/Marketing/CRM/TicketDetails.aspx?ID=" + ticket_ID);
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
                string loggedInUserFullName = GetLoggedInUserFullName();
                Guid ticket_ID = new Guid(TicketID.Text);
                _ticketService.UpdateTicketToCancel(ticket_ID, loggedInUserFullName);
                string script = $@"
                    <script>
                        Swal.fire({{
                            title: 'Success!',
                            text: 'Ticket Canceled .',
                            icon: 'warning',
                            showConfirmButton: true,
                            timer: 2000
                        }}).then(function() {{
                            window.location.href = 'TicketDetails.aspx?ID={ticket_ID}';
                        }});
                    </script>
                ";

                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
                //  Response.Redirect("~/View/Marketing/CRM/TicketDetails.aspx?ID=" + ticket_ID);

            }
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }
    }
}
=======
    }
}
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
