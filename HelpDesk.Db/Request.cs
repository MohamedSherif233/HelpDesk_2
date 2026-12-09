using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Db
{
    [Table("Requests")]
    public class Request
    {
        [Key]
        public Guid Request_ID { get; set; }

        public string RequestNO { get; set; }
        public int RequestTypeId { get; set; }
        public string RequestTitle { get; set; }
        public string Description { get; set; }
        public string Notes { get; set; }
        public int StateId { get; set; }
        public int PriorityId { get; set; }
        public Guid? Requestedby { get; set; }

        public Guid? Createdby { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? CreatedOn { get; set; }

        public Guid? Modifyby { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? ModifyOn { get; set; }
        public Guid? Approvedby { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? ApprovedOn { get; set; }


        public Guid? Rejectedby { get; set; }
        [Column(TypeName = "smalldatetime")]
        public DateTime? RejectedOn { get; set; }

        public bool? IsApproved { get; set; }
        public bool IsDeleted { get; set; }
    }
}