using DevExpress.Web.ASPxHtmlEditor;
using HelpDesk.BL.Servises;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace HelpDesk_v1
{
    public partial class PrintTicket : System.Web.UI.Page
    {
        private TicketService _ticketService;
        private UploadedFileService _UploadedFileService;

        protected void Page_Load(object sender, EventArgs e)
        {
            var context = new HelpDesk.Db.Giza();
            var contextGiza = new HelpDesk.Db.Membership.Con_GIZA();

            _ticketService = new TicketService(context, contextGiza);
            _UploadedFileService = new UploadedFileService(new HelpDesk.Db.Giza());

            TookTime();
            BindCardView();
            BindListBox();

            if (!IsPostBack)
            {
                TookTime();
                BindCardView();
                BindListBox();

                if (Request.QueryString["ID"] != null)
                {
                    Guid ticketID = new Guid(Request.QueryString["ID"]);
                    PopulateInputFields(ticketID);
                    TicketID.Text = ticketID.ToString();
                    ASPxFormLayout1.Enabled = true;
                    BindUploadedFiles();
                    TookTime();
                    BindCardView();
                    BindListBox();
                }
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

        //------------------------------------------------------------
        protected void PrintTicket_Click(object sender, EventArgs e)
        {
            Response.Redirect("PrintTicket.aspx?id=" + TicketID.Text);
        }

        //private void UsersList()
        //{
        //    try
        //    {
        //        Requestedby.DataSource = _ticketService.GetUsers();
        //        Requestedby.TextField = "FullName";
        //        Requestedby.ValueField = "UserId";
        //        Requestedby.DataBind();
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.Redirect("~/Errorpage.aspx");
        //        Response.Write("An error occurred: " + ex.Message);
        //    }
        //}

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
                Ticket_ID.Text = TicketData.Ticket_Id.ToString();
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
                DateTime StartDateTxtt;
                if (DateTime.TryParse(TicketData.StartDate.ToString(), out StartDateTxtt))
                {
                    StartDateTxt.Value = StartDateTxtt.ToString("dd/MM/yyyy hh:mm:ss tt");
                }
                else
                {
                    StartDateTxt.Value = "N/A";
                }
                DueDate.Value = TicketData.DueDate;
                DateTime DueDateTxtt;
                if (DateTime.TryParse(TicketData.DueDate.ToString(), out DueDateTxtt))
                {
                    DueDateTxt.Value = DueDateTxtt.ToString("dd/MM/yyyy hh:mm:ss tt");
                }
                else
                {
                    DueDateTxt.Value = "N/A";
                }
                BusinessUnit.Text = TicketData.BTxt;
                Department.Text = TicketData.DeptTxt;
                ToDepartment.Text = TicketData.ToDeptTxt;
                Priority.Text = TicketData.PriorityTxt;
                State.Text = TicketData.StateTxt;
                categoryTxt.Text = TicketData.CategoryName;
                SubCategoryTxt.Text = TicketData.SubCategoryName;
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
                //Description.Html = TicketData.Description;
                //Description.ActiveView = HtmlEditorView.Preview;
                litDescription.Text = TicketData.Description;

                DescriptionTxt.Text = TicketData.DescriptionText;
                LitNotes.Text = TicketData.Notes;
                StartDateForLeadtime.Value = TicketData.LeadTimeStartDate;
                EndDateForLeadtime.Value = TicketData.LeadTimeEndDate;
                LeadtimeDays.Text = TicketData.LeadTimeDays.ToString();
                LeadtimeHours.Text = TicketData.LeadTimeHours.ToString();
                LeadtimeMinutes.Text = TicketData.LeadTimeMinutes.ToString();
                LeadtimeSeconds.Text = TicketData.LeadTimeSeconds.ToString();
                ReopenTicketNOTxt.Text = TicketData.ReopenTicket_NO;

            }
            catch (Exception ex)
            {
//                 Response.Write("An error occurred: " + ex.Message);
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
                    .Where(file => file.Ticket_ID == bifidValue && file.FileCategory == 1)
                    .ToList();

                GridViewFiles.DataSource = uploadedFiles;
                GridViewFiles.DataBind();
            }
        }
    }
}