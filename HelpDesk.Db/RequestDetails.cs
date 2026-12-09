using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Db
{
    [Table("RequestDetails")]
    public class RequestDetails
    {
        [Key]
        public Guid RequestDetail_ID { get; set; }

        public Guid Request_ID { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        [StringLength(900)]
        public string Note { get; set; }

        public int StateId { get; set; }

        public Guid? Createdby { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? CreatedOn { get; set; }

        public Guid? Modifyby { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? ModifyOn { get; set; }

        public bool IsDone { get; set; }

        public bool? IsDeleted { get; set; }
    }
}