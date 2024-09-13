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
    public partial class NewTicketUserControl : System.Web.UI.UserControl
    {
        private TicketService _ticketService;
        private UploadedFileService _UploadedFileService;
        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza(); 
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA(); 

            _ticketService = new TicketService(context, contextGiza);
            _UploadedFileService = new UploadedFileService(new HelpDesk.Db.Giza());
            LoadCategories();
            BusinessUnitList();
            DepartmentList();
            ToDepartmentList();
            PriorityList();
            UsersList();
            BindUploadedFiles();
            UserIsAuthorized();
            PrintTicket.Enabled = false;
            if (!IsPostBack)
            {
                LoadCategories();
                BusinessUnitList();
                DepartmentList();
                ToDepartmentList();
                PriorityList();
                UsersList();
                BindUploadedFiles();
                UserIsAuthorized();
                PrintTicket.Enabled = false;
                if (Request.QueryString["ID"] != null)
                {
                    Guid ticketID = new Guid(Request.QueryString["ID"]);
                    PopulateInputFields(ticketID);
                    TicketID.Text = ticketID.ToString();
                    BindUploadedFiles();
                    bSave.Enabled = false;
                    Requestedby.Enabled = false;
                    BusinessUnit.Enabled = false;
                    Department.Enabled = false;
                    ToDepartment.Enabled = false;
                    Priority.Enabled = false;
                    ddlCategory.Enabled = false;
                    ddlSubCategory.Enabled = false;
                    Subject.Enabled = false;
                    Notes.Enabled = false;
                    PrintTicket.Enabled = true;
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
        {
            if (HttpContext.Current.User.Identity.IsAuthenticated)
            {
                string username = HttpContext.Current.User.Identity.Name;
                Guid userId = GetUserIdByUsername(username);
                return userId;
            }
            else
            {
                return Guid.Empty; // Return an empty Guid if not authenticated
            }
        }
        private Guid GetUserIdByUsername(string username)
        {
            using (HelpDesk.Db.Giza context = new HelpDesk.Db.Giza())
            {
                var userProfile = context.aspnet_Users.FirstOrDefault(u => u.UserName == username);
                return userProfile?.UserId ?? Guid.Empty; // Return Guid.Empty if user not found
            }
        }
        //------------------------------------------------------------
        protected void PrintTicket_Click(object sender, EventArgs e)
        {
            Response.Redirect("PrintTicket.aspx?id=" + TicketID.Text);
            Response.Redirect("~/TKDetails.aspx?id=" + TicketID.Text);
        }
        private void BusinessUnitList()
        {
            try
            {

                BusinessUnit.DataSource = _ticketService.GetBusinessUnit();
                BusinessUnit.TextField = "BTxt";
                BusinessUnit.ValueField = "BID";
                BusinessUnit.DataBind();
            }
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        private void DepartmentList() 
        {
            try
            {
                Department.DataSource = _ticketService.GetDepartment();
                Department.TextField = "DeptTxt";
                Department.ValueField = "DeptId";
                Department.DataBind();

            }
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }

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
        private void PriorityList()
        {
            try
            {
                Priority.DataSource = _ticketService.GetPriority();
                Priority.TextField = "PriorityTxt";
                Priority.ValueField = "PriorityId";
                Priority.DataBind();

            }
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }
        private void LoadCategories()
        {
            var categories = _ticketService.GetCategories();

            ddlCategory.DataSource = categories;
            ddlCategory.ValueField = "CategoryId";
            ddlCategory.TextField = "CategoryName";
            ddlCategory.DataBind();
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
        }
        //protected void bSave_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //       Guid loggedInUserId = GetLoggedInUserId();

        //        Ticket_NO.Text = _ticketService.GenerateNextTicketNO();
        //        int businessUnit =  Convert.ToInt32(BusinessUnit.SelectedItem.Value);
        //        int department = Convert.ToInt32 (Department.SelectedItem.Value);
        //        int priority = Convert.ToInt32 (Priority.SelectedItem.Value);
        //        int category = Convert.ToInt32 (ddlCategory.SelectedItem.Value);
        //        int supcategory = Convert.ToInt32(ddlSubCategory.SelectedItem.Value);
        //        Guid requestedby;
        //        if (!Guid.TryParse(Requestedby.SelectedItem.Value.ToString(), out requestedby))
        //        {
        //            throw new InvalidCastException("Requestedby value is not a valid Guid.");
        //        }
        //        // Add a new ticket
        //        Guid newID = _ticketService.AddTicket(
        //           Ticket_NO.Text,
        //            businessUnit,
        //            department,
        //            priority,
        //            category,
        //            supcategory,
        //            Subject.Text,
        //            Description.Text,
        //            Notes.Text,
        //            requestedby,
        //            loggedInUserId
        //        );
        //        if (FileUpload.HasFiles)
        //        {
        //            var errorMessages = _UploadedFileService.TicketUploadedFiles(FileUpload.PostedFiles, newID, loggedInUserId);

        //            if (errorMessages.Count > 0)
        //            {
        //                string errorMessage = string.Join("<br>", errorMessages);
        //                ErrorLabel.Text = errorMessage;
        //            }
        //            else
        //            {
        //                SuccessLabel.Text = "Files uploaded successfully!";
        //            }
        //        }
        //        string script = $@"
        //            <script>
        //                Swal.fire({{
        //                    title: 'Success!',
        //                    text: 'Data Was Saved Successfully.',
        //                    icon: 'success',
        //                    showConfirmButton: true,
        //                    timer: 2000
        //                }}).then(function() {{
        //                    window.location.href = 'CreateNewTicket.aspx?ID={newID}';
        //                }});
        //            </script>
        //        ";

        //        Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.Redirect("~/Errorpage.aspx");
        //        Response.Write("An error occurred: " + ex.Message);
        //    }
        //}
        protected void bSave_Click(object sender, EventArgs e)
        {
            try
            {
                Guid loggedInUserId = GetLoggedInUserId();

                Ticket_NO.Text = _ticketService.GenerateNextTicketNO();
                int businessUnit = Convert.ToInt32(BusinessUnit.SelectedItem.Value);
                int department = Convert.ToInt32(Department.SelectedItem.Value);
                int priority = Convert.ToInt32(Priority.SelectedItem.Value);
                int category = Convert.ToInt32(ddlCategory.SelectedItem.Value);
               

                int supcategory;

                var selectedValue = ddlSubCategory.SelectedItem?.Value as string;

                if (string.IsNullOrEmpty(selectedValue))
                {
                    supcategory = 0;
                }
                else
                {
                    supcategory = Convert.ToInt32(selectedValue);
                }



                Guid requestedby;
                if (!Guid.TryParse(Requestedby.SelectedItem.Value.ToString(), out requestedby))
                {
                    throw new InvalidCastException("Requestedby value is not a valid Guid.");
                }

                // Add a new ticket
                Guid newID = _ticketService.AddTicket(
                   Ticket_NO.Text,
                    businessUnit,
                    department,
                    priority,
                    category,
                    supcategory,
                    Subject.Text,
                    Description.Html,
                    Notes.Text,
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

                Page.ClientScript.RegisterStartupScript(this.GetType(), "SweetAlert", script, false);
            }
            catch (Exception ex)
            {
               //    Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
            }

        private void PopulateInputFields(Guid id)
        {
            try
            {
               
                var TicketData = _ticketService.GetTicketDataByID(id);
                Ticket_NO.Text = TicketData.Ticket_NO;
                CreatedBy.Text = TicketData.Createdby;
                CreatedOn.Value = TicketData.CreatedOn;
                Requestedby.Text = TicketData.Requestedby;
                ddlCategory.Text = TicketData.CategoryName;
                ddlSubCategory.Text = TicketData.SubCategoryName;
                BusinessUnit.Text = TicketData.BTxt;
                Department.Text = TicketData.DeptTxt;
                ToDepartment.Text = TicketData.ToDeptTxt;
                Priority.Text = TicketData.PriorityTxt;
                State.Text = TicketData.StateTxt;
                Subject.Text = TicketData.Subject;
                Description.Html = TicketData.Description;
                Notes.Text = TicketData.Notes;
            }
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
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
            catch (Exception ex)
            {
                Response.Redirect("~/Errorpage.aspx");
                Response.Write("An error occurred: " + ex.Message);
            }
        }

        protected void bNew_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/CreateNewTicket.aspx");
        }
    }
}