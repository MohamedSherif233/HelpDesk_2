using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Db
{
    public class ScheduleTime
    {
        [Key]
        public int ID { get; set; }

        public Guid Ticket_Id { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? StartDate { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? EndDate { get; set; }

        public int? Days { get; set; }
        public int? Hours { get; set; }
        public int? Minutes { get; set; }
        public int? Seconds { get; set; }

        public Guid? Modifyby { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? ModifyOn { get; set; }
    }
}