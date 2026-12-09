using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db
{

    [Table("ReopenTickets")]

    public partial class ReopenTicket
    {
        [Key]
        public int Id { get; set; }
        public Guid Ticket_Id { get; set; }
        public string Ticket_NO { get; set; } 
        public string ReopenTicket_NO { get; set; }
        public Guid CreatedBy { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime CreatedOn { get; set; }
    }
}
