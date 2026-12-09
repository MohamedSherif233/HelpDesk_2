using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HelpDesk_v1.UserControl
{
    public partial class CreateNewTKUC : System.Web.UI.UserControl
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
            ToDepartmentList();
            IssueTypesList();
            UsersList();
            BindUploadedFiles();
            categoryList();

            bSendTicket.Enabled = false;

            bPrintTicket.Enabled = false;
            if (!IsPostBack)
            {

                MessageTxt.Visible = false;

                if (!UserIsAuthorized())
                {
                    Response.Redirect("~/AccessDenied.aspx");

                }
                BusinessUnitList();
                DepartmentList();
                ToDepartmentList();
                UsersList();
                BindUploadedFiles();
                categoryList();
                IssueTypesList();

                bSendTicket.Enabled = false;
                bPrintTicket.Enabled = false;
                if (Request.QueryString["ID"] != null)
                {
                    Guid ticketID = new Guid(Request.QueryString["ID"]);
                    PopulateInputFields(ticketID);
                    TxtTicketID.Text = ticketID.ToString();
                    TicketIDTxt.Text = ticketID.ToString();
                    BindUploadedFiles();
                    categoryList();
                    IssueTypesList();
                    bSave.Enabled = false;
                    RequestedbyLst.Enabled = false;
                    BusinessUnitLst.Enabled = false;
                    DepartmentLst.Enabled = false;
                    ToDepartmentLst.Enabled = false;
                    PriorityLst.Enabled = false;
                    categoryLst.Enabled = false;
                    SubCategoryLst.Enabled = false;
                    IssueTypeLst.Enabled = false;
                    SubjectTxt.Enabled = false;
                    NotesTxt.Enabled = false;
                    DescriptionTxt.Enabled = false;
                    bPrintTicket.Enabled = true;
                    bSendTicket.Enabled = true;
                    UpdateButtonStatesBasedOnTicket(ticketID);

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
//                 Response.Write("An error occurred: " + ex.Message);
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
                SubCategoryLst.TextField = "SubCategoryName";
                SubCategoryLst.ValueField = "SubCategoryId";
                SubCategoryLst.DataBind();
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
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
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }
       

        private void BusinessUnitList()
        {
            try
            {
                BusinessUnitLst.DataSource = _ticketService.GetBusinessUnit();
                BusinessUnitLst.TextField = "DSC";
                BusinessUnitLst.ValueField = "BID";
                BusinessUnitLst.DataBind();
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        private void DepartmentList()
        {
            try
            {
                DepartmentLst.DataSource = _ticketService.GetDepartment();
                DepartmentLst.TextField = "DepartmentName";
                DepartmentLst.ValueField = "DepartmentID";
                DepartmentLst.DataBind();
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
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
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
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
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

    

        protected void bSave_Click(object sender, EventArgs e)
        {
            try
            {
                ReplaceDescriptionHtmlEditorToText();   
                Guid loggedInUserId = GetLoggedInUserId();
                string loggedInUserFullName = GetFullNameByUserId(loggedInUserId);

                TicketNOTxt.Text = _ticketService.GenerateNextTicketNO();
                int businessUnit = Convert.ToInt32(BusinessUnitLst.SelectedItem.Value);
                int department = Convert.ToInt32(DepartmentLst.SelectedItem.Value);
                int priority = Convert.ToInt32(PriorityLst.SelectedItem.Value);
                int category = categoryLst.SelectedItem != null && !string.IsNullOrEmpty(categoryLst.SelectedItem.Value?.ToString())
                   ? Convert.ToInt32(categoryLst.SelectedItem.Value)
                   : 0;

                int subcategory = SubCategoryLst.SelectedItem != null && !string.IsNullOrEmpty(SubCategoryLst.SelectedItem.Value?.ToString())
                                  ? Convert.ToInt32(SubCategoryLst.SelectedItem.Value)
                                  : 0;
                int IssueType = Convert.ToInt32(IssueTypeLst.SelectedItem.Value);
                string description = DescriptionTxt.Html;
                string descriptiontext = DescriptionTextOutput.Text;

                Guid requestedby;
                if (!Guid.TryParse(RequestedbyLst.SelectedItem.Value.ToString(), out requestedby))
                {
                    throw new InvalidCastException("Requestedby value is not a valid Guid.");
                }
                Guid newID = _ticketService.AddTicket(
                    TicketNOTxt.Text,
                    businessUnit,
                    department,
                    priority,
                    category,
                    subcategory,
                    IssueType,
                    SubjectTxt.Text,
                    description,
                    descriptiontext,
                    NotesTxt.Text,
                    requestedby,
                    loggedInUserId
                );

                if (FileUpload.HasFiles)
                {
                    var errorMessages = _UploadedFileService.TicketUploadedFiles(FileUpload.PostedFiles, newID, loggedInUserId);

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

                // Get the current page name
                string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);

                // Build the redirect URL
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

                string GetFullNameByUserId(Guid userId)
                {
                    using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
                    {
                        var userInfo = context.UsersInfoes.FirstOrDefault(u => u.UserId == userId);
                        return userInfo?.FullName ?? "Unknown User";
                    }
                }
                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);

                PopulateInputFields(newID);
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
                var TicketData = _ticketService.GetTicketDataByID(id);

                TicketIDTxt.Text = TicketData.Ticket_Id.ToString();
                TicketNOTxt.Text = TicketData.Ticket_NO;
                CreatedByTxt.Text = TicketData.Createdby;
                DateTime createdOnDate = DateTime.Parse(TicketData.CreatedOn.ToString());
                CreatedOnTxt.Text = createdOnDate.ToString("dd/MM/yyyy hh:mm:ss tt");
                RequestedbyLst.Text = TicketData.Requestedby;
                categoryLst.Text = TicketData.CategoryName;
                SubCategoryLst.Text = TicketData.SubCategoryName;
                IssueTypeLst.Text = TicketData.IssueTypeName;
                BusinessUnitLst.Text = TicketData.BTxt;
                DepartmentLst.Text = TicketData.DeptTxt;
                ToDepartmentLst.Text = TicketData.ToDeptTxt;
                PriorityLst.Text = TicketData.PriorityTxt;
                StateTxt.Text = TicketData.StateTxt;
                SubjectTxt.Text = TicketData.Subject;
                DescriptionTxt.Html = TicketData.Description;
                NotesTxt.Text = TicketData.Notes;
                MessageTxt.Text = TicketData.Message;
                UpdateButtonStatesBasedOnTicket(id);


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
                    if (Guid.TryParse(TxtTicketID.Text, out Guid parsedBIFID))
                    {
                        var uploadedFiles = context.UploadedFiles
                            .Where(file => file.Ticket_ID == parsedBIFID)
                            .ToList();
                        GridViewFiles.KeyFieldName = "UploadedFileID";
                        GridViewFiles.DataSource = uploadedFiles;
                        GridViewFiles.DataBind();
                    }
                    else
                    {
                        GridViewFiles.DataSource = null;
                        GridViewFiles.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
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
        protected void bSendTicket_Click(object sender, EventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();
                string loggedInUserFullName = GetFullNameByUserId(loggedInUserId);

                Guid ticket_ID = new Guid(TxtTicketID.Text);
                _ticketService.SendTicket(ticket_ID);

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

                PopulateInputFields(ticket_ID);
                bPrintTicket.Enabled = true;

            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        private void UpdateButtonStatesBasedOnTicket(Guid id)
        {

            var TicketData = _ticketService.GetTicketDataByID(id);

            switch (TicketData.StateId)
            {

                //Open
                case 5:
                    bSendTicket.Enabled = false;
                    bSave.Enabled = false;
                    break;


                //Created
                case 11:
                    bSave.Enabled = false;
                    bSendTicket.Enabled = false;
                    MessageTxt.Visible = true;
                    break;

            }

        }
    }
}