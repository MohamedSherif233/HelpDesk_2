using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.BL.Servises
{
   public class DashboardService
    {
        private readonly HelpDesk.DAL.HelpDesk_DbContext _context;
        public DashboardService(HelpDesk.DAL.HelpDesk_DbContext context)
        {
            _context = context;
        }

        public int GetTotalTicketsCount()
        {
            return _context.Tickets.Count();
        }  
        
        public int GetTotalTicketsCompleteCountCompleted()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 2);
        }  
        public int GetTotalTicketsCompleteCountResolved()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 4);
        }   
        public int GetTotalTicketsCompleteCountInProgress()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 6);
        }  
        public int GetTotalTicketsCompleteCountOpen()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 5);
        }   
        public int GetTotalTicketsCompleteCountOnhold()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 3);
        }   
        public int GetTotalTicketsCompleteCountDeferred()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 1);
        }  
        public int GetTotalTicketsCompleteCountCanceled()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 7);
        }
    }
}
