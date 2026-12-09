using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Db
{
    public class TicketAudit
    {
        [Key]
        public int Audit_Id { get; set; } 

        public Guid Ticket_Id { get; set; } 
        public string Ticket_NO { get; set; } 
        public int BID { get; set; } 
        public int DeptId { get; set; } 
        public int ToDeptId { get; set; } 
        public int PriorityId { get; set; } 
        public int CategoryId { get; set; } 
        public int SubCategoryId { get; set; } 
        public int? IssueTypeId { get; set; }

        public int StateId { get; set; } 
        public string Subject { get; set; } 
        public string Description { get; set; } 
        public string DescriptionText { get; set; } 
        public string Notes { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? StartDate { get; set; } 

        [Column(TypeName = "smalldatetime")]
        public DateTime? DueDate { get; set; } 

        public Guid Requestedby { get; set; } 
        public Guid Createdby { get; set; } 

        [Column(TypeName = "smalldatetime")]
        public DateTime? CreatedOn { get; set; } 

        public Guid Modifyby { get; set; } 

        [Column(TypeName = "smalldatetime")]
        public DateTime? ModifyOn { get; set; } 

        public Guid Approvedby { get; set; } 

        [Column(TypeName = "smalldatetime")]
        public DateTime? ApprovedOn { get; set; }
        public bool? IsApproved { get; set; }
        public Guid? Rejectedby { get; set; }

        public DateTime? RejectedOn { get; set; }
        public bool IsDeleted { get; set; } 
        public string ActionType { get; set; } 


        public string ResponseMessage { get; set; }


        [Column(TypeName = "smalldatetime")]
        public DateTime? ResolvedDate { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? AuditDate { get; set; } 

    }
}