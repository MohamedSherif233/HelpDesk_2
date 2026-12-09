using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Db
{
    [Table("RequestType")]
    public class RequestType
    {
        [Key]
        public int RequestTypeId { get; set; }

        public string RequestTypeName { get; set; }
        public string Description { get; set; }
        public bool? IsActive { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? CreatedOn { get; set; }

        public Guid? CreatedBy { get; set; }

        [NotMapped] 
        public string CreatedByFullName { get; set; }
    }
}