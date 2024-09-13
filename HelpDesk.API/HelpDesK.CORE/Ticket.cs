namespace HelpDesk.CORE
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public partial class Ticket
    {
        [Key]
        public Guid Ticket_Id { get; set; }

        [StringLength(100)]
        public string ?Ticket_NO { get; set; }

        public int? BID { get; set; }

        public int? DeptId { get; set; }

        public int? ToDeptId { get; set; }

        public int? PriorityId { get; set; }

        public int? CategoryId { get; set; }

        public int? SubCategoryId { get; set; }

        public int? StateId { get; set; }

        [StringLength(500)]
        public string? Subject { get; set; }
       
        public string? Description { get; set; }  
        public string? DescriptionText { get; set; }

        [StringLength(900)]
        public string? Notes { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? StartDate { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? DueDate { get; set; }


        public Guid Requestedby { get; set; }

        public Guid Createdby { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? CreatedOn { get; set; }

        public Guid? Modifyby { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? ModifyOn { get; set; }
        public Guid? Approvedby { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? ApprovedOn { get; set; }




        public bool? IsDeleted { get; set; }

        public ICollection<AssignTicket> AssignTickets { get; set; }
    }
}
