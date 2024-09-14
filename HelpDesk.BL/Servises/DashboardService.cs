using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace HelpDesk.BL.Servises
{
   public class DashboardService
    {
        private readonly HelpDesk.Db.Giza _context;
        public DashboardService(HelpDesk.Db.Giza context)
        {
            _context = context;
        }

        public int GetTotalTicketsCount()
        {
            return _context.Tickets.Count();
        }
        private Guid GetLoggedInUserId()
        {
            if (HttpContext.Current.User.Identity.IsAuthenticated)
            {
                string username = HttpContext.Current.User.Identity.Name;
                Guid userId = GetUserIdByUsername(username);
                return userId;
            }
            else
            {
                return Guid.Empty;
            }
        }
        private Guid GetUserIdByUsername(string username)
        {
            using (HelpDesk.Db.Membership.Con_GIZA context = new HelpDesk.Db.Membership.Con_GIZA())
            {
                var userProfile = context.aspnet_Users.FirstOrDefault(u => u.UserName == username);
                return userProfile?.UserId ?? Guid.Empty;
            }
        }

        public int GetTotalTicketsCountbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();

            return _context.Tickets.Count(ticket => ticket.Createdby == loggedInUserId);
        }
        public int GetTotalTicketsCompleteCountCompletedbyUserId()
        {
         
            var loggedInUserId = GetLoggedInUserId();

          
            if (loggedInUserId != Guid.Empty)
            {
              
                return _context.Tickets.Count(ticket => ticket.StateId == 2 && ticket.Createdby == loggedInUserId);
            }
            else
            {
              
                return 0;
            }
        }
        public int GetTotalTicketsCompleteCountResolvedbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Tickets.Count(ticket => ticket.StateId == 4 && ticket.Createdby == loggedInUserId);
            }
            else
            {
              
                return 0;
            }
        }
        public int GetTotalTicketsCompleteCountInProgressbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Tickets.Count(ticket => ticket.StateId == 6 && ticket.Createdby == loggedInUserId);
            }
            else
            {

                return 0;
            }
        }
        public int GetTotalTicketsCompleteCountOpenbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Tickets.Count(ticket => ticket.StateId == 5 && ticket.Createdby == loggedInUserId);
            }
            else
            {

                return 0;
            }
        }
        public int GetTotalTicketsCompleteCountOnholdbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Tickets.Count(ticket => ticket.StateId == 3 && ticket.Createdby == loggedInUserId);
            }
            else
            {

                return 0;
            }
        }
        public int GetTotalTicketsCompleteCountDeferredbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Tickets.Count(ticket => ticket.StateId == 1 && ticket.Createdby == loggedInUserId);
            }
            else
            {

                return 0;
            }
        }
        public int GetTotalTicketsCompleteCountCanceledbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Tickets.Count(ticket => ticket.StateId == 7 && ticket.Createdby == loggedInUserId);
            }
            else
            {

                return 0;
            }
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
