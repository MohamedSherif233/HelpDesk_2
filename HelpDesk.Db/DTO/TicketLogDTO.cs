using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db.DTO
{
    public class TicketLogDTO
    {
        public DateTime Date { get; set; }
        public string LastState { get; set; }
        public string CurrentState { get; set; }
        public string PerformedBy { get; set; }
        public string Duration { get; set; }
    }
}
