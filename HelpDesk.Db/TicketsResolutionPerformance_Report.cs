using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db
{

    public partial class TicketsResolutionPerformance_Report
    {
        [Key]
        public int ID { get; set; }
        public Guid? Ticket_Id { get; set; }
        public string Ticket_NO { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? StartDate { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? DueDate { get; set; }
        public int? Solving_Days { get; set; }
        public int? More_Than_5_Days { get; set; }
        public int? Year { get; set; }
        public string Quarter { get; set; }

    }
}
