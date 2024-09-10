using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.CORE.DTO
{
    public class TicketReplyingDTO
    {

        public Guid Reply_ID { get; set; }

        public Guid? Ticket_ID { get; set; }

        public string Reply { get; set; }

        public string CreatedBy { get; set; }

     
        public DateTime? CreatedDate { get; set; }

        public Guid? ModifyBy { get; set; }
        public DateTime? ModifyDate { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
