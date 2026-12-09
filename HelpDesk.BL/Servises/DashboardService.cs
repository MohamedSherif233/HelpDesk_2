using System;
using System.Linq;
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

        //Tickets

        public int GetTotalTicketsCount()
        {
            return _context.Tickets.Count(ticket => ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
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

            return _context.Tickets.Count(ticket => ticket.Createdby == loggedInUserId && ticket.Createdby == loggedInUserId && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalTicketsCompleteCountCompletedbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();

            if (loggedInUserId != Guid.Empty)
            {
                return _context.Tickets.Count(ticket => ticket.StateId == 2 && ticket.Createdby == loggedInUserId && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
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
                return _context.Tickets.Count(ticket => ticket.StateId == 4 && ticket.Createdby == loggedInUserId && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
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
                return _context.Tickets.Count(ticket => ticket.StateId == 6 && ticket.Createdby == loggedInUserId && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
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
                return _context.Tickets.Count(ticket => ticket.StateId == 5 && ticket.Createdby == loggedInUserId && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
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
                return _context.Tickets.Count(ticket => ticket.StateId == 3 && ticket.Createdby == loggedInUserId && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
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
                return _context.Tickets.Count(ticket => ticket.StateId == 1 && ticket.Createdby == loggedInUserId && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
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
                return _context.Tickets.Count(ticket => ticket.StateId == 7 && ticket.Createdby == loggedInUserId && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
            }
            else
            {
                return 0;
            }
        }

        public int GetTotalTicketsCompleteCountRejectedbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Tickets.Count(ticket => ticket.StateId == 8 && ticket.Createdby == loggedInUserId && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
            }
            else
            {
                return 0;
            }
        }

        public int GetTotalTicketsCompleteCountReopenTicketbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Tickets.Count(ticket => ticket.StateId == 10 && ticket.Createdby == loggedInUserId && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
            }
            else
            {
                return 0;
            }
        }

        public int GetTotalTicketsCompleteCountCreatedbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Tickets.Count(ticket => ticket.StateId == 11 && ticket.Createdby == loggedInUserId && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
            }
            else
            {
                return 0;
            }
        }

        public int GetTotalTicketsCompleteCountCompleted()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 2 && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalTicketsCompleteCountResolved()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 4 && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalTicketsCompleteCountInProgress()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 6 && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalTicketsCompleteCountOpen()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 5 && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalTicketsCompleteCountOnhold()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 3 && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalTicketsCompleteCountDeferred()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 1 && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalTicketsCompleteCountCanceled()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 7 && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalTicketsCompleteCountRejected()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 8 && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
        }


        public int GetTotalTicketsCompleteCountReopenTicket()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 10 && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
        }


        public int GetTotalTicketsCompleteCountCreated()
        {
            return _context.Tickets.Count(ticket => ticket.StateId == 11 && ticket.CreatedOn.HasValue && ticket.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        //Requests

        public int GetTotalRequestsCount()
        {
            return _context.Requests.Count(request => request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalRequestsCompleteCountCompleted()
        {
            return _context.Requests.Count(request => request.StateId == 2 && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalRequestsCompleteCountResolved()
        {
            return _context.Requests.Count(request => request.StateId == 4 && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalRequestsCompleteCountInProgress()
        {
            return _context.Requests.Count(request => request.StateId == 6 && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalRequestsCompleteCountOpen()
        {
            return _context.Requests.Count(request => request.StateId == 5 && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year) ;
        }

        public int GetTotalRequestsCompleteCountOnhold()
        {
            return _context.Requests.Count(request => request.StateId == 3 && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalRequestsCompleteCountDeferred()
        {
            return _context.Requests.Count(request => request.StateId == 1 && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalRequestsCompleteCountCanceled()
        {
            return _context.Requests.Count(request => request.StateId == 7 && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalRequestsCompleteCountRejected()
        {
            return _context.Requests.Count(request => request.StateId == 8 && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
        }


        public int GetTotalRequestsCountbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();

            return _context.Requests.Count(request => request.Createdby == loggedInUserId && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
        }

        public int GetTotalRequestsCompleteCountCompletedbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();

            if (loggedInUserId != Guid.Empty)
            {
                return _context.Requests.Count(request => request.StateId == 2 && request.Createdby == loggedInUserId && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
            }
            else
            {
                return 0;
            }
        }

        public int GetTotalRequestsCompleteCountResolvedbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Requests.Count(request => request.StateId == 4 && request.Createdby == loggedInUserId && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
            }
            else
            {
                return 0;
            }
        }

        public int GetTotalRequestsCompleteCountInProgressbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Requests.Count(request => request.StateId == 6 && request.Createdby == loggedInUserId && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
            }
            else
            {
                return 0;
            }
        }

        public int GetTotalRequestsCompleteCountOpenbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Requests.Count(request => request.StateId == 5 && request.Createdby == loggedInUserId && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
            }
            else
            {
                return 0;
            }
        }

        public int GetTotalRequestsCompleteCountOnholdbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Requests.Count(request => request.StateId == 3 && request.Createdby == loggedInUserId && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
            }
            else
            {
                return 0;
            }
        }

        public int GetTotalRequestsCompleteCountDeferredbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Requests.Count(request => request.StateId == 1 && request.Createdby == loggedInUserId && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year) ;
            }
            else
            {
                return 0;
            }
        }

        public int GetTotalRequestsCompleteCountCanceledbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Requests.Count(request => request.StateId == 7 && request.Createdby == loggedInUserId && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
            }
            else
            {
                return 0;
            }
        }

        public int GetTotalRequestsCompleteCountRejectedbyUserId()
        {
            var loggedInUserId = GetLoggedInUserId();
            if (loggedInUserId != Guid.Empty)
            {
                return _context.Requests.Count(request => request.StateId == 8 && request.Createdby == loggedInUserId && request.CreatedOn.HasValue && request.CreatedOn.Value.Year == DateTime.Now.Year);
            }
            else
            {
                return 0;
            }
        }
    }
}