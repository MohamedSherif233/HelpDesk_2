using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.CORE.DTO
{
    public class AssignTicketDTO
    {
        public int AssignTicketId { get; set; }
        public int TicketId { get; set; }
        public string FullName { get; set; }
        // Add other properties as needed
    }
}
