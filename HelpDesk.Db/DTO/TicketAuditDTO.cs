using System;

namespace HelpDesk.Db.DTO
{
    public class TicketAuditDTO
    {
        //public int Audit_Id { get; set; }
        //public Guid Ticket_Id { get; set; }
        //public string Ticket_NO { get; set; }
        //public int BID { get; set; }
        //public string BTxt { get; set; }
        //public int DeptId { get; set; }
        //public string DeptTxt { get; set; }
        //public int ToDeptId { get; set; }
        //public string ToDeptTxt { get; set; }
        //public int PriorityId { get; set; }
        //public string PriorityTxt { get; set; }
        //public int CategoryId { get; set; }
        //public string CategoryName { get; set; }
        //public int SubCategoryId { get; set; }
        //public string SubCategoryName { get; set; }
        //public int StateId { get; set; }
        //public string StateTxt { get; set; }
        //public int IssueTypeId { get; set; }
        //public string IssueTypeName { get; set; }
        //public string Subject { get; set; }
        //public string Description { get; set; }
        //public string DescriptionText { get; set; }
        //public string Notes { get; set; }
        //public DateTime? StartDate { get; set; }
        //public DateTime? DueDate { get; set; }
        //public string Requestedby { get; set; }
        //public string Createdby { get; set; }
        //public DateTime? CreatedOn { get; set; }
        //public string Modifyby { get; set; }
        //public DateTime? ModifyOn { get; set; }
        //public string Approvedby { get; set; }
        //public DateTime? ApprovedOn { get; set; }

        //public string Rejectedby { get; set; }
        //public DateTime? RejectedOn { get; set; }
        //public bool? IsApproved { get; set; }
        //public string Message { get; set; }
        //public DateTime? ResolvedDate { get; set; }

        //public bool IsDeleted { get; set; }
        //public string ActionType { get; set; }
        //public DateTime? AuditDate { get; set; }


        public int Audit_Id { get; set; }
        public Guid Ticket_Id { get; set; }
        public string Ticket_NO { get; set; }
public Guid? Createdby { get; set; }
public Guid? Modifyby { get; set; }
public Guid? Approvedby { get; set; }
public Guid? Rejectedby { get; set; }
public Guid? Requestedby { get; set; }

        public int? BID { get; set; }
        public string BTxt { get; set; }

        public int? DeptId { get; set; }
        public string DeptTxt { get; set; }

        public int? ToDeptId { get; set; }
        public string ToDeptTxt { get; set; }

        public int? PriorityId { get; set; }
        public string PriorityTxt { get; set; }

        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }

        public int? SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }

        public int? StateId { get; set; }
        public string StateTxt { get; set; }

        public int? IssueTypeId { get; set; }
        public string IssueTypeName { get; set; }

        public string Subject { get; set; }
        public string Description { get; set; }
        public string DescriptionText { get; set; }
        public string Notes { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }

        public string RequestedbyTxt { get; set; }
        public string CreatedbyTxt { get; set; }
        public DateTime? CreatedOn { get; set; }

        public string  ModifybyTxt { get; set; }
        public DateTime? ModifyOn { get; set; }

        public string ApprovedbyTxt { get; set; }
        public DateTime? ApprovedOn { get; set; }

        public string RejectedbyTxt { get; set; }
        public DateTime? RejectedOn { get; set; }

        public bool? IsApproved { get; set; }
        public string Message { get; set; }
        public DateTime? ResolvedDate { get; set; }

        public bool IsDeleted { get; set; }
        public string ActionType { get; set; }
        public DateTime? AuditDate { get; set; }
    }
}