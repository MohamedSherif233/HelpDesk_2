using HelpDesk.Db;
using HelpDesk.Db.DTO;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;

namespace HelpDesk.BL.Servises
{
    public class RequestService
    {
        private readonly HelpDesk.Db.Giza _context;
        private readonly HelpDesk.Db.Membership.Con_GIZA _contextGiza;

        public RequestService(HelpDesk.Db.Giza context, HelpDesk.Db.Membership.Con_GIZA con_GIZA)
        {
            _context = context;
            _contextGiza = con_GIZA;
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
        public List<HelpDesk.Db.UsersInfo> GetUsers()
        {
            return _contextGiza.UsersInfoes.ToList();
        }


        public List<HelpDesk.Db.UsersInfo> GetUsersAdmin()
        {

            var userId1 = new Guid("72cd9bbd-379a-4b07-81b7-0b6c3b290414");
            var userId2 = new Guid("bdd1c953-c085-4f82-864a-5a1c415efd25");

            List<HelpDesk.Db.UsersInfo> usersInfoList = _contextGiza.UsersInfoes
                .Where(user => user.UserId == userId1 || user.UserId == userId2)
                .ToList();
            return usersInfoList;
        }
        public Guid AssignRequest(Guid request_ID, Guid userid, Guid createdby)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var existingAssignment = _context.AssignRequests
                        .FirstOrDefault(at => at.Request_ID == request_ID && at.UserId == userid);
                    if (existingAssignment != null)
                    {
                        return Guid.Empty;
                    }
                    var assignTicket = new HelpDesk.Db.AssignRequest
                    {
                        ID = Guid.NewGuid(),
                        Request_ID = request_ID,
                        UserId = userid,
                        Createdby = createdby,
                        CreatedOn = DateTime.Now,
                    };
                    _context.AssignRequests.Add(assignTicket);
                    _context.SaveChanges();
                    transaction.Commit();
                    return assignTicket.ID;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }



        public void SaveInvolvedParties(Guid requestId, Guid createdBy, List<Guid> userIds)
        {
            try
            {
                if (requestId == Guid.Empty)
                    throw new Exception("Invalid Request ID.");

                // 1️⃣ احذف كل المستخدمين الموجودين المرتبطين بالطلب أولاً
                var existingParties = _context.InvolvedParties
                    .Where(ip => ip.Request_ID == requestId)
                    .ToList();

                _context.InvolvedParties.RemoveRange(existingParties);

                // 2️⃣ أضف المستخدمين الجدد (إذا وجدوا)
                if (userIds != null && userIds.Any())
                {
                    foreach (var userId in userIds)
                    {
                        if (userId == Guid.Empty)
                            throw new Exception("Invalid User ID detected.");

                        var involvedParty = new InvolvedParties
                        {
                            ID = Guid.NewGuid(),
                            Request_ID = requestId,
                            UserId = userId,
                            Createdby = createdBy,
                            CreatedOn = DateTime.Now
                        };

                        _context.InvolvedParties.Add(involvedParty);
                    }
                }

                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                throw new Exception("Error saving involved parties: " + innerMessage);
            }
        }
        public void RemoveInvolvedParty(Guid requestId, Guid userId)
        {
            var party = _context.InvolvedParties.FirstOrDefault(ip => ip.Request_ID == requestId && ip.UserId == userId);
            if (party != null)
            {
                _context.InvolvedParties.Remove(party);
                _context.SaveChanges();
            }
        }
        public List<string> GetInvolvedPartiesByRequestId(Guid requestId)
        {
            var involvedParties = _context.InvolvedParties
                .Where(p => p.Request_ID == requestId)
                .ToList();

            var userIds = involvedParties.Select(p => p.UserId).ToList();

            var users = _contextGiza.UsersInfoes
                .Where(u => userIds.Contains(u.UserId))
                .ToDictionary(u => u.UserId, u => u.FullName);

            var result = involvedParties
                .Where(p => users.ContainsKey(p.UserId))
                .Select(p => users[p.UserId])
                .ToList();

            return result;
        }


        public List<HelpDesk.Db.DTO.AssignRequestDTO> GetAssignedRequests(Guid requestId)
        {
            var assignRequests = _context.AssignRequests
                .Where(ar => ar.Request_ID == requestId)
                .ToList(); 

            var userIds = assignRequests.Select(ar => ar.UserId).Distinct().ToList();

            var users = _contextGiza.UsersInfoes
                .Where(u => userIds.Contains(u.UserId))
                .ToList();

            var result = assignRequests
                .Select(ar => new HelpDesk.Db.DTO.AssignRequestDTO
                {
                    FullName = users.FirstOrDefault(u => u.UserId == ar.UserId)?.FullName ?? "N/A"
                })
                .ToList();

            return result;
        }

        public void UpdateAllRequestsState()
        {
            var requests = _context.Requests.ToList();

            foreach (var request in requests)
            {
                var requestDetails = _context.RequestDetails
                    .Where(rd => rd.Request_ID == request.Request_ID && rd.IsDeleted == false)
                    .ToList();

                if (!requestDetails.Any())
                {
                    continue;
                }

                switch (true)
                {
                   

                    case var _ when requestDetails.All(rd => rd.IsDone == true):
                        request.StateId = 2;
                        break;

                    

                    default:
                        break;
                }
            }
            _context.SaveChanges();
        }

        public void UpdateRequestDetailsState()
        {
            var requestDetailsList = _context.RequestDetails
                .Where(rd => rd.IsDeleted == false)
                .ToList();

            foreach (var requestDetail in requestDetailsList)
            {
                if (requestDetail.IsDone)
                {
                    requestDetail.StateId = 2;
                }
                else
                {
                    requestDetail.StateId = 5;
                }
            }

            _context.SaveChanges();
        }
        //public List<HelpDesk.Db.State> GetState()
        //{
        //    return _context.States.ToList();
        //}
        public List<HelpDesk.Db.State> GetState()
        {
            return _context.States
                .Where(s => new[] { 2, 5 }.Contains(s.StateId))
                .ToList();
        }
        public List<RequestTypeDTO> GetRequestTypeList()
        {
            var requestTypes = _context.RequestTypes
                .Select(r => new
                {
                    r.RequestTypeId,
                    r.RequestTypeName,
                    r.Description,
                    r.IsActive,
                    r.CreatedOn,
                    r.CreatedBy
                })
                .ToList();

            var userIds = requestTypes
                .Where(r => r.CreatedBy != null)
                .Select(r => r.CreatedBy)
                .Distinct()
                .ToList();

            var users = _contextGiza.UsersInfoes
                .Where(u => userIds.Contains(u.UserId))
                .Select(u => new
                {
                    u.UserId,
                    u.FullName
                })
                .ToList();

            var result = requestTypes
                .Select(r => new RequestTypeDTO
                {
                    RequestTypeId = r.RequestTypeId,
                    RequestTypeName = r.RequestTypeName,
                    Description = r.Description,
                    IsActive = r.IsActive,
                    CreatedOn = r.CreatedOn,
                    CreatedBy = r.CreatedBy,
                    CreatedByFullName = users
                        .FirstOrDefault(u => u.UserId == r.CreatedBy)?.FullName ?? "N/A"
                })
                .ToList();

            return result;
        }

        public List<HelpDesk.Db.RequestType> GetRequestType()
        {
            return _context.RequestTypes
           .Where(rt => rt.IsActive == true)
           .ToList();
        }

        public List<HelpDesk.Db.Priority> GetPriority()
        {
            var result = _context.Priorities
                .GroupBy(p => p.PriorityTxt)
                .Select(g => g.Min(p => p.PriorityId))
                .ToList();

            return _context.Priorities
                .Where(p => result.Contains(p.PriorityId))
                .OrderBy(p => p.PriorityTxt)
                .ToList();
        }



        public HelpDesk.Db.DTO.RequestDataDTO GetRequestDataByID(Guid id)
        {
            var requestEntity = _context.Requests
                .Where(t => t.Request_ID == id)
                .Select(t => new
                {
                    t.RequestNO,
                    t.RequestTitle,
                    t.Description,
                    t.Notes,
                    t.RequestTypeId,
                    t.StateId,
                    t.PriorityId,
                    t.Requestedby,
                    t.Createdby,
                    t.Modifyby,
                    t.Approvedby,
                    t.Rejectedby,
                    t.CreatedOn,
                    t.ModifyOn,
                    t.ApprovedOn,
                    t.RejectedOn,
                    t.IsApproved
                })
                .FirstOrDefault();

            if (requestEntity == null) return null;

            var requestType = _context.RequestTypes
                .Where(r => r.RequestTypeId == requestEntity.RequestTypeId)
                .Select(r => r.RequestTypeName)
                .FirstOrDefault() ?? "N/A";

            var state = _context.States
                .Where(s => s.StateId == requestEntity.StateId)
                .Select(s => s.StateTxt)
                .FirstOrDefault() ?? "N/A";

            var priority = _context.Priorities
                .Where(p => p.PriorityId == requestEntity.PriorityId)
                .Select(p => p.PriorityTxt)
                .FirstOrDefault() ?? "N/A";

            var userIds = new Guid?[]
            {
        requestEntity.Requestedby,
        requestEntity.Createdby,
        requestEntity.Modifyby,
        requestEntity.Approvedby,
        requestEntity.Rejectedby
            }.Where(u => u.HasValue).Select(u => u.Value).ToList();

            var users = _contextGiza.UsersInfoes
                .Where(u => userIds.Contains(u.UserId))
                .ToDictionary(u => u.UserId, u => u.FullName);

            var dto = new RequestDataDTO
            {
                RequestNO = requestEntity.RequestNO,
                RequestTitle = requestEntity.RequestTitle,
                Description = requestEntity.Description,
                Notes = requestEntity.Notes ?? "N/A",
                RequestTypeName = requestType,
                StateTxt = state,
                PriorityTxt = priority,
                Requestedby = requestEntity.Requestedby.HasValue && users.ContainsKey(requestEntity.Requestedby.Value)
                              ? users[requestEntity.Requestedby.Value] : "N/A",
                Createdby = requestEntity.Createdby.HasValue && users.ContainsKey(requestEntity.Createdby.Value)
                              ? users[requestEntity.Createdby.Value] : "N/A",
                Modifyby = requestEntity.Modifyby.HasValue && users.ContainsKey(requestEntity.Modifyby.Value)
                              ? users[requestEntity.Modifyby.Value] : "N/A",
                Approvedby = requestEntity.Approvedby.HasValue && users.ContainsKey(requestEntity.Approvedby.Value)
                              ? users[requestEntity.Approvedby.Value] : "N/A",
                Rejectedby = requestEntity.Rejectedby.HasValue && users.ContainsKey(requestEntity.Rejectedby.Value)
                              ? users[requestEntity.Rejectedby.Value] : "N/A",
                CreatedOn = requestEntity.CreatedOn,
                ModifyOn = requestEntity.ModifyOn,
                ApprovedOn = requestEntity.ApprovedOn,
                RejectedOn = requestEntity.RejectedOn,
                IsApproved = requestEntity.IsApproved,
                StateId = requestEntity.StateId
            };

            return dto;
        }


        public string GenerateNextRequestNO()
        {
            string newRequestNO = $"REQ-0001/{DateTime.Now.Year}";

            lock (_context)
            {
                var lastRequest = _context.Requests.OrderByDescending(l => l.CreatedOn)
                                                     .FirstOrDefault();

                if (lastRequest != null)
                {
                    string lastRequestNO = lastRequest.RequestNO.Split('/')[0]; 
                    int lastNumber;

                    if (int.TryParse(lastRequestNO.Split('-').Last(), out lastNumber))
                    {
                        int nextNumber = lastNumber + 1;
                        newRequestNO = $"REQ-{nextNumber:D4}/{DateTime.Now.Year}";
                    }
                }

                while (_context.Requests.Any(t => t.RequestNO == newRequestNO))
                {
                    int currentNumber;
                    if (int.TryParse(newRequestNO.Split('/')[0].Split('-').Last(), out currentNumber))
                    {
                        currentNumber++;
                        newRequestNO = $"REQ-{currentNumber:D4}/{DateTime.Now.Year}";
                    }
                }

                return newRequestNO;
            }
        }




        public Guid AddRequest(string requestNO, int requesttypeId,
            int priorityId, string requesttitle, string description, string notes, Guid requestedby, Guid createdby)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var newrequest = new HelpDesk.Db.Request
                    {
                        Request_ID = Guid.NewGuid(),
                        RequestNO = requestNO,
                        RequestTypeId = requesttypeId,
                        PriorityId = priorityId,
                        RequestTitle = requesttitle,
                        Description = description,
                        Notes = notes,
                        StateId = 5,
                        Requestedby = requestedby,
                        Createdby = createdby,
                        CreatedOn = DateTime.Now,
                        IsDeleted = false,
                        IsApproved =false,
                    };
                    _context.Requests.Add(newrequest);
                    _context.SaveChanges();

                    transaction.Commit();
                    return newrequest.Request_ID;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void UpdateRequest(Guid request_ID,int requesttypeId, int priority, int State, string requesttitle, string description,
          string notes, Guid requestedby, Guid modifyBy)
        {
            var existingrequest = _context.Requests.Find(request_ID);
            if (existingrequest != null)
            {
                existingrequest.RequestTypeId = requesttypeId;
                existingrequest.PriorityId = priority;
                existingrequest.StateId = State;
                existingrequest.RequestTitle = requesttitle;
                existingrequest.Description = description;
                existingrequest.Notes = notes;
                existingrequest.Requestedby = requestedby;
                existingrequest.Modifyby = modifyBy;
                existingrequest.ModifyOn = DateTime.Now;
                _context.SaveChanges();
            }
        }

        public void AddRequestDetails(Guid request_ID, string description, string note, bool isDone, Guid createdby)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var newRequestDetails = new HelpDesk.Db.RequestDetails
                    {
                        RequestDetail_ID = Guid.NewGuid(),
                        Request_ID = request_ID,
                        Description = description,
                        Note = note,
                        IsDone = isDone,
                        StateId = 5,
                        IsDeleted = false,
                        Createdby = createdby,
                        CreatedOn = DateTime.Now
                    };
                    _context.RequestDetails.Add(newRequestDetails);
                    _context.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void UpdateRequestToComplete(Guid request_ID, Guid modifyBy)
        {
            var existingRequest = _context.Requests.Find(request_ID);
            if (existingRequest != null)
            {
                existingRequest.StateId = 2;
                existingRequest.Modifyby = modifyBy;
                existingRequest.ModifyOn = DateTime.Now;

                var requestDetails = _context.RequestDetails
                    .Where(rd => rd.Request_ID == request_ID)
                    .ToList();

                foreach (var detail in requestDetails)
                {
                    detail.StateId = 2;
                    detail.IsDone = true;
                    detail.Modifyby = modifyBy;
                    detail.ModifyOn = DateTime.Now;
                }

                _context.SaveChanges();
            }
        }

        public void UpdateRequestToCancel(Guid request_ID, Guid modifyBy)
        {
            var existingRequest = _context.Requests.Find(request_ID);
            if (existingRequest != null)
            {
                existingRequest.StateId = 7;
                existingRequest.Modifyby = modifyBy;
                existingRequest.ModifyOn = DateTime.Now;

                var requestDetails = _context.RequestDetails
                    .Where(rd => rd.Request_ID == request_ID)
                    .ToList();

                foreach (var detail in requestDetails)
                {
                    detail.StateId = 7;
                    detail.Modifyby = modifyBy;
                    detail.ModifyOn = DateTime.Now;
                }

                _context.SaveChanges();
            }
        }

        public void RequestApproval(Guid request_ID, Guid approvedby)
        {
            var existingRequest = _context.Requests.Find(request_ID);
            if (existingRequest != null)
            {
                existingRequest.Approvedby = approvedby;
                existingRequest.ApprovedOn = DateTime.Now;
                existingRequest.IsApproved = true;
                _context.SaveChanges();
            }
        }




        public void RejectRequest(Guid request_ID, Guid rejectedby, int stateId)
        {
            var existingRequest = _context.Requests.Find(request_ID);
            if (existingRequest != null)
            {
                existingRequest.StateId = 8;
                existingRequest.Rejectedby = rejectedby;
                existingRequest.RejectedOn = DateTime.Now;
                _context.SaveChanges();
            }
        }
        public void EditRequestDetails(Guid RequestDetail_ID,
        string description, string note, bool isDone, Guid modifyby)
        {
            var existingRequestDetails = _context.RequestDetails.Find(RequestDetail_ID);
            if (existingRequestDetails != null)
            {
                existingRequestDetails.Description = description;
                existingRequestDetails.Note = note;
                existingRequestDetails.IsDone = isDone;

                existingRequestDetails.ModifyOn = DateTime.Now;
                existingRequestDetails.Modifyby = modifyby;
                _context.SaveChanges();
            }
        }

        public void DeleteRequestDetails(Guid RequestDetail_ID)
        {
            var existingRequestDetails = _context.RequestDetails.Find(RequestDetail_ID);
            if (existingRequestDetails != null)
            {
                existingRequestDetails.IsDeleted = true;
                _context.SaveChanges();
            }
        }

        public List<RequestDetailsDTO> GetRequestDetails()
        {
            var details = _context.RequestDetails
                .Where(a => a.IsDeleted == false)
                .ToList();

            var stateIds = details.Select(d => d.StateId).Distinct().ToList();
            var states = _context.States
                .Where(s => stateIds.Contains(s.StateId))
                .ToDictionary(s => s.StateId, s => s.StateTxt);

            var userIds = details
                .SelectMany(d => new Guid?[] { d.Createdby, d.Modifyby })
                .Where(u => u.HasValue)
                .Select(u => u.Value)
                .Distinct()
                .ToList();

            var users = _contextGiza.UsersInfoes
                .Where(u => userIds.Contains(u.UserId))
                .ToDictionary(u => u.UserId, u => u.FullName);

            var result = details.Select(a => new RequestDetailsDTO
            {
                RequestDetail_ID = a.RequestDetail_ID,
                Request_ID = a.Request_ID,
                StateTxt = states.ContainsKey(a.StateId)
            ? states[a.StateId]
            : "N/A",

                Createdby = a.Createdby.HasValue && users.ContainsKey(a.Createdby.Value)
                            ? users[a.Createdby.Value]
                            : "N/A",
                CreatedOn = a.CreatedOn,
                Modifyby = a.Modifyby.HasValue && users.ContainsKey(a.Modifyby.Value)
                            ? users[a.Modifyby.Value]
                            : "N/A",
                ModifyOn = a.ModifyOn,
                Description = a.Description,
                Note = a.Note,
                IsDone = a.IsDone
            }).ToList();

            return result;
        }


        public List<RequestDataDTO> GetRequestsInvolvedPartiesbyuserid()
        {
            var loggedInUserId = GetLoggedInUserId();

            var requests = _context.Requests
                .Where(r => !r.IsDeleted &&
                            _context.InvolvedParties
                                .Any(ip => ip.Request_ID == r.Request_ID && ip.UserId == loggedInUserId))
                .ToList(); 

            var users = _contextGiza.UsersInfoes.ToList();
            var requestTypes = _context.RequestTypes.ToList();
            var states = _context.States.ToList();
            var priorities = _context.Priorities.ToList();
            var assignRequests = _context.AssignRequests.ToList();

            var result = requests.Select(request => new RequestDataDTO
            {
                Request_ID = request.Request_ID,
                RequestTypeName = requestTypes.FirstOrDefault(rt => rt.RequestTypeId == request.RequestTypeId)?.RequestTypeName ?? "N/A",
                StateTxt = states.FirstOrDefault(st => st.StateId == request.StateId)?.StateTxt ?? "N/A",
                PriorityTxt = priorities.FirstOrDefault(p => p.PriorityId == request.PriorityId)?.PriorityTxt ?? "N/A",

                Requestedby = users.FirstOrDefault(u => u.UserId == request.Requestedby)?.FullName ?? "N/A",
                Createdby = users.FirstOrDefault(u => u.UserId == request.Createdby)?.FullName ?? "N/A",
                CreatedOn = request.CreatedOn,

                Modifyby = users.FirstOrDefault(u => u.UserId == request.Modifyby)?.FullName ?? "N/A",
                ModifyOn = request.ModifyOn,

                Approvedby = users.FirstOrDefault(u => u.UserId == request.Approvedby)?.FullName ?? "N/A",
                ApprovedOn = request.ApprovedOn,

                Rejectedby = users.FirstOrDefault(u => u.UserId == request.Rejectedby)?.FullName ?? "N/A",
                RejectedOn = request.RejectedOn,

                RequestTitle = request.RequestTitle,
                Description = request.Description,
                Notes = request.Notes,
                RequestNO = request.RequestNO,
                IsApproved = request.IsApproved,

                AssignedUsers = assignRequests
                    .Where(ar => ar.Request_ID == request.Request_ID)
                    .Select(ar => users.FirstOrDefault(u => u.UserId == ar.UserId)?.FullName ?? "N/A")
                    .ToList()
            }).ToList();

            return result;
        }


        public List<RequestDataDTO> GetRequests()
        {
            var requests = _context.Requests
                .Where(bl => !bl.IsDeleted)
                .ToList();

            var users = _contextGiza.UsersInfoes.ToList();
            var requestTypes = _context.RequestTypes.ToList();
            var states = _context.States.ToList();
            var priorities = _context.Priorities.ToList();
            var assignRequests = _context.AssignRequests.ToList();

            var result = requests.Select(request => new RequestDataDTO
            {
                Request_ID = request.Request_ID,
                RequestTypeName = requestTypes.FirstOrDefault(rt => rt.RequestTypeId == request.RequestTypeId)?.RequestTypeName ?? "N/A",
                StateTxt = states.FirstOrDefault(st => st.StateId == request.StateId)?.StateTxt ?? "N/A",
                PriorityTxt = priorities.FirstOrDefault(p => p.PriorityId == request.PriorityId)?.PriorityTxt ?? "N/A",

                Requestedby = users.FirstOrDefault(u => u.UserId == request.Requestedby)?.FullName ?? "N/A",
                Createdby = users.FirstOrDefault(u => u.UserId == request.Createdby)?.FullName ?? "N/A",
                CreatedOn = request.CreatedOn,

                Modifyby = users.FirstOrDefault(u => u.UserId == request.Modifyby)?.FullName ?? "N/A",
                ModifyOn = request.ModifyOn,

                Approvedby = users.FirstOrDefault(u => u.UserId == request.Approvedby)?.FullName ?? "N/A",
                ApprovedOn = request.ApprovedOn,

                Rejectedby = users.FirstOrDefault(u => u.UserId == request.Rejectedby)?.FullName ?? "N/A",
                RejectedOn = request.RejectedOn,

                RequestTitle = request.RequestTitle,
                Description = request.Description,
                Notes = request.Notes,
                RequestNO = request.RequestNO,
                IsApproved = request.IsApproved,

                AssignedUsers = assignRequests
                    .Where(ar => ar.Request_ID == request.Request_ID)
                    .Select(ar => users.FirstOrDefault(u => u.UserId == ar.UserId)?.FullName ?? "N/A")
                    .ToList()

            }).ToList();

            return result;
        }


        public List<RequestDataDTO> GetPendingRequest()
        {
            var requests = _context.Requests
                .Where(bl => !bl.IsDeleted &&
                             (bl.StateId == 1 || bl.StateId == 3 || bl.StateId == 5 || bl.StateId == 6))
                .ToList();

            var users = _contextGiza.UsersInfoes.ToList();
            var requestTypes = _context.RequestTypes.ToList();
            var states = _context.States.ToList();
            var priorities = _context.Priorities.ToList();
            var assignRequests = _context.AssignRequests.ToList();

            var result = requests.Select(request => new RequestDataDTO
            {
                Request_ID = request.Request_ID,
                RequestTypeName = requestTypes.FirstOrDefault(rt => rt.RequestTypeId == request.RequestTypeId)?.RequestTypeName ?? "N/A",
                StateTxt = states.FirstOrDefault(st => st.StateId == request.StateId)?.StateTxt ?? "N/A",
                PriorityTxt = priorities.FirstOrDefault(p => p.PriorityId == request.PriorityId)?.PriorityTxt ?? "N/A",

                Requestedby = users.FirstOrDefault(u => u.UserId == request.Requestedby)?.FullName ?? "N/A",
                Createdby = users.FirstOrDefault(u => u.UserId == request.Createdby)?.FullName ?? "N/A",
                CreatedOn = request.CreatedOn,

                Modifyby = users.FirstOrDefault(u => u.UserId == request.Modifyby)?.FullName ?? "N/A",
                ModifyOn = request.ModifyOn,

                Approvedby = users.FirstOrDefault(u => u.UserId == request.Approvedby)?.FullName ?? "N/A",
                ApprovedOn = request.ApprovedOn,

                Rejectedby = users.FirstOrDefault(u => u.UserId == request.Rejectedby)?.FullName ?? "N/A",
                RejectedOn = request.RejectedOn,

                RequestTitle = request.RequestTitle,
                Description = request.Description,
                Notes = request.Notes,
                RequestNO = request.RequestNO,
                IsApproved = request.IsApproved,

                AssignedUsers = assignRequests
                    .Where(ar => ar.Request_ID == request.Request_ID)
                    .Select(ar => users.FirstOrDefault(u => u.UserId == ar.UserId)?.FullName ?? "N/A")
                    .ToList()

            }).ToList();

            return result;
        }

        public List<RequestDataDTO> GetPendingRequestbyuserid()
        {
            var loggedInUserId = GetLoggedInUserId();

            var requests = _context.Requests
                .Where(r => !r.IsDeleted
                            && (r.StateId == 1 || r.StateId == 3 || r.StateId == 5 || r.StateId == 6)
                            && r.Createdby == loggedInUserId)
                .ToList();

            var userIds = requests
                .SelectMany(r => new Guid?[] { r.Requestedby, r.Createdby, r.Modifyby, r.Approvedby, r.Rejectedby })
                .Where(id => id.HasValue)
                .Select(id => id.Value)
                .Distinct()
                .ToList();

          
            var users = _contextGiza.UsersInfoes
                .Where(u => userIds.Contains(u.UserId))
                .ToDictionary(u => u.UserId, u => u.FullName);

          
            var requestTypes = _context.RequestTypes.ToDictionary(x => x.RequestTypeId, x => x.RequestTypeName);
            var states = _context.States.ToDictionary(x => x.StateId, x => x.StateTxt);
            var priorities = _context.Priorities.ToDictionary(x => x.PriorityId, x => x.PriorityTxt);

       
            var requestIds = requests.Select(r => r.Request_ID).ToList();
            var assignRequests = _context.AssignRequests
                .Where(ar => ar.Request_ID != null && requestIds.Contains(ar.Request_ID))
                .ToList();

        
            var result = requests.Select(r => new RequestDataDTO
            {
                Request_ID = r.Request_ID,
                RequestTypeName = requestTypes.ContainsKey(r.RequestTypeId) ? requestTypes[r.RequestTypeId] : "N/A",
                StateTxt = states.ContainsKey(r.StateId) ? states[r.StateId] : "N/A",
                PriorityTxt = priorities.ContainsKey(r.PriorityId) ? priorities[r.PriorityId] : "N/A",

                Requestedby = r.Requestedby.HasValue && users.ContainsKey(r.Requestedby.Value) ? users[r.Requestedby.Value] : "N/A",
                Createdby = r.Createdby.HasValue && users.ContainsKey(r.Createdby.Value) ? users[r.Createdby.Value] : "N/A",
                Modifyby = r.Modifyby.HasValue && users.ContainsKey(r.Modifyby.Value) ? users[r.Modifyby.Value] : "N/A",
                Approvedby = r.Approvedby.HasValue && users.ContainsKey(r.Approvedby.Value) ? users[r.Approvedby.Value] : "N/A",
                Rejectedby = r.Rejectedby.HasValue && users.ContainsKey(r.Rejectedby.Value) ? users[r.Rejectedby.Value] : "N/A",

                CreatedOn = r.CreatedOn,
                ModifyOn = r.ModifyOn,
                ApprovedOn = r.ApprovedOn,
                RejectedOn = r.RejectedOn,

                RequestTitle = r.RequestTitle,
                Description = r.Description,
                Notes = r.Notes,
                RequestNO = r.RequestNO,
                IsApproved = r.IsApproved,

                AssignedUsers = assignRequests
                    .Where(ar => ar.Request_ID == r.Request_ID)
                    .Select(ar => ar.UserId.HasValue && users.ContainsKey(ar.UserId.Value) ? users[ar.UserId.Value] : "N/A")
                    .ToList()
            }).ToList();

            return result;
        }

        public List<RequestDataDTO> GetRequestsbyuserid()
        {
            var loggedInUserId = GetLoggedInUserId();

            var requests = _context.Requests
                .Where(r => !r.IsDeleted && r.Createdby == loggedInUserId)
                .ToList();

            var users = _contextGiza.UsersInfoes.ToList();

            var requestIds = requests.Select(r => r.Request_ID).ToList();
            var assignRequests = _context.AssignRequests
                .Where(ar => requestIds.Contains(ar.Request_ID))
                .ToList();

            var requestTypes = _context.RequestTypes.ToList();
            var states = _context.States.ToList();
            var priorities = _context.Priorities.ToList();

            var result = requests.Select(request => new RequestDataDTO
            {
                Request_ID = request.Request_ID,
                RequestTypeName = requestTypes.FirstOrDefault(rt => rt.RequestTypeId == request.RequestTypeId)?.RequestTypeName,
                StateTxt = states.FirstOrDefault(st => st.StateId == request.StateId)?.StateTxt,
                PriorityTxt = priorities.FirstOrDefault(p => p.PriorityId == request.PriorityId)?.PriorityTxt,

                Requestedby = users.FirstOrDefault(u => u.UserId == request.Requestedby)?.FullName,
                Createdby = users.FirstOrDefault(u => u.UserId == request.Createdby)?.FullName,
                Modifyby = users.FirstOrDefault(u => u.UserId == request.Modifyby)?.FullName,
                Approvedby = users.FirstOrDefault(u => u.UserId == request.Approvedby)?.FullName,
                Rejectedby = users.FirstOrDefault(u => u.UserId == request.Rejectedby)?.FullName,

                CreatedOn = request.CreatedOn,
                ModifyOn = request.ModifyOn,
                ApprovedOn = request.ApprovedOn,
                RejectedOn = request.RejectedOn,

                RequestTitle = request.RequestTitle,
                Description = request.Description,
                Notes = request.Notes,
                RequestNO = request.RequestNO,
                IsApproved = request.IsApproved,

                AssignedUsers = assignRequests
                    .Where(ar => ar.Request_ID == request.Request_ID)
                    .Select(ar => users.FirstOrDefault(u => u.UserId == ar.UserId)?.FullName ?? "N/A")
                    .ToList()
            }).ToList();

            return result;
        }

        public List<RequestDetailsDTO> GetRequestDetailsByRequestID(Guid requestID)
        {
            var details = _context.RequestDetails
                .Where(a => a.Request_ID == requestID && a.IsDeleted == false)
                .ToList();

            var stateIds = details.Select(d => d.StateId).Distinct().ToList();
            var states = _context.States
                .Where(s => stateIds.Contains(s.StateId))
                .ToDictionary(s => s.StateId, s => s.StateTxt);

            var userIds = details
                .SelectMany(d => new Guid?[] { d.Createdby, d.Modifyby })
                .Where(id => id.HasValue)
                .Select(id => id.Value)
                .Distinct()
                .ToList();

            var users = _contextGiza.UsersInfoes
                .Where(u => userIds.Contains(u.UserId))
                .ToDictionary(u => u.UserId, u => u.FullName);

            var result = details.Select(a => new RequestDetailsDTO
            {
                RequestDetail_ID = a.RequestDetail_ID,
                Request_ID = a.Request_ID,

                StateTxt = states.ContainsKey(a.StateId) ? states[a.StateId] : "N/A",

                Createdby = a.Createdby.HasValue && users.ContainsKey(a.Createdby.Value) ? users[a.Createdby.Value] : "N/A",
                CreatedOn = a.CreatedOn,

                Modifyby = a.Modifyby.HasValue && users.ContainsKey(a.Modifyby.Value) ? users[a.Modifyby.Value] : "N/A",
                ModifyOn = a.ModifyOn,

                Description = a.Description,
                Note = a.Note,

                IsDone = a.IsDone
            }).ToList();

            return result;
        }

        public void SaveOrUpdateRequestRating(Guid requestId, int ratingValue, Guid createdby)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var existingRating = _context.Ratings.FirstOrDefault(r => r.Request_ID == requestId);

                    if (existingRating != null)
                    {
                        existingRating.RatingValue = ratingValue;
                        existingRating.Modifyby = createdby;
                        existingRating.ModifyOn = DateTime.Now;
                        _context.SaveChanges();
                    }
                    else
                    {
                        var newRating = new Ratings
                        {
                            Rating_id = Guid.NewGuid(),
                            Request_ID = requestId,
                            RatingValue = ratingValue,
                            Createdby = createdby,
                            CreatedOn = DateTime.Now
                        };

                        _context.Ratings.Add(newRating);
                        _context.SaveChanges();
                    }

                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public int? GetRequestRatingByRequestId(Guid requestId)
        {
            try
            {
                var rating = _context.Ratings.FirstOrDefault(r => r.Request_ID == requestId);

                return rating?.RatingValue;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving the request rating.", ex);
            }
        }


        public void AddRequestType(string RequestTypeName, string Description, Guid CreatedBy)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var newCategory = new HelpDesk.Db.RequestType
                    {
                        RequestTypeName = RequestTypeName,
                        Description = Description,
                        IsActive = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = CreatedBy,
                    };
                    _context.RequestTypes.Add(newCategory);
                    _context.SaveChanges();

                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void EditRequestType(int RequestTypeId,
        string RequestTypeName, string Description, bool IsActive)
        {
            var loggedInUserId = GetLoggedInUserId();

            var existingRequestType = _context.RequestTypes.Find(RequestTypeId);
            if (existingRequestType != null)
            {
                existingRequestType.CreatedByFullName = RequestTypeName;
                existingRequestType.Description = Description;
                existingRequestType.IsActive = IsActive;
                _context.SaveChanges();
            }
        }

    }
}