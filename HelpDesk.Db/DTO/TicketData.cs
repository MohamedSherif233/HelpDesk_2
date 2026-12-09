using System;
using System.Collections.Generic;

namespace HelpDesk.Db.DTO
{
    public class TicketDataDTO
    {
        public Guid Ticket_Id { get; set; }
        public string Ticket_NO { get; set; }
        public string ReopenTicket_NO { get; set; }

        public string Createdby { get; set; }

        public string Approvedby { get; set; }

        public string Requestedby { get; set; }

        public string Modifyby { get; set; }
        public string Rejectedby { get; set; }

        public DateTime? CreatedOn { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ModifyOn { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public DateTime? RejectedOn { get; set; }

        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public int BID { get; set; }
        public string BTxt { get; set; }
        public int DeptId { get; set; }
        public string DeptTxt { get; set; }

        public int ToDeptId { get; set; }
        public string ToDeptTxt { get; set; }

        public int PriorityId { get; set; }
        public string PriorityTxt { get; set; }
        public int? StateId { get; set; }
        public string StateTxt { get; set; }
        public int IssueTypeId { get; set; }
        public string IssueTypeName { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string DescriptionText { get; set; }
        public string Notes { get; set; }
        public string AssignTo { get; set; }
        public bool? IsApproved { get; set; }
        public string Message { get; set; }

        public List<string> AssignedUsers { get; set; }

        public string AssignedUsersDisplay
        {
            get
            {
                return AssignedUsers != null ? string.Join(" & ", AssignedUsers) : "N/A";
            }
        }

        public DateTime? LeadTimeStartDate { get; set; }
        public DateTime? LeadTimeEndDate { get; set; }
        public int? LeadTimeDays { get; set; }
        public int? LeadTimeHours { get; set; }
        public int? LeadTimeMinutes { get; set; }
        public int? LeadTimeSeconds { get; set; }
    }
}