using HelpDesk.Db;
using HelpDesk.Db.DTO;
using HelpDesk.Db.Membership;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Data.Entity.Core.EntityClient;

namespace HelpDesk.BL.Servises
{
    public class TicketService
    {
        private readonly HelpDesk.Db.Giza _context;
        private readonly HelpDesk.Db.Membership.Con_GIZA _contextGiza;

        public TicketService(HelpDesk.Db.Giza context, HelpDesk.Db.Membership.Con_GIZA con_GIZA)
        {
            _context = context;
            _contextGiza = con_GIZA;
        }



        public List<TicketAuditDTO> GetTicketAudit(Guid? ticketId)
        {
            try
            {
                var audits = _context.TicketAudits
                    .Where(ta => !ticketId.HasValue || ta.Ticket_Id == ticketId.Value)
                    .Select(ta => new
                    {
                        ta.Audit_Id,
                        ta.Ticket_Id,
                        ta.Ticket_NO,
                        BID = (int?)ta.BID,
                        DeptId = (int?)ta.DeptId,
                        ToDeptId = (int?)ta.ToDeptId,
                        PriorityId = (int?)ta.PriorityId,
                        CategoryId = (int?)ta.CategoryId,
                        SubCategoryId = (int?)ta.SubCategoryId,
                        StateId = (int?)ta.StateId,
                        IssueTypeId = (int?)ta.IssueTypeId,
                        ta.Subject,
                        ta.Description,
                        ta.DescriptionText,
                        ta.Notes,
                        ta.StartDate,
                        ta.DueDate,
                        Createdby = (Guid?)ta.Createdby,
                        Modifyby = (Guid?)ta.Modifyby,
                        Approvedby = (Guid?)ta.Approvedby,
                        Rejectedby = (Guid?)ta.Rejectedby,
                        Requestedby = (Guid?)ta.Requestedby,
                        ta.CreatedOn,
                        ta.ModifyOn,
                        ta.ApprovedOn,
                        ta.RejectedOn,
                        ta.IsApproved,
                        ta.IsDeleted,
                        ta.ResponseMessage,
                        ta.ResolvedDate,
                        ta.ActionType,
                        ta.AuditDate
                    })
                    .ToList();

                var businessUnits = _contextGiza.BusinessUnits.ToList();
                var departments = _contextGiza.Departments.ToList();
                var users = _contextGiza.UsersInfoes.ToList();
                var issueTypes = _context.IssueTypes.ToList();
                var categories = _context.Categories.ToList();
                var subCategories = _context.SubCategories.ToList();
                var priorities = _context.Priorities.ToList();
                var states = _context.States.ToList();

                var auditDTOs = audits.Select(ta =>
                {
                    var b = businessUnits.FirstOrDefault(x => x.BID == ta.BID);
                    var dep = departments.FirstOrDefault(x => x.DepartmentID == ta.DeptId);
                    var todep = departments.FirstOrDefault(x => x.DepartmentID == ta.ToDeptId);

                    var cby = users.FirstOrDefault(u => u.UserId == ta.Createdby);
                    var mby = users.FirstOrDefault(u => u.UserId == ta.Modifyby);
                    var rby = users.FirstOrDefault(u => u.UserId == ta.Requestedby);
                    var aby = users.FirstOrDefault(u => u.UserId == ta.Approvedby);
                    var rjby = users.FirstOrDefault(u => u.UserId == ta.Rejectedby);

                    var it = issueTypes.FirstOrDefault(x => x.IssueTypeId == ta.IssueTypeId);
                    var c = categories.FirstOrDefault(x => x.CategoryId == ta.CategoryId);
                    var supc = subCategories.FirstOrDefault(x => x.SubCategoryId == ta.SubCategoryId);
                    var p = priorities.FirstOrDefault(x => x.PriorityId == ta.PriorityId);
                    var s = states.FirstOrDefault(x => x.StateId == ta.StateId);

                    return new TicketAuditDTO
                    {
                        Audit_Id = ta.Audit_Id,
                        Ticket_Id = ta.Ticket_Id,
                        Ticket_NO = ta.Ticket_NO,

                        BID = ta.BID,
                        BTxt = b?.DSC ?? "N/A",

                        DeptId = ta.DeptId,
                        DeptTxt = dep?.DepartmentName ?? "N/A",

                        ToDeptId = ta.ToDeptId,
                        ToDeptTxt = todep?.DepartmentName ?? "N/A",

                        PriorityId = ta.PriorityId,
                        PriorityTxt = p?.PriorityTxt ?? "N/A",

                        CategoryId = ta.CategoryId,
                        CategoryName = c?.CategoryName ?? "N/A",

                        SubCategoryId = ta.SubCategoryId,
                        SubCategoryName = supc?.SubCategoryName ?? "N/A",

                        StateId = ta.StateId,
                        StateTxt = s?.StateTxt ?? "N/A",

                        IssueTypeId = ta.IssueTypeId,
                        IssueTypeName = it?.IssueTypeName ?? "N/A",

                        Subject = ta.Subject,
                        Description = ta.Description,
                        DescriptionText = ta.DescriptionText,
                        Notes = ta.Notes,

                        StartDate = ta.StartDate,
                        DueDate = ta.DueDate,

                        Requestedby = ta.Requestedby,
                        Createdby = ta.Createdby,
                        CreatedOn = ta.CreatedOn,

                        Modifyby = ta.Modifyby,
                        ModifyOn = ta.ModifyOn,

                        Approvedby = ta.Approvedby,
                        ApprovedOn = ta.ApprovedOn,

                        Rejectedby = ta.Rejectedby,
                        RejectedOn = ta.RejectedOn,

                        RequestedbyTxt = rby?.FullName ?? "N/A",
                        CreatedbyTxt = cby?.FullName ?? "N/A",
                        ModifybyTxt = mby?.FullName ?? "N/A",
                        ApprovedbyTxt = aby?.FullName ?? "N/A",
                        RejectedbyTxt = rjby?.FullName ?? "N/A",

                        IsApproved = ta.IsApproved,
                        IsDeleted = ta.IsDeleted,
                        Message = ta.ResponseMessage ?? "N/A",
                        ResolvedDate = ta.ResolvedDate,
                        ActionType = ta.ActionType,
                        AuditDate = ta.AuditDate
                    };
                }).ToList();

                return auditDTOs;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                throw;
            }
        }

        public List<TicketLogDTO> GetTicketLogById(Guid ticketId)
        {
            var logs = new List<TicketLogDTO>();

            var objectContext = ((IObjectContextAdapter)_context).ObjectContext;
            var entityConnection = (EntityConnection)objectContext.Connection;

            if (entityConnection.State == System.Data.ConnectionState.Closed)
                entityConnection.Open();

            var sqlConnection = (SqlConnection)entityConnection.StoreConnection;

            using (var command = sqlConnection.CreateCommand())
            {
                command.CommandText = "GetTicketLog";
                command.CommandType = System.Data.CommandType.StoredProcedure;

                var param = new SqlParameter("@TicketId", ticketId);
                command.Parameters.Add(param);

                if (sqlConnection.State == System.Data.ConnectionState.Closed)
                    sqlConnection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        logs.Add(new TicketLogDTO
                        {
                            Date = reader.GetDateTime(reader.GetOrdinal("Date")),
                            LastState = reader.IsDBNull(reader.GetOrdinal("Last State Text")) ? null : reader.GetString(reader.GetOrdinal("Last State Text")),
                            CurrentState = reader.IsDBNull(reader.GetOrdinal("Current State Text")) ? null : reader.GetString(reader.GetOrdinal("Current State Text")),
                            PerformedBy = reader.IsDBNull(reader.GetOrdinal("Performed By")) ? null : reader.GetString(reader.GetOrdinal("Performed By")),
                            Duration = reader.IsDBNull(reader.GetOrdinal("Duration")) ? null : reader.GetString(reader.GetOrdinal("Duration"))
                        });
                    }
                }
            }

            return logs;
        }
        public Dictionary<string, int> GetStateCounts()
        {
            var stateCounts = _context.Tickets
                .Where(t => !t.IsDeleted.HasValue || !t.IsDeleted.Value)
                .GroupBy(t => t.StateId)
                .Select(g => new
                {
                    StateTxt = _context.States.FirstOrDefault(s => s.StateId == g.Key).StateTxt,
                    Count = g.Count()
                })
                .ToDictionary(x => x.StateTxt, x => x.Count);

            return stateCounts;
        }

        public List<HelpDesk.Db.BusinessUnit> GetBusinessUnit()
        {
            return _contextGiza.BusinessUnits.ToList();
        }
        public List<BusinessUnitDto> GettBusinessUnitByUserId()
        {
            var loggedInUserId = GetLoggedInUserId();

            if (loggedInUserId == Guid.Empty)
                return new List<BusinessUnitDto>();

            var user = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == loggedInUserId);
            if (user == null)
                return new List<BusinessUnitDto>();

            var businessUnit = _contextGiza.BusinessUnits
                                         .Where(d => d.BID == user.BID)
                                         .Select(d => new BusinessUnitDto
                                         {
                                             BID = d.BID,
                                             DSC = d.DSC
                                         })
                                         .ToList();

            return businessUnit;
        }

        public class BusinessUnitDto
        {
            public int BID { get; set; }
            public string DSC { get; set; }
        }
        public List<DepartmentDto> GetDepartmentByUserId()
        {
            var loggedInUserId = GetLoggedInUserId();

            if (loggedInUserId == Guid.Empty)
                return new List<DepartmentDto>();

            var user = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == loggedInUserId);
            if (user == null)
                return new List<DepartmentDto>();

            var department = _contextGiza.Departments
                                         .Where(d => d.DepartmentID == user.DepartmentID)
                                         .Select(d => new DepartmentDto
                                         {
                                             DepartmentID = d.DepartmentID,
                                             DepartmentName = d.DepartmentName
                                         })
                                         .ToList();

            return department;
        }

        public class DepartmentDto
        {
            public int DepartmentID { get; set; }
            public string DepartmentName { get; set; }
        }


    
    public List<HelpDesk.Db.Department> GetDepartment()
        {
            return _contextGiza.Departments.ToList();
        }

        public List<HelpDesk.Db.Category> GetCategory()
        {
            return _context.Categories.ToList();
        }

        public List<HelpDesk.Db.Department> GetToDepartment()
        {
            return _contextGiza.Departments.Where(t => t.DepartmentID == 1).ToList();
        }

        public List<HelpDesk.Db.Priority> GetPriority()
        {
            return _context.Priorities.ToList();
        }

        public List<HelpDesk.Db.Holidays> GetHolidays()
        {
            return _context.Holidays.ToList();
        }

        public List<object> GetPriorityandIssueType()
        {
            var result = (from p in _context.Priorities
                          join i in _context.IssueTypes on p.IssueTypeId equals i.IssueTypeId into issueGroup
                          from issue in issueGroup.DefaultIfEmpty()
                          select new
                          {
                              p.PriorityId,
                              p.PriorityTxt,
                              p.IssueTypeId,
                              IssueTypeName = issue != null ? issue.IssueTypeName : null
                          }).ToList<object>();

            return result;
        }

        public List<HelpDesk.Db.IssueTypes> GetIssueTypes()
        {
            return _context.IssueTypes.ToList();
        }
        public List<HelpDesk.Db.IssueTypes> GetIssueTypess()
        {
            var issueTypes = _context.IssueTypes
                .Select(it => new
                {
                    it.IssueTypeId,
                    it.IssueTypeName
                })
                .ToList()
                .Select(it => new HelpDesk.Db.IssueTypes
                {
                    IssueTypeId = it.IssueTypeId,
                    IssueTypeName = it.IssueTypeName
                })
                .ToList();

            return issueTypes;
        }

        public List<HelpDesk.Db.Priority> GetPriorityy(int PriorityId)
        {
            var priorities = _context.Priorities
                .Where(pr => pr.IssueTypeId == PriorityId)
                .Select(p => new
                {
                    p.PriorityId,
                    p.PriorityTxt
                })
                .ToList()
                .Select(p => new HelpDesk.Db.Priority
                {
                    PriorityId = p.PriorityId,
                    PriorityTxt = p.PriorityTxt
                })
                .ToList();

            return priorities;
        }


        public List<dynamic> GetCategoriesWithSubCategories()
        {
            var data = from subCategory in _context.SubCategories
                       join category in _context.Categories
                       on subCategory.CategoryId equals category.CategoryId
                       select new
                       {
                           CategoryId = category.CategoryId,
                           SubCategoryId = subCategory.SubCategoryId,
                           CategoryName = category.CategoryName,
                           SubCategoryName = subCategory.SubCategoryName
                       };
            return data.ToList<dynamic>();
        }

        public List<Category> GetCategories()
        {
            var categories = _context.Categories
                .Select(c => new
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName
                })
                .ToList()
                .Select(c => new Category
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName
                })
                .ToList();

            return categories;
        }

        public List<SubCategory> GetSubCategories(int categoryId)
        {
            var subCategories = _context.SubCategories
                .Where(sc => sc.CategoryId == categoryId)
                .Select(sc => new
                {
                    sc.SubCategoryId,
                    sc.SubCategoryName
                })
                .ToList()
                .Select(sc => new SubCategory
                {
                    SubCategoryId = sc.SubCategoryId,
                    SubCategoryName = sc.SubCategoryName
                })
                .ToList();

            return subCategories;
        }

        public List<HelpDesk.Db.State> GetState()
        {
            return _context.States.ToList();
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



        public List<HelpDesk.Db.aspnet_Roles> GetRoles()
        {
            return _context.aspnet_Roles.ToList();
        }

        public List<AssignTicketDTO> GetAssignedTickets(Guid ticketId)
        {
            var assignedTickets = _context.AssignTickets
                .Where(at => at.Ticket_Id == ticketId)
                .ToList();

            var users = _contextGiza.UsersInfoes.ToList();

            var result = assignedTickets
                .Select(at =>
                {
                    var user = users.FirstOrDefault(u => u.UserId == at.UserId);
                    return new AssignTicketDTO
                    {
                        FullName = user?.FullName ?? "N/A"
                    };
                })
                .ToList();

            return result;
        }


        public List<TicketDataDTO> GetTickets()
        {
            var tickets = _context.Tickets
                .Where(t => t.IsDeleted != true)
                .ToList();
            var categories = _context.Categories.ToList();
            var subCategories = _context.SubCategories.ToList();
            var states = _context.States.ToList();
            var priorities = _context.Priorities.ToList();
            var issueTypes = _context.IssueTypes.ToList();
            var assignTickets = _context.AssignTickets.ToList();
            var users = _contextGiza.UsersInfoes.ToList();
            var businessUnits = _contextGiza.BusinessUnits.ToList();
            var departments = _contextGiza.Departments.ToList();

            var result = tickets.Select(t =>
            {
                var c = categories.FirstOrDefault(x => x.CategoryId == t.CategoryId);
                var supc = subCategories.FirstOrDefault(x => x.SubCategoryId == t.SubCategoryId);
                var s = states.FirstOrDefault(x => x.StateId == t.StateId);
                var p = priorities.FirstOrDefault(x => x.PriorityId == t.PriorityId);
                var it = issueTypes.FirstOrDefault(x => x.IssueTypeId == t.IssueTypeId);

                var b = businessUnits.FirstOrDefault(x => x.BID == t.BID);
                var dep = departments.FirstOrDefault(x => x.DepartmentID == t.DeptId);
                var todep = departments.FirstOrDefault(x => x.DepartmentID == t.ToDeptId);

                var cby = users.FirstOrDefault(x => x.UserId == t.Createdby);
                var mby = users.FirstOrDefault(x => x.UserId == t.Modifyby);
                var rby = users.FirstOrDefault(x => x.UserId == t.Requestedby);
                var aby = users.FirstOrDefault(x => x.UserId == t.Approvedby);
                var rjby = users.FirstOrDefault(x => x.UserId == t.Rejectedby);

                var assignedUsers = assignTickets
                    .Where(a => a.Ticket_Id == t.Ticket_Id)
                    .Select(a => users.FirstOrDefault(u => u.UserId == a.UserId)?.FullName)
                    .Where(name => name != null)
                    .ToList();

                return new TicketDataDTO
                {
                    Ticket_Id = t.Ticket_Id,
                    Ticket_NO = t.Ticket_NO,

                    Createdby = cby?.FullName ?? "N/A",
                    Requestedby = rby?.FullName ?? "N/A",
                    CreatedOn = t.CreatedOn,

                    Modifyby = mby?.FullName ?? "N/A",
                    ModifyOn = t.ModifyOn,

                    Approvedby = aby?.FullName ?? "N/A",
                    ApprovedOn = t.ApprovedOn,

                    Rejectedby = rjby?.FullName ?? "N/A",
                    RejectedOn = t.RejectedOn,

                    CategoryName = c?.CategoryName ?? "N/A",
                    SubCategoryName = supc?.SubCategoryName ?? "N/A",

                    BTxt = b?.DSC ?? "N/A",
                    DeptTxt = dep?.DepartmentName ?? "N/A",
                    ToDeptTxt = todep?.DepartmentName ?? "N/A",

                    PriorityTxt = p?.PriorityTxt ?? "N/A",
                    StateTxt = s?.StateTxt ?? "N/A",
                    IssueTypeName = it?.IssueTypeName ?? "N/A",

                    StartDate = t.StartDate,
                    DueDate = t.DueDate,
                    Subject = t.Subject,
                    DescriptionText = t.DescriptionText,
                    IsApproved = t.IsApproved,

                    AssignedUsers = assignedUsers
                };
            }).ToList();

            return result;
        }

        public List<TicketDataDTO> GetPendingTickets()
        {
            var tickets = _context.Tickets
                .Where(t =>
                    t.IsDeleted != true &&
                    t.StateId.HasValue &&
                    !new[] { 2, 4, 7, 8, 9 }.Contains(t.StateId.Value))
                .ToList();

            var categories = _context.Categories.ToList();
            var subCategories = _context.SubCategories.ToList();
            var states = _context.States.ToList();
            var priorities = _context.Priorities.ToList();
            var issueTypes = _context.IssueTypes.ToList();
            var assignTickets = _context.AssignTickets.ToList();

            var users = _contextGiza.UsersInfoes.ToList();
            var businessUnits = _contextGiza.BusinessUnits.ToList();
            var departments = _contextGiza.Departments.ToList();

            var result = tickets.Select(t =>
            {
                var c = categories.FirstOrDefault(x => x.CategoryId == t.CategoryId);
                var supc = subCategories.FirstOrDefault(x => x.SubCategoryId == t.SubCategoryId);
                var s = states.FirstOrDefault(x => x.StateId == t.StateId);
                var p = priorities.FirstOrDefault(x => x.PriorityId == t.PriorityId);
                var it = issueTypes.FirstOrDefault(x => x.IssueTypeId == t.IssueTypeId);

                var b = businessUnits.FirstOrDefault(x => x.BID == t.BID);
                var dep = departments.FirstOrDefault(x => x.DepartmentID == t.DeptId);
                var todep = departments.FirstOrDefault(x => x.DepartmentID == t.ToDeptId);

                var cby = users.FirstOrDefault(x => x.UserId == t.Createdby);
                var mby = users.FirstOrDefault(x => x.UserId == t.Modifyby);
                var rby = users.FirstOrDefault(x => x.UserId == t.Requestedby);
                var aby = users.FirstOrDefault(x => x.UserId == t.Approvedby);
                var rjby = users.FirstOrDefault(x => x.UserId == t.Rejectedby);

                var assignedUsers = assignTickets
                    .Where(a => a.Ticket_Id == t.Ticket_Id)
                    .Select(a => users.FirstOrDefault(u => u.UserId == a.UserId)?.FullName)
                    .Where(name => name != null)
                    .ToList();

                return new TicketDataDTO
                {
                    Ticket_Id = t.Ticket_Id,
                    Ticket_NO = t.Ticket_NO,

                    Createdby = cby?.FullName ?? "N/A",
                    Requestedby = rby?.FullName ?? "N/A",
                    CreatedOn = t.CreatedOn,

                    Modifyby = mby?.FullName ?? "N/A",
                    ModifyOn = t.ModifyOn,

                    Approvedby = aby?.FullName ?? "N/A",
                    ApprovedOn = t.ApprovedOn,

                    Rejectedby = rjby?.FullName ?? "N/A",
                    RejectedOn = t.RejectedOn,

                    CategoryName = c?.CategoryName ?? "N/A",
                    SubCategoryName = supc?.SubCategoryName ?? "N/A",

                    BTxt = b?.DSC ?? "N/A",
                    DeptTxt = dep?.DepartmentName ?? "N/A",
                    ToDeptTxt = todep?.DepartmentName ?? "N/A",

                    PriorityTxt = p?.PriorityTxt ?? "N/A",
                    StateTxt = s?.StateTxt ?? "N/A",
                    IssueTypeName = it?.IssueTypeName ?? "N/A",

                    StartDate = t.StartDate,
                    DueDate = t.DueDate,
                    Subject = t.Subject,
                    DescriptionText = t.DescriptionText,
                    IsApproved = t.IsApproved,

                    AssignedUsers = assignedUsers
                };
            }).ToList();

            return result;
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

        public List<HelpDesk.Db.Membership.aspnet_UsersInRoles> GetUsersInRolesDBGIZA()
        {
            using (var context = new Con_GIZA())
            {
                var query = context.Database.SqlQuery<HelpDesk.Db.Membership.aspnet_UsersInRoles>(
                    "SELECT * FROM aspnet_UsersInRoles").ToList();
                return query;
            }
        }

        public List<HelpDesk.Db.aspnet_UsersInRoles> GetUsersInRoles()
        {
            using (var context = new Giza())
            {
                var query = context.Database.SqlQuery<HelpDesk.Db.aspnet_UsersInRoles>(
                    "SELECT * FROM aspnet_UsersInRoles").ToList();
                return query;
            }
        }

        public List<HelpDesk.Db.DTO.TicketDataDTO> GetTicketsListbyuserid()
        {
            var loggedInUserId = GetLoggedInUserId();

            var ticketsBase = _context.Tickets
                .Where(t => t.IsDeleted != true && t.Createdby == loggedInUserId)
                .ToList();

            var ticketsList = new List<TicketDataDTO>();

            foreach (var t in ticketsBase)
            {
                var category = _context.Categories.FirstOrDefault(c => c.CategoryId == t.CategoryId);
                var subCategory = _context.SubCategories.FirstOrDefault(sc => sc.SubCategoryId == t.SubCategoryId);
                var priority = _context.Priorities.FirstOrDefault(p => p.PriorityId == t.PriorityId);
                var state = _context.States.FirstOrDefault(s => s.StateId == t.StateId);
                var issueType = _context.IssueTypes.FirstOrDefault(it => it.IssueTypeId == t.IssueTypeId);

                var businessUnit = _contextGiza.BusinessUnits.FirstOrDefault(b => b.BID == t.BID);
                var dept = _contextGiza.Departments.FirstOrDefault(d => d.DepartmentID == t.DeptId);
                var toDept = _contextGiza.Departments.FirstOrDefault(d => d.DepartmentID == t.ToDeptId);

                var createdBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == t.Createdby);
                var modifyBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == t.Modifyby);
                var requestedBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == t.Requestedby);
                var approvedBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == t.Approvedby);
                var rejectedBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == t.Rejectedby);

                var assignTickets = _context.AssignTickets
                    .Where(at => at.Ticket_Id == t.Ticket_Id)
                    .ToList();

                var assignedUsers = assignTickets
                    .Select(at => _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == at.UserId)?.FullName ?? "N/A")
                    .ToList();

                var dto = new TicketDataDTO
                {
                    Ticket_Id = t.Ticket_Id,
                    Ticket_NO = t.Ticket_NO,
                    Createdby = createdBy?.FullName ?? "N/A",
                    Requestedby = requestedBy?.FullName ?? "N/A",
                    CreatedOn = t.CreatedOn,
                    CategoryName = category?.CategoryName ?? "N/A",
                    Modifyby = modifyBy?.FullName ?? "N/A",
                    ModifyOn = t.ModifyOn,
                    Approvedby = approvedBy?.FullName ?? "N/A",
                    ApprovedOn = t.ApprovedOn,
                    Rejectedby = rejectedBy?.FullName ?? "N/A",
                    RejectedOn = t.RejectedOn,
                    SubCategoryName = subCategory?.SubCategoryName ?? "N/A",
                    BTxt = businessUnit?.DSC ?? "N/A",
                    DeptTxt = dept?.DepartmentName ?? "N/A",
                    ToDeptTxt = toDept?.DepartmentName ?? "N/A",
                    PriorityTxt = priority?.PriorityTxt ?? "N/A",
                    StateTxt = state?.StateTxt ?? "N/A",
                    IssueTypeName = issueType?.IssueTypeName ?? "N/A",
                    StartDate = t.StartDate,
                    DueDate = t.DueDate,
                    Subject = t.Subject,
                    DescriptionText = t.DescriptionText,
                    IsApproved = t.IsApproved,
                    AssignedUsers = assignedUsers
                };

                ticketsList.Add(dto);
            }

            return ticketsList;
        }

        public List<HelpDesk.Db.DTO.TicketDataDTO> GetPendingTicketsListbyuserid()
        {
            var loggedInUserId = GetLoggedInUserId();

            var ticketsBase = _context.Tickets
                .Where(t => t.IsDeleted != true
                            && t.StateId.HasValue
                            && !(new[] { 2, 4, 7, 8, 9 }.Contains(t.StateId.Value))
                            && t.Createdby == loggedInUserId)
                .ToList();

            var ticketsList = new List<TicketDataDTO>();

            foreach (var t in ticketsBase)
            {
                var category = _context.Categories.FirstOrDefault(c => c.CategoryId == t.CategoryId);
                var subCategory = _context.SubCategories.FirstOrDefault(sc => sc.SubCategoryId == t.SubCategoryId);
                var priority = _context.Priorities.FirstOrDefault(p => p.PriorityId == t.PriorityId);
                var state = _context.States.FirstOrDefault(s => s.StateId == t.StateId);
                var issueType = _context.IssueTypes.FirstOrDefault(it => it.IssueTypeId == t.IssueTypeId);

                var businessUnit = _contextGiza.BusinessUnits.FirstOrDefault(b => b.BID == t.BID);
                var dept = _contextGiza.Departments.FirstOrDefault(d => d.DepartmentID == t.DeptId);
                var toDept = _contextGiza.Departments.FirstOrDefault(d => d.DepartmentID == t.ToDeptId);

                var createdBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == t.Createdby);
                var modifyBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == t.Modifyby);
                var requestedBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == t.Requestedby);
                var approvedBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == t.Approvedby);
                var rejectedBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == t.Rejectedby);

                var assignTickets = _context.AssignTickets
                    .Where(at => at.Ticket_Id == t.Ticket_Id)
                    .ToList();

                var assignedUsers = assignTickets
                    .Select(at => _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == at.UserId)?.FullName ?? "N/A")
                    .ToList();

                var dto = new TicketDataDTO
                {
                    Ticket_Id = t.Ticket_Id,
                    Ticket_NO = t.Ticket_NO,
                    Createdby = createdBy?.FullName ?? "N/A",
                    Requestedby = requestedBy?.FullName ?? "N/A",
                    CreatedOn = t.CreatedOn,
                    CategoryName = category?.CategoryName ?? "N/A",
                    Modifyby = modifyBy?.FullName ?? "N/A",
                    ModifyOn = t.ModifyOn,
                    Approvedby = approvedBy?.FullName ?? "N/A",
                    ApprovedOn = t.ApprovedOn,
                    Rejectedby = rejectedBy?.FullName ?? "N/A",
                    RejectedOn = t.RejectedOn,
                    SubCategoryName = subCategory?.SubCategoryName ?? "N/A",
                    BTxt = businessUnit?.DSC ?? "N/A",
                    DeptTxt = dept?.DepartmentName ?? "N/A",
                    ToDeptTxt = toDept?.DepartmentName ?? "N/A",
                    PriorityTxt = priority?.PriorityTxt ?? "N/A",
                    StateTxt = state?.StateTxt ?? "N/A",
                    IssueTypeName = issueType?.IssueTypeName ?? "N/A",
                    StartDate = t.StartDate,
                    DueDate = t.DueDate,
                    Subject = t.Subject,
                    DescriptionText = t.DescriptionText,
                    IsApproved = t.IsApproved,
                    AssignedUsers = assignedUsers
                };

                ticketsList.Add(dto);
            }

            return ticketsList;
        }


        public string GenerateNextTicketNO()
        {
            string newTicketNO = $"TK-0001/{DateTime.Now.Year}";

            lock (_context)
            {
                var lastTicket = _context.Tickets.OrderByDescending(l => l.CreatedOn)
                                                 .FirstOrDefault();

                if (lastTicket != null)
                {
                    string lastTicketNO = lastTicket.Ticket_NO;
                    int lastNumber;

                    string[] parts = lastTicketNO.Split(new[] { '-', '/' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length > 1 && int.TryParse(parts[1], out lastNumber))
                    {
                        int nextNumber = lastNumber + 1;
                        newTicketNO = $"TK-{nextNumber:D4}/{DateTime.Now.Year}";
                    }
                }

                while (_context.Tickets.Any(t => t.Ticket_NO == newTicketNO))
                {
                    int currentNumber;
                    string[] parts = newTicketNO.Split(new[] { '-', '/' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length > 1 && int.TryParse(parts[1], out currentNumber))
                    {
                        currentNumber++;
                        newTicketNO = $"TK-{currentNumber:D4}/{DateTime.Now.Year}";
                    }
                }

                return newTicketNO;
            }
        }

        public string GenerateNextReopenTicketNO()
        {
            string year = DateTime.Now.Year.ToString();
            string newReopenTicketNO = $"R-TK-0001/{year}";

            lock (_context)
            {
                var lastTicket = _context.ReopenTickets
                                         .AsEnumerable()
                                         .Where(l => l.ReopenTicket_NO.EndsWith($"/{year}"))
                                         .OrderByDescending(l => l.CreatedOn)
                                         .FirstOrDefault();

                if (lastTicket != null)
                {
                    string lastTicketNO = lastTicket.ReopenTicket_NO;
                    int lastNumber;

                    var match = System.Text.RegularExpressions.Regex.Match(lastTicketNO, @"R-TK-(\d{4})/(\d{4})");

                    if (match.Success && int.TryParse(match.Groups[1].Value, out lastNumber))
                    {
                        int nextNumber = lastNumber + 1;
                        newReopenTicketNO = $"R-TK-{nextNumber:D4}/{year}";
                    }
                }

                while (_context.ReopenTickets.Any(t => t.ReopenTicket_NO == newReopenTicketNO))
                {
                    int currentNumber;
                    var match = System.Text.RegularExpressions.Regex.Match(newReopenTicketNO, @"R-TK-(\d{4})/(\d{4})");

                    if (match.Success && int.TryParse(match.Groups[1].Value, out currentNumber))
                    {
                        currentNumber++;
                        newReopenTicketNO = $"R-TK-{currentNumber:D4}/{year}";
                    }
                }

                return newReopenTicketNO;
            }
        }

        public void AddCategory(string categoryname)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var newCategory = new HelpDesk.Db.Category
                    {
                        CategoryName = categoryname,
                    };
                    _context.Categories.Add(newCategory);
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

        public void AddSubCategory(string subcategoryname, int categoryId)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var newSubCategory = new HelpDesk.Db.SubCategory
                    {
                        SubCategoryName = subcategoryname,
                        CategoryId = categoryId
                    };
                    _context.SubCategories.Add(newSubCategory);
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

        public void TicketApproval(Guid ticket_ID, Guid approvedby)
        {
            var existingTicket = _context.Tickets.Find(ticket_ID);
            if (existingTicket != null)
            {
                existingTicket.Approvedby = approvedby;
                existingTicket.ApprovedOn = DateTime.Now;
                existingTicket.IsApproved = true;
                _context.SaveChanges();
            }
        }

        public Guid AddTicket(string ticket_NO, int bid,
            int deptid, int priorityid, int categoryId, int subCategoryId, int IssueTypeId, string subject,
            string description, string descriptiontxt, string notes, Guid requestedby, Guid createdby)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {


                    var newTicket = new HelpDesk.Db.Ticket
                    {
                        Ticket_Id = Guid.NewGuid(),
                        Ticket_NO = ticket_NO,
                        BID = bid,
                        DeptId = deptid,
                        ToDeptId = 1,
                        PriorityId = priorityid,
                        CategoryId = categoryId,
                        SubCategoryId = subCategoryId,
                        StateId = 9,
                        IssueTypeId = IssueTypeId,
                        Subject = subject,
                        Description = description,
                        DescriptionText = descriptiontxt,
                        Notes = notes,
                      
                        Requestedby = requestedby,
                        Createdby = createdby,
                        CreatedOn = DateTime.Now,
                        IsApproved = false,
                        
                        IsDeleted = false,
                    };
                    _context.Tickets.Add(newTicket);
                    _context.SaveChanges();


                   // UpdateTicketResponseMessage(newTicket.Ticket_Id);


                    transaction.Commit();
                    return newTicket.Ticket_Id;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void UpdateTicketResponseMessage(Guid ticketId)
        {
            var ticket = _context.Tickets.FirstOrDefault(t => t.Ticket_Id == ticketId);
            if (ticket == null)
                throw new Exception("Ticket not found");

            var issueType = _context.IssueTypes.FirstOrDefault(i => i.IssueTypeId == ticket.IssueTypeId);
            if (issueType == null)
                throw new Exception("IssueType not found");

            if (!ticket.StartDate.HasValue)
                throw new Exception("StartDate is not set for this ticket.");

            DateTime baseDate = ticket.StartDate.Value;
            DateTime targetDate = baseDate;

            var holidays = _context.Holidays
                .AsEnumerable()
                .Select(h => h.HolidayDate.Date)
                .ToHashSet();

            TimeSpan workStart = new TimeSpan(9, 0, 0); 
            TimeSpan workEnd = new TimeSpan(17, 0, 0); 

            if ((issueType.Days ?? 0) > 0)
            {
                int daysToAdd = issueType.Days.Value;
                int addedDays = 0;

                while (addedDays < daysToAdd)
                {
                    targetDate = targetDate.AddDays(1);

                    if (holidays.Contains(targetDate.Date) || targetDate.DayOfWeek == DayOfWeek.Friday || targetDate.DayOfWeek == DayOfWeek.Saturday)
                        continue;

                    addedDays++;
                }

                targetDate = targetDate.Date + workStart; 

                if ((issueType.Hours ?? 0) > 0 || (issueType.Minutes ?? 0) > 0)
                {
                    targetDate = targetDate.AddHours(issueType.Hours ?? 0)
                                           .AddMinutes(issueType.Minutes ?? 0);

                    if (targetDate.TimeOfDay > workEnd)
                    {
                        targetDate = targetDate.Date.AddDays(1).Add(workStart); 
                    }
                }
            }
            else if ((issueType.Hours ?? 0) > 0 || (issueType.Minutes ?? 0) > 0)
            {
                targetDate = new DateTime(
                    baseDate.Year, baseDate.Month, baseDate.Day,
                    baseDate.Hour, baseDate.Minute, baseDate.Second)
                    .AddHours(issueType.Hours ?? 0)
                    .AddMinutes(issueType.Minutes ?? 0);

                if (targetDate.TimeOfDay > workEnd)
                {
                    targetDate = targetDate.Date.AddDays(1).Add(workStart); 
                }
            }

            string responseMessage = $"{issueType.Message} - On DateTime: {targetDate:yyyy-MM-dd HH:mm:ss}";

            ticket.ResponseMessage = responseMessage;
            ticket.ResolvedDate = targetDate;
            _context.SaveChanges();
        }





        public void AddOrUpdateLeadTime(Guid ticket_ID, DateTime? startdate, DateTime? enddate, Guid createdby)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    if (startdate == null || enddate == null)
                    {
                        throw new ArgumentException("StartDate and EndDate must not be null.");
                    }

                    var existingLeadTime = _context.ScheduleTime.FirstOrDefault(lt => lt.Ticket_Id == ticket_ID);
                    var timeSpan = enddate.Value - startdate.Value;
                    if (existingLeadTime != null)
                    {
                        existingLeadTime.StartDate = startdate;
                        existingLeadTime.EndDate = enddate;
                        existingLeadTime.Days = (int)timeSpan.TotalDays;
                        existingLeadTime.Hours = timeSpan.Hours;
                        existingLeadTime.Minutes = timeSpan.Minutes;
                        existingLeadTime.Seconds = timeSpan.Seconds;
                        existingLeadTime.Modifyby = createdby;
                        existingLeadTime.ModifyOn = DateTime.Now;
                        _context.SaveChanges();
                    }
                    else
                    {
                        var newLeadTime = new HelpDesk.Db.ScheduleTime
                        {
                            Ticket_Id = ticket_ID,
                            StartDate = startdate,
                            EndDate = enddate,
                            Days = (int)timeSpan.TotalDays,
                            Hours = timeSpan.Hours,
                            Minutes = timeSpan.Minutes,
                            Seconds = timeSpan.Seconds,
                            Modifyby = createdby,
                            ModifyOn = DateTime.Now,
                        };

                        _context.ScheduleTime.Add(newLeadTime);
                    }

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

        public void UpdateTicket(Guid ticket_ID, int businessUnit, int department,
              int priority, int categoryId, int subCategoryId, int state, int issueTypeId, Guid requestedby, string subject, string description, string descriptiontext,
              string notes, DateTime? startDate, DateTime? dueDate, Guid modifyBy)
        {
            var existingTicket = _context.Tickets.Find(ticket_ID);
            if (existingTicket != null)
            {
                existingTicket.BID = businessUnit;
                existingTicket.DeptId = department;
                existingTicket.PriorityId = priority;
                existingTicket.CategoryId = categoryId;
                existingTicket.SubCategoryId = subCategoryId;
                existingTicket.StateId = state;
                existingTicket.IssueTypeId = issueTypeId;
                existingTicket.Requestedby = requestedby;
                existingTicket.Subject = subject;
                existingTicket.Description = description;
                existingTicket.DescriptionText = descriptiontext;
                existingTicket.Notes = notes;
                existingTicket.StartDate = startDate;
                existingTicket.DueDate = dueDate;
                existingTicket.Modifyby = modifyBy;
                existingTicket.ModifyOn = DateTime.Now;
                _context.SaveChanges();
            }
        }

        public void UpdateTicketToComplete(Guid ticket_ID, int stateId, Guid modifyby)
        {
            var existingTicket = _context.Tickets.Find(ticket_ID);
            if (existingTicket != null)
            {
                existingTicket.StateId = stateId;
                existingTicket.DueDate = DateTime.Now;
                existingTicket.Modifyby = modifyby;
                existingTicket.ModifyOn = DateTime.Now;
                _context.SaveChanges();
            }
        }

        public void UpdateTicketToCancel(Guid ticket_ID, int stateId, Guid modifyby)
        {
            var existingTicket = _context.Tickets.Find(ticket_ID);
            if (existingTicket != null)
            {
                existingTicket.StateId = stateId;
                existingTicket.DueDate = DateTime.Now;
                existingTicket.Modifyby = modifyby;
                existingTicket.ModifyOn = DateTime.Now;
                _context.SaveChanges();
            }
        }

        public Guid AssignTicket(Guid ticket_Id, Guid userid, Guid createdby)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var existingAssignment = _context.AssignTickets
                        .FirstOrDefault(at => at.Ticket_Id == ticket_Id && at.UserId == userid);
                    if (existingAssignment != null)
                    {
                        return Guid.Empty;
                    }
                    var assignTicket = new HelpDesk.Db.AssignTicket
                    {
                        ID = Guid.NewGuid(),
                        Ticket_Id = ticket_Id,
                        UserId = userid,
                        Createdby = createdby,
                        CreatedOn = DateTime.Now,
                    };
                    _context.AssignTickets.Add(assignTicket);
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

        public Guid AddReply(Guid ticket_ID, string reply, Guid createdBy)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var newReply = new HelpDesk.Db.Replying
                    {
                        Reply_ID = Guid.NewGuid(),
                        Ticket_ID = ticket_ID,
                        Reply = reply,
                        CreatedBy = createdBy,
                        CreatedDate = DateTime.Now,
                        ModifyDate = null,
                        IsDeleted = false,
                    };
                    _context.Replyings.Add(newReply);
                    _context.SaveChanges();

                    transaction.Commit();
                    return newReply.Reply_ID;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void UpdateTicketToComplete(Guid ticket_ID, Guid modifyBy)
        {
            var existingTicket = _context.Tickets.Find(ticket_ID);
            if (existingTicket != null)
            {
                existingTicket.StateId = 2;
                existingTicket.Modifyby = modifyBy;
                existingTicket.DueDate = DateTime.Now;
                existingTicket.ModifyOn = DateTime.Now;
                _context.SaveChanges();
            }
        }

        public void UpdateTicketToCancel(Guid ticket_ID, Guid modifyBy)
        {
            var existingTicket = _context.Tickets.Find(ticket_ID);
            if (existingTicket != null)
            {
                existingTicket.StateId = 7;
                existingTicket.Modifyby = modifyBy;
                existingTicket.DueDate = DateTime.Now;
                existingTicket.ModifyOn = DateTime.Now;
                _context.SaveChanges();
            }
        }


        public void RejectTicket(Guid ticket_ID, Guid rejectedby, int stateId)
        {
            var existingTicket = _context.Tickets.Find(ticket_ID);
            if (existingTicket != null)
            {
                existingTicket.StateId = 8;
                existingTicket.Rejectedby = rejectedby;
                existingTicket.DueDate = DateTime.Now;
                existingTicket.RejectedOn = DateTime.Now;
                _context.SaveChanges();
            }
        }




        public HelpDesk.Db.DTO.TicketDataDTO GetTicketDataByID(Guid id)
        {
            var ticketEntity = _context.Tickets.FirstOrDefault(t => t.Ticket_Id == id);
            if (ticketEntity == null)
                return null;

            var businessUnit = _contextGiza.BusinessUnits.FirstOrDefault(b => b.BID == ticketEntity.BID);
            var dept = _contextGiza.Departments.FirstOrDefault(d => d.DepartmentID == ticketEntity.DeptId);
            var toDept = _contextGiza.Departments.FirstOrDefault(d => d.DepartmentID == ticketEntity.ToDeptId);

            var createdBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == ticketEntity.Createdby);
            var requestedBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == ticketEntity.Requestedby);
            var modifyBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == ticketEntity.Modifyby);
            var approvedBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == ticketEntity.Approvedby);
            var rejectedBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == ticketEntity.Rejectedby);

            var category = _context.Categories.FirstOrDefault(c => c.CategoryId == ticketEntity.CategoryId);
            var subCategory = _context.SubCategories.FirstOrDefault(sc => sc.SubCategoryId == ticketEntity.SubCategoryId);
            var priority = _context.Priorities.FirstOrDefault(p => p.PriorityId == ticketEntity.PriorityId);
            var state = _context.States.FirstOrDefault(s => s.StateId == ticketEntity.StateId);
            var issueType = _context.IssueTypes.FirstOrDefault(it => it.IssueTypeId == ticketEntity.IssueTypeId);
            var scheduleTime = _context.ScheduleTime.FirstOrDefault(st => st.Ticket_Id == ticketEntity.Ticket_Id);
            var reopenTicket = _context.ReopenTickets.FirstOrDefault(r => r.Ticket_Id == ticketEntity.Ticket_Id);

            var dto = new TicketDataDTO
            {
                Ticket_Id = ticketEntity.Ticket_Id,
                Ticket_NO = ticketEntity.Ticket_NO ?? "N/A",
                ReopenTicket_NO = reopenTicket?.ReopenTicket_NO ?? "N/A",
                Createdby = createdBy?.FullName ?? "N/A",
                Requestedby = requestedBy?.FullName ?? "N/A",
                CreatedOn = ticketEntity.CreatedOn,
                Modifyby = modifyBy?.FullName ?? "N/A",
                ModifyOn = ticketEntity.ModifyOn,
                StartDate = ticketEntity.StartDate,
                DueDate = ticketEntity.DueDate,
                Approvedby = approvedBy?.FullName ?? "N/A",
                ApprovedOn = ticketEntity.ApprovedOn,
                Rejectedby = rejectedBy?.FullName ?? "N/A",
                RejectedOn = ticketEntity.RejectedOn,
                CategoryName = category?.CategoryName ?? "N/A",
                CategoryId = ticketEntity.CategoryId,
                SubCategoryName = subCategory?.SubCategoryName ?? "N/A",
                SubCategoryId = ticketEntity.SubCategoryId,
                BTxt = businessUnit?.DSC ?? "N/A",
                DeptTxt = dept?.DepartmentName ?? "N/A",
                ToDeptTxt = toDept?.DepartmentName ?? "N/A",
                PriorityTxt = priority?.PriorityTxt ?? "N/A",
                PriorityId = ticketEntity.PriorityId,
                StateTxt = state?.StateTxt ?? "N/A",
                StateId = ticketEntity.StateId,
                IssueTypeId = ticketEntity.IssueTypeId,
                IssueTypeName = issueType?.IssueTypeName ?? "N/A",
                Subject = ticketEntity.Subject ?? "N/A",
                Description = ticketEntity.Description ?? "N/A",
                DescriptionText = ticketEntity.DescriptionText ?? "N/A",
                Notes = ticketEntity.Notes ?? "N/A",
                LeadTimeStartDate = scheduleTime?.StartDate,
                LeadTimeEndDate = scheduleTime?.EndDate,
                LeadTimeDays = scheduleTime?.Days,
                LeadTimeHours = scheduleTime?.Hours,
                LeadTimeMinutes = scheduleTime?.Minutes,
                LeadTimeSeconds = scheduleTime?.Seconds,
                IsApproved = ticketEntity.IsApproved,
                Message = ticketEntity.ResponseMessage ?? ""
            };

            return dto;
        }

        public List<TicketReplyingDTO> GetRepliesByTicketID(Guid ticketID)
        {
            var replies = _context.Replyings
                .Where(r => r.Ticket_ID == ticketID)
                .ToList();

            var tickets = _context.Tickets
                .Where(t => t.Ticket_Id == ticketID)
                .ToList();

            var users = _contextGiza.UsersInfoes.ToList();

            var files = _context.UploadedFiles.ToList();

            var result = (from r in replies
                          let ticket = tickets.FirstOrDefault(t => t.Ticket_Id == r.Ticket_ID)
                          let user = users.FirstOrDefault(u => u.UserId == r.CreatedBy)
                          let file = files.FirstOrDefault(f => f.Reply_ID == r.Reply_ID && f.Ticket_ID == r.Ticket_ID)
                          select new TicketReplyingDTO
                          {
                              UploadedFileID = file?.UploadedFileID,
                              Reply_ID = r.Reply_ID,
                              Ticket_ID = r.Ticket_ID,
                              Reply = r.Reply,
                              CreatedBy = user?.FullName ?? "N/A",
                              CreatedDate = r.CreatedDate,
                              HashFileName = file?.HashFileName
                          }).ToList();

            return result;
        }

        public void SaveOrUpdateTicketRating(Guid ticketId, int ratingValue, Guid createdby)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var existingRating = _context.Ratings.FirstOrDefault(r => r.Ticket_Id == ticketId);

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
                            Ticket_Id = ticketId,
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

        public int? GetTicketRatingByTicketId(Guid ticketId)
        {
            try
            {
                var rating = _context.Ratings.FirstOrDefault(r => r.Ticket_Id == ticketId);

                return rating?.RatingValue;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving the ticket rating.", ex);
            }
        }


        public void AddIssueType(string issuetypeName, string Description, string message, int days, int hours, int minutes)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var newransaction = new HelpDesk.Db.IssueTypes
                    {
                        IssueTypeName = issuetypeName,
                        Description = Description,
                        Message = message,
                        Days = days,
                        Hours = hours,
                        Minutes = minutes,

                    };
                    _context.IssueTypes.Add(newransaction);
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

        public void AddPriority(string priorityTxt)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var newransaction = new HelpDesk.Db.Priority
                    {
                        PriorityTxt = priorityTxt,
                        IssueTypeId = null


                    };
                    _context.Priorities.Add(newransaction);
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

        public void EditIssueType(int IssueTypeId,
           string IssueType, string Description, string Message, int days, int hours, int minutes)
        {
            var existingIssueType = _context.IssueTypes.Find(IssueTypeId);
            if (existingIssueType != null)
            {
                existingIssueType.IssueTypeName = IssueType;
                existingIssueType.Description = Description;
                existingIssueType.Message = Message;
                existingIssueType.Days = days;
                existingIssueType.Hours = hours;
                existingIssueType.Minutes = minutes;
                _context.SaveChanges();
            }
        }


        public void EditPriortiy(int PriorityId, string priority, int IssueTypeId)
        {
            var existingpriority = _context.Priorities.Find(PriorityId);
            if (existingpriority != null)
            {
                existingpriority.PriorityTxt = priority;
                existingpriority.IssueTypeId = IssueTypeId;

                _context.SaveChanges();
            }
        }
        public bool DeletePriortiy(int id)
        {
            try
            {
                var record = _context.Priorities.FirstOrDefault(k => k.PriorityId == id);
                if (record != null)
                {
                    _context.Priorities.Remove(record);
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DeleteHoliday(DateTime HolidayDate)
        {
            try
            {
                var record = _context.Holidays.FirstOrDefault(k => k.HolidayDate == HolidayDate);
                if (record != null)
                {
                    _context.Holidays.Remove(record);
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool DeleteIssueType(int id)
        {
            try
            {
                var record = _context.IssueTypes.FirstOrDefault(k => k.IssueTypeId == id);
                if (record != null)
                {
                    _context.IssueTypes.Remove(record);
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }



        public List<HelpDesk.Db.DTO.TicketDataDTO> GetDraftTicketsListbyuserid()
        {
            var loggedInUserId = GetLoggedInUserId();

            var ticketsBase = _context.Tickets
                .Where(t => t.IsDeleted != true && t.Createdby == loggedInUserId && t.StateId == 9)
                .ToList();

            var ticketsList = new List<TicketDataDTO>();

            foreach (var t in ticketsBase)
            {
                var category = _context.Categories.FirstOrDefault(c => c.CategoryId == t.CategoryId);
                var subCategory = _context.SubCategories.FirstOrDefault(sc => sc.SubCategoryId == t.SubCategoryId);
                var priority = _context.Priorities.FirstOrDefault(p => p.PriorityId == t.PriorityId);
                var state = _context.States.FirstOrDefault(s => s.StateId == t.StateId);
                var issueType = _context.IssueTypes.FirstOrDefault(it => it.IssueTypeId == t.IssueTypeId);

                var businessUnit = _contextGiza.BusinessUnits.FirstOrDefault(b => b.BID == t.BID);
                var dept = _contextGiza.Departments.FirstOrDefault(d => d.DepartmentID == t.DeptId);
                var toDept = _contextGiza.Departments.FirstOrDefault(d => d.DepartmentID == t.ToDeptId);

                var createdBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == t.Createdby);
                var modifyBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == t.Modifyby);
                var requestedBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == t.Requestedby);
                var approvedBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == t.Approvedby);
                var rejectedBy = _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == t.Rejectedby);


                var assignTickets = _context.AssignTickets
                    .Where(at => at.Ticket_Id == t.Ticket_Id)
                    .ToList();

                var assignedUsers = assignTickets
                    .Select(at => _contextGiza.UsersInfoes.FirstOrDefault(u => u.UserId == at.UserId)?.FullName ?? "N/A")
                    .ToList();


                var dto = new TicketDataDTO
                {
                    Ticket_Id = t.Ticket_Id,
                    Ticket_NO = t.Ticket_NO,
                    Createdby = createdBy?.FullName ?? "N/A",
                    Requestedby = requestedBy?.FullName ?? "N/A",
                    CreatedOn = t.CreatedOn,
                    CategoryName = category?.CategoryName ?? "N/A",
                    Modifyby = modifyBy?.FullName ?? "N/A",
                    ModifyOn = t.ModifyOn,
                    Approvedby = approvedBy?.FullName ?? "N/A",
                    ApprovedOn = t.ApprovedOn,
                    Rejectedby = rejectedBy?.FullName ?? "N/A",
                    RejectedOn = t.RejectedOn,
                    SubCategoryName = subCategory?.SubCategoryName ?? "N/A",
                    BTxt = businessUnit?.DSC ?? "N/A",
                    DeptTxt = dept?.DepartmentName ?? "N/A",
                    ToDeptTxt = toDept?.DepartmentName ?? "N/A",
                    PriorityTxt = priority?.PriorityTxt ?? "N/A",
                    StateTxt = state?.StateTxt ?? "N/A",
                    IssueTypeName = issueType?.IssueTypeName ?? "N/A",
                    StartDate = t.StartDate,
                    DueDate = t.DueDate,
                    Subject = t.Subject,
                    DescriptionText = t.DescriptionText,
                    IsApproved = t.IsApproved,
                    AssignedUsers = assignedUsers
                };

                ticketsList.Add(dto);
            }

            return ticketsList;
        }

        public void SendTicket(Guid ticket_ID)
        {
            var existingTicket = _context.Tickets.Find(ticket_ID);
            if (existingTicket != null)
            {
                existingTicket.StateId = 11;
                existingTicket.StartDate = DateTime.Now;

                _context.SaveChanges();

                UpdateTicketResponseMessage(ticket_ID);
            }
        }

        public void OpenTicket(Guid ticket_ID)
        {
            var existingTicket = _context.Tickets.Find(ticket_ID);
            if (existingTicket != null)
            {
                existingTicket.StateId = 5;
                _context.SaveChanges();
            }
        }


        public void ReopenTickets(Guid ticket_Id, string ticket_no, string rticket_no, Guid createdby)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var existingReopenTicket = _context.ReopenTickets
                        .FirstOrDefault(rt => rt.Ticket_Id == ticket_Id && rt.Ticket_NO == ticket_no);

                    if (existingReopenTicket != null)
                    {
                        existingReopenTicket.ReopenTicket_NO = rticket_no;
                        existingReopenTicket.CreatedBy = createdby;
                        existingReopenTicket.CreatedOn = DateTime.Now;
                    }
                    else
                    {
                        var newTransaction = new HelpDesk.Db.ReopenTicket
                        {
                            Ticket_Id = ticket_Id,
                            Ticket_NO = ticket_no,
                            ReopenTicket_NO = rticket_no,
                            CreatedBy = createdby,
                            CreatedOn = DateTime.Now,
                        };
                        _context.ReopenTickets.Add(newTransaction);
                    }

                    var existingTicket = _context.Tickets.FirstOrDefault(t => t.Ticket_Id == ticket_Id);
                    if (existingTicket != null)
                    {
                        existingTicket.StateId = 10;
                        existingTicket.Modifyby = createdby;
                        existingTicket.ModifyOn = DateTime.Now;
                    }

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



        public void AddHolidays(DateTime holidaydate, string holidayname   )
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var newHoliday = new HelpDesk.Db.Holidays
                    {
                        HolidayDate = holidaydate,
                        HolidayName = holidayname,
                    };
                    _context.Holidays.Add(newHoliday);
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
    }
}