using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Db
{
    public class Ratings
    {
        [Key]
        public Guid Rating_id { get; set; }

        public Guid? Ticket_Id { get; set; }
        public Guid? Request_ID { get; set; }
        public int RatingValue { get; set; }
        public Guid? Createdby { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? CreatedOn { get; set; }

        public Guid? Modifyby { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? ModifyOn { get; set; }
    }
}