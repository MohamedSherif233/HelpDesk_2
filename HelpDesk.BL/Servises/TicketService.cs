using HelpDesk.Db;
using HelpDesk.Db.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Web;

namespace HelpDesk.BL.Servises
{
    public class TicketService
    {
        private readonly HelpDesk.Db.Giza _context;
        public TicketService(HelpDesk.Db.Giza context)
        {
            _context = context;
        }


        public Dictionary<string, int> GetStateCounts()
        {
            var stateCounts = _context.Tickets
                .Where(t => !t.IsDeleted.HasValue || !t.IsDeleted.Value) // Exclude deleted tickets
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
            return _context.BusinessUnits.ToList();
        }
        public List<HelpDesk.Db.Department> GetDepartment()
        {
            return _context.Departments.ToList();
        }

        public List<HelpDesk.Db.Category> GetCategory()
        {
            return _context.Categories.ToList();
        }
        public List<HelpDesk.Db.Department> GetToDepartment()
        {
            return _context.Departments.Where(t => t.DeptId == 1).ToList();
        }
        public List<HelpDesk.Db.Priority> GetPriority()
        {
            return _context.Priorities.ToList();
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
        public List<HelpDesk.Db.aspnet_Users> GetUsers()
        {
            return _context.aspnet_Users.ToList();
        }
        public List<HelpDesk.Db.aspnet_Users> GetUsersAdmin()
        {
            var adminRoleId = new Guid("b37cebad-0c75-44ea-934c-5cd8305dca43");

            return _context.aspnet_Users
                .Where(u => u.aspnet_Roles.Any(r => r.RoleName == "admin" || r.RoleId == adminRoleId))
                .ToList();
        }


        public List<HelpDesk.Db.aspnet_Roles> GetRoles()
        {
            return _context.aspnet_Roles.ToList();
        }


        //public Guid AssignRole(Guid userId, Guid roleId)
        //{
        //    using (var transaction = _context.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            var newAssign = new HelpDesk.Db.aspnet_UsersInRoles
        //            {
        //                UserId = userId,
        //                RoleId = roleId
        //            };
        //            _context.aspnet_UsersInRoles.Add(newAssign);
        //            _context.SaveChanges();

        //            transaction.Commit();
        //            return roleId; // Return the roleId or any other relevant value
        //        }
        //        catch (Exception)
        //        {
        //            transaction.Rollback();
        //            throw;
        //        }
        //    }
        //}
        public List<HelpDesk.Db.DTO.AssignTicketDTO> GetAssignedTickets(Guid ticketId)
        {
            var tickets = (from assignTicket in _context.AssignTickets
                           join ticket in _context.Tickets
                           on assignTicket.Ticket_Id equals ticket.Ticket_Id
                           join user in _context.aspnet_Users on assignTicket.UserId equals user.UserId
                           where assignTicket.Ticket_Id == ticketId
                           select new HelpDesk.Db.DTO.AssignTicketDTO
                           {
                               FullName = user.FullName
                           }).ToList();

            return tickets;
        }
        //public List<HelpDesk.Db.DTO.TicketDataDTO> GetTickets()
        //{
        //    var tickets = (from t in _context.Tickets
        //                   join c in _context.Categories on t.CategoryId equals c.CategoryId into cj
        //                   from c in cj.DefaultIfEmpty()
        //                   join supc in _context.SubCategories on t.SubCategoryId equals supc.SubCategoryId into supcj
        //                   from supc in supcj.DefaultIfEmpty()
        //                   join b in _context.BusinessUnits on t.BID equals b.BID into bj
        //                   from b in bj.DefaultIfEmpty()
        //                   join dep in _context.Departments on t.DeptId equals dep.DeptId into depj
        //                   from dep in depj.DefaultIfEmpty()
        //                   join todep in _context.Departments on t.ToDeptId equals todep.DeptId into todepj
        //                   from todep in todepj.DefaultIfEmpty()
        //                   join s in _context.States on t.StateId equals s.StateId into sj
        //                   from s in sj.DefaultIfEmpty()
        //                   join p in _context.Priorities on t.PriorityId equals p.PriorityId into pj
        //                   from p in pj.DefaultIfEmpty()
        //                   join cby in _context.aspnet_Users on t.Createdby equals cby.UserId into cbyj
        //                   from cby in cbyj.DefaultIfEmpty()
        //                   join mby in _context.aspnet_Users on t.Modifyby equals mby.UserId into mbyj
        //                   from mby in mbyj.DefaultIfEmpty()
        //                   join rby in _context.aspnet_Users on t.Requestedby equals rby.UserId into rbyj
        //                   from rby in rbyj.DefaultIfEmpty()
        //                   where t.IsDeleted != true
        //                   select new TicketDataDTO
        //                   {
        //                       Ticket_Id = t.Ticket_Id,
        //                       Ticket_NO = t.Ticket_NO,
        //                       Createdby = cby.FullName ?? "N/A",
        //                       Requestedby = rby.FullName ?? "N/A",
        //                       CreatedOn = t.CreatedOn,
        //                       CategoryName = c.CategoryName ?? "N/A",
        //                       Modifyby = mby.FullName ?? "N/A",
        //                       ModifyOn = t.ModifyOn,
        //                       SubCategoryName = supc.SubCategoryName ?? "N/A",
        //                       BTxt = b.BTxt ?? "N/A",
        //                       DeptTxt = dep.DeptTxt ?? "N/A",
        //                       ToDeptTxt = todep.DeptTxt ?? "N/A",
        //                       PriorityTxt = p.PriorityTxt ?? "N/A",
        //                       StateTxt = s.StateTxt ?? "N/A",
        //                       StartDate = t.StartDate,
        //                       DueDate = t.DueDate,
        //                       Subject = t.Subject ?? "N/A",
        //                       Description = t.Description ?? "N/A",
        //                       Notes = t.Notes ?? "N/A",



        //                   }).ToList();

        //    return tickets;
        //}

        public List<HelpDesk.Db.DTO.TicketDataDTO> GetTickets()
        {
            // استرجاع التذاكر من قاعدة البيانات أولاً
            var ticketEntities = (from t in _context.Tickets
                                  join c in _context.Categories on t.CategoryId equals c.CategoryId into cj
                                  from c in cj.DefaultIfEmpty()
                                  join supc in _context.SubCategories on t.SubCategoryId equals supc.SubCategoryId into supcj
                                  from supc in supcj.DefaultIfEmpty()
                                  join b in _context.BusinessUnits on t.BID equals b.BID into bj
                                  from b in bj.DefaultIfEmpty()
                                  join dep in _context.Departments on t.DeptId equals dep.DeptId into depj
                                  from dep in depj.DefaultIfEmpty()
                                  join todep in _context.Departments on t.ToDeptId equals todep.DeptId into todepj
                                  from todep in todepj.DefaultIfEmpty()
                                  join s in _context.States on t.StateId equals s.StateId into sj
                                  from s in sj.DefaultIfEmpty()
                                  join p in _context.Priorities on t.PriorityId equals p.PriorityId into pj
                                  from p in pj.DefaultIfEmpty()
                                  join cby in _context.aspnet_Users on t.Createdby equals cby.UserId into cbyj
                                  from cby in cbyj.DefaultIfEmpty()
                                  join mby in _context.aspnet_Users on t.Modifyby equals mby.UserId into mbyj
                                  from mby in mbyj.DefaultIfEmpty()
                                  join rby in _context.aspnet_Users on t.Requestedby equals rby.UserId into rbyj
                                  from rby in rbyj.DefaultIfEmpty()
                                  where t.IsDeleted != true
                                  select new
                                  {
                                      t.Ticket_Id,
                                      t.Ticket_NO,
                                      Createdby = cby.FullName ?? "N/A",
                                      Requestedby = rby.FullName ?? "N/A",
                                      t.CreatedOn,
                                      CategoryName = c.CategoryName ?? "N/A",
                                      Modifyby = mby.FullName ?? "N/A",
                                      t.ModifyOn,
                                      SubCategoryName = supc.SubCategoryName ?? "N/A",
                                      BTxt = b.BTxt ?? "N/A",
                                      DeptTxt = dep.DeptTxt ?? "N/A",
                                      ToDeptTxt = todep.DeptTxt ?? "N/A",
                                      PriorityTxt = p.PriorityTxt ?? "N/A",
                                      StateTxt = s.StateTxt ?? "N/A",
                                      t.StartDate,
                                      t.DueDate,
                                      t.Subject,
                                      t.Description,
                                      t.Notes
                                  }).ToList();

            var tickets = ticketEntities.Select(t => new TicketDataDTO
            {
                Ticket_Id = t.Ticket_Id,
                Ticket_NO = t.Ticket_NO,
                Createdby = t.Createdby,
                Requestedby = t.Requestedby,
                CreatedOn = t.CreatedOn,
                CategoryName = t.CategoryName,
                Modifyby = t.Modifyby,
                ModifyOn = t.ModifyOn,
                SubCategoryName = t.SubCategoryName,
                BTxt = t.BTxt,
                DeptTxt = t.DeptTxt,
                ToDeptTxt = t.ToDeptTxt,
                PriorityTxt = t.PriorityTxt,
                StateTxt = t.StateTxt,
                StartDate = t.StartDate,
                DueDate = t.DueDate,
                Subject = t.Subject,
                Description = t.Description,
                Notes = t.Notes,
                AssignedUsers = (from at in _context.AssignTickets
                                 join u in _context.aspnet_Users on at.UserId equals u.UserId
                                 where at.Ticket_Id == t.Ticket_Id
                                 select u.FullName).ToList() ?? new List<string>()
            }).ToList();

            return tickets;
        }



        public List<HelpDesk.Db.DTO.TicketDataDTO> GetPendingTickets()
        {
            var tickets = (from t in _context.Tickets
                           join c in _context.Categories on t.CategoryId equals c.CategoryId into cj
                           from c in cj.DefaultIfEmpty()
                           join supc in _context.SubCategories on t.SubCategoryId equals supc.SubCategoryId into supcj
                           from supc in supcj.DefaultIfEmpty()
                           join b in _context.BusinessUnits on t.BID equals b.BID into bj
                           from b in bj.DefaultIfEmpty()
                           join dep in _context.Departments on t.DeptId equals dep.DeptId into depj
                           from dep in depj.DefaultIfEmpty()
                           join todep in _context.Departments on t.ToDeptId equals todep.DeptId into todepj
                           from todep in todepj.DefaultIfEmpty()
                           join s in _context.States on t.StateId equals s.StateId into sj
                           from s in sj.DefaultIfEmpty()
                           join p in _context.Priorities on t.PriorityId equals p.PriorityId into pj
                           from p in pj.DefaultIfEmpty()
                           join cby in _context.aspnet_Users on t.Createdby equals cby.UserId into cbyj
                           from cby in cbyj.DefaultIfEmpty()
                           join mby in _context.aspnet_Users on t.Modifyby equals mby.UserId into mbyj
                           from mby in mbyj.DefaultIfEmpty()
                           join rby in _context.aspnet_Users on t.Requestedby equals rby.UserId into rbyj
                           from rby in rbyj.DefaultIfEmpty()
                           where t.IsDeleted != true && t.StateId.HasValue && !(new[] { 2, 4, 7 }.Contains(t.StateId.Value))
                           select new
                           {
                               t.Ticket_Id,
                               t.Ticket_NO,
                               Createdby = cby.FullName ?? "N/A",
                               Requestedby = rby.FullName ?? "N/A",
                               t.CreatedOn,
                               CategoryName = c.CategoryName ?? "N/A",
                               Modifyby = mby.FullName ?? "N/A",
                               t.ModifyOn,
                               SubCategoryName = supc.SubCategoryName ?? "N/A",
                               BTxt = b.BTxt ?? "N/A",
                               DeptTxt = dep.DeptTxt ?? "N/A",
                               ToDeptTxt = todep.DeptTxt ?? "N/A",
                               PriorityTxt = p.PriorityTxt ?? "N/A",
                               StateTxt = s.StateTxt ?? "N/A",
                               t.StartDate,
                               t.DueDate,
                               t.Subject,
                               t.Description,
                               t.Notes
                           }).ToList();

            var ticketDTOs = tickets.Select(t => new TicketDataDTO
            {
                Ticket_Id = t.Ticket_Id,
                Ticket_NO = t.Ticket_NO,
                Createdby = t.Createdby,
                Requestedby = t.Requestedby,
                CreatedOn = t.CreatedOn,
                CategoryName = t.CategoryName,
                Modifyby = t.Modifyby,
                ModifyOn = t.ModifyOn,
                SubCategoryName = t.SubCategoryName,
                BTxt = t.BTxt,
                DeptTxt = t.DeptTxt,
                ToDeptTxt = t.ToDeptTxt,
                PriorityTxt = t.PriorityTxt,
                StateTxt = t.StateTxt,
                StartDate = t.StartDate,
                DueDate = t.DueDate,
                Subject = t.Subject,
                Description = t.Description,
                Notes = t.Notes,
                AssignedUsers = (from at in _context.AssignTickets
                                 join u in _context.aspnet_Users on at.UserId equals u.UserId
                                 where at.Ticket_Id == t.Ticket_Id
                                 select u.FullName).ToList() ?? new List<string>()
            }).ToList();

            return ticketDTOs;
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
            using (HelpDesk.Db.Giza context = new HelpDesk.Db.Giza())
            {
                var userProfile = context.aspnet_Users.FirstOrDefault(u => u.UserName == username);
                return userProfile?.UserId ?? Guid.Empty; 
            }
        }
        public List<aspnet_UsersInRoles> GetUsersInRoles()
        {
            using (var context = new Giza())
            {
                var query = context.Database.SqlQuery<aspnet_UsersInRoles>(
                    "SELECT * FROM aspnet_UsersInRoles").ToList();
                return query;
            }
        }

        public List<HelpDesk.Db.DTO.TicketDataDTO> GetTicketsbyuserid()
        {
            var loggedInUserId = GetLoggedInUserId();

            var tickets = (from t in _context.Tickets
                           join c in _context.Categories on t.CategoryId equals c.CategoryId into cj
                           from c in cj.DefaultIfEmpty()
                           join supc in _context.SubCategories on t.SubCategoryId equals supc.SubCategoryId into supcj
                           from supc in supcj.DefaultIfEmpty()
                           join b in _context.BusinessUnits on t.BID equals b.BID into bj
                           from b in bj.DefaultIfEmpty()
                           join dep in _context.Departments on t.DeptId equals dep.DeptId into depj
                           from dep in depj.DefaultIfEmpty()
                           join todep in _context.Departments on t.ToDeptId equals todep.DeptId into todepj
                           from todep in todepj.DefaultIfEmpty()
                           join s in _context.States on t.StateId equals s.StateId into sj
                           from s in sj.DefaultIfEmpty()
                           join p in _context.Priorities on t.PriorityId equals p.PriorityId into pj
                           from p in pj.DefaultIfEmpty()
                           join cby in _context.aspnet_Users on t.Createdby equals cby.UserId into cbyj
                           from cby in cbyj.DefaultIfEmpty()
                           join mby in _context.aspnet_Users on t.Modifyby equals mby.UserId into mbyj
                           from mby in mbyj.DefaultIfEmpty()
                           join rby in _context.aspnet_Users on t.Requestedby equals rby.UserId into rbyj
                           from rby in rbyj.DefaultIfEmpty()
                           where t.IsDeleted != true && t.Createdby == loggedInUserId
                           select new
                           {
                               Ticket_Id = t.Ticket_Id,
                               Ticket_NO = t.Ticket_NO,
                               Createdby = cby.FullName ?? "N/A",
                               Requestedby = rby.FullName ?? "N/A",
                               CreatedOn = t.CreatedOn,
                               CategoryName = c.CategoryName ?? "N/A",
                               Modifyby = mby.FullName ?? "N/A",
                               ModifyOn = t.ModifyOn,
                               SubCategoryName = supc.SubCategoryName ?? "N/A",
                               BTxt = b.BTxt ?? "N/A",
                               DeptTxt = dep.DeptTxt ?? "N/A",
                               ToDeptTxt = todep.DeptTxt ?? "N/A",
                               PriorityTxt = p.PriorityTxt ?? "N/A",
                               StateTxt = s.StateTxt ?? "N/A",
                               StartDate = t.StartDate,
                               DueDate = t.DueDate,
                               Subject = t.Subject ?? "N/A",
                               Description = t.Description ?? "N/A",
                               Notes = t.Notes ?? "N/A",
                               AssignedUsers = (from at in _context.AssignTickets
                                                join u in _context.aspnet_Users on at.UserId equals u.UserId
                                                where at.Ticket_Id == t.Ticket_Id
                                                select u.FullName).ToList()
                           }).ToList();

            var ticketDTOs = tickets.Select(t => new TicketDataDTO
            {
                Ticket_Id = t.Ticket_Id,
                Ticket_NO = t.Ticket_NO,
                Createdby = t.Createdby,
                Requestedby = t.Requestedby,
                CreatedOn = t.CreatedOn,
                CategoryName = t.CategoryName,
                Modifyby = t.Modifyby,
                ModifyOn = t.ModifyOn,
                SubCategoryName = t.SubCategoryName,
                BTxt = t.BTxt,
                DeptTxt = t.DeptTxt,
                ToDeptTxt = t.ToDeptTxt,
                PriorityTxt = t.PriorityTxt,
                StateTxt = t.StateTxt,
                StartDate = t.StartDate,
                DueDate = t.DueDate,
                Subject = t.Subject,
                Description = t.Description,
                Notes = t.Notes,
                AssignedUsers = t.AssignedUsers
            }).ToList();

            return ticketDTOs;
        }
        public List<HelpDesk.Db.DTO.TicketDataDTO> GetPendingTicketsbyuserid()
        {
            var loggedInUserId = GetLoggedInUserId(); 

            var tickets = (from t in _context.Tickets
                           join c in _context.Categories on t.CategoryId equals c.CategoryId into cj
                           from c in cj.DefaultIfEmpty()
                           join supc in _context.SubCategories on t.SubCategoryId equals supc.SubCategoryId into supcj
                           from supc in supcj.DefaultIfEmpty()
                           join b in _context.BusinessUnits on t.BID equals b.BID into bj
                           from b in bj.DefaultIfEmpty()
                           join dep in _context.Departments on t.DeptId equals dep.DeptId into depj
                           from dep in depj.DefaultIfEmpty()
                           join todep in _context.Departments on t.ToDeptId equals todep.DeptId into todepj
                           from todep in todepj.DefaultIfEmpty()
                           join s in _context.States on t.StateId equals s.StateId into sj
                           from s in sj.DefaultIfEmpty()
                           join p in _context.Priorities on t.PriorityId equals p.PriorityId into pj
                           from p in pj.DefaultIfEmpty()
                           join cby in _context.aspnet_Users on t.Createdby equals cby.UserId into cbyj
                           from cby in cbyj.DefaultIfEmpty()
                           join mby in _context.aspnet_Users on t.Modifyby equals mby.UserId into mbyj
                           from mby in mbyj.DefaultIfEmpty()
                           join rby in _context.aspnet_Users on t.Requestedby equals rby.UserId into rbyj
                           from rby in rbyj.DefaultIfEmpty()
                           where t.IsDeleted != true && t.Createdby == loggedInUserId && t.StateId.HasValue && !(new[] { 2, 4, 7 }.Contains(t.StateId.Value))
                           select new
                           {
                               t.Ticket_Id,
                               t.Ticket_NO,
                               Createdby = cby.FullName ?? "N/A",
                               Requestedby = rby.FullName ?? "N/A",
                               t.CreatedOn,
                               CategoryName = c.CategoryName ?? "N/A",
                               Modifyby = mby.FullName ?? "N/A",
                               t.ModifyOn,
                               SubCategoryName = supc.SubCategoryName ?? "N/A",
                               BTxt = b.BTxt ?? "N/A",
                               DeptTxt = dep.DeptTxt ?? "N/A",
                               ToDeptTxt = todep.DeptTxt ?? "N/A",
                               PriorityTxt = p.PriorityTxt ?? "N/A",
                               StateTxt = s.StateTxt ?? "N/A",
                               t.StartDate,
                               t.DueDate,
                               t.Subject,
                               t.Description,
                               t.Notes
                           }).ToList();

            var ticketDTOs = tickets.Select(t => new TicketDataDTO
            {
                Ticket_Id = t.Ticket_Id,
                Ticket_NO = t.Ticket_NO,
                Createdby = t.Createdby,
                Requestedby = t.Requestedby,
                CreatedOn = t.CreatedOn,
                CategoryName = t.CategoryName,
                Modifyby = t.Modifyby,
                ModifyOn = t.ModifyOn,
                SubCategoryName = t.SubCategoryName,
                BTxt = t.BTxt,
                DeptTxt = t.DeptTxt,
                ToDeptTxt = t.ToDeptTxt,
                PriorityTxt = t.PriorityTxt,
                StateTxt = t.StateTxt,
                StartDate = t.StartDate,
                DueDate = t.DueDate,
                Subject = t.Subject,
                Description = t.Description,
                Notes = t.Notes,
                AssignedUsers = (from at in _context.AssignTickets
                                 join u in _context.aspnet_Users on at.UserId equals u.UserId
                                 where at.Ticket_Id == t.Ticket_Id
                                 select u.FullName).ToList() ?? new List<string>()
            }).ToList();

            return ticketDTOs;
        }

        //public string GenerateNextTicketNO()
        //{
        //    var lastTicket = _context.Tickets.OrderByDescending(l => l.CreatedOn)
        //                                 .FirstOrDefault();
        //    if (lastTicket != null)
        //    {
        //        string lastTicketNO = lastTicket.Ticket_NO;
        //        int lastNumber;
        //        if (int.TryParse(lastTicketNO.Split('-').Last(), out lastNumber))
        //        {
        //            int nextNumber = lastNumber + 1;
        //            string nextTicketNO = $"TK-{nextNumber:D4}";
        //            return nextTicketNO;
        //        }
        //    }
        //    return "TK-0001";


        //}

        public string GenerateNextTicketNO()
        {
            string newTicketNO = "TK-0001";

           
            lock (_context)
            {
                var lastTicket = _context.Tickets.OrderByDescending(l => l.CreatedOn)
                                                 .FirstOrDefault();

                if (lastTicket != null)
                {
                    string lastTicketNO = lastTicket.Ticket_NO;
                    int lastNumber;

                    if (int.TryParse(lastTicketNO.Split('-').Last(), out lastNumber))
                    {
                        int nextNumber = lastNumber + 1;
                        newTicketNO = $"TK-{nextNumber:D4}";
                    }
                }

                while (_context.Tickets.Any(t => t.Ticket_NO == newTicketNO))
                {
                    int currentNumber;
                    if (int.TryParse(newTicketNO.Split('-').Last(), out currentNumber))
                    {
                        currentNumber++;
                        newTicketNO = $"TK-{currentNumber:D4}";
                    }
                }

                return newTicketNO;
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

        public Guid AddTicket(string ticket_NO, int bid,
            int deptid,  int priorityid, int categoryId, int subCategoryId, string subject,
            string description, string notes , Guid requestedby , Guid createdby)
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
                        StateId = 5,
                        Subject = subject,
                        Description = description,
                        Notes = notes,
                        StartDate = DateTime.Now,
                        Requestedby = requestedby,
                        Createdby = createdby,
                        CreatedOn = DateTime.Now,
                        IsDeleted = false,
                    };
                    _context.Tickets.Add(newTicket);
                    _context.SaveChanges();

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
        public void UpdateTicket(Guid ticket_ID,  int businessUnit, int department, int toDepartment,
              int priority, int category, int subCategory, int state, Guid requestedby, string subject, string description, string descriptiontext,
              string notes,DateTime? startDate, DateTime? dueDate, Guid modifyBy)
        {
            var existingTicket = _context.Tickets.Find(ticket_ID);
            if (existingTicket != null)
            {
                //  existingTicket.Requester = requester;
                existingTicket.BID = businessUnit;
                existingTicket.DeptId = department;
                existingTicket.ToDeptId = toDepartment;
                existingTicket.PriorityId = priority;
                existingTicket.CategoryId = category;
                existingTicket.SubCategoryId = subCategory;
                existingTicket.StateId = state;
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
                        // ModifyBy = null,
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
                existingTicket.ModifyOn = DateTime.Now;
                _context.SaveChanges();
            }
        }
        public HelpDesk.Db.DTO.TicketDataDTO GetTicketDataByID(Guid id)
        {
            var ticket = (from t in _context.Tickets
                          join c in _context.Categories on t.CategoryId equals c.CategoryId into cj
                          from c in cj.DefaultIfEmpty()
                          join supc in _context.SubCategories on t.SubCategoryId equals supc.SubCategoryId into supcj
                          from supc in supcj.DefaultIfEmpty()
                          join b in _context.BusinessUnits on t.BID equals b.BID into bj
                          from b in bj.DefaultIfEmpty()
                          join dep in _context.Departments on t.DeptId equals dep.DeptId into depj
                          from dep in depj.DefaultIfEmpty()
                          join todep in _context.Departments on t.ToDeptId equals todep.DeptId into todepj
                          from todep in todepj.DefaultIfEmpty()
                          join s in _context.States on t.StateId equals s.StateId into sj
                          from s in sj.DefaultIfEmpty()
                          join p in _context.Priorities on t.PriorityId equals p.PriorityId into pj
                          from p in pj.DefaultIfEmpty()
                          join cby in _context.aspnet_Users on t.Createdby equals cby.UserId into cbyj
                          from cby in cbyj.DefaultIfEmpty()
                          join rby in _context.aspnet_Users on t.Requestedby equals rby.UserId into rbyj
                          from rby in rbyj.DefaultIfEmpty()
                          join mby in _context.aspnet_Users on t.Modifyby equals mby.UserId into mbyj
                          from mby in mbyj.DefaultIfEmpty()
                          where t.Ticket_Id == id
                          select new TicketDataDTO
                          {
                              Ticket_Id = t.Ticket_Id,
                              Ticket_NO = t.Ticket_NO ?? "N/A", 
                              Createdby = cby.FullName ?? "N/A",
                              Requestedby = rby.FullName ?? "N/A",
                              CreatedOn = t.CreatedOn ,
                              Modifyby = mby.FullName ?? "N/A",
                              ModifyOn = t.ModifyOn ,
                              StartDate = t.StartDate,
                              DueDate = t.DueDate,
                              CategoryName = c.CategoryName ?? "N/A",
                              SubCategoryName = supc.SubCategoryName ?? "N/A",
                              BTxt = b.BTxt ?? "N/A",
                              DeptTxt = dep.DeptTxt ?? "N/A",
                              ToDeptTxt = todep.DeptTxt ?? "N/A",
                              PriorityTxt = p.PriorityTxt ?? "N/A",
                              StateTxt = s.StateTxt ?? "N/A",
                              Subject = t.Subject ?? "N/A",
                              Description = t.Description ?? "N/A",
                              DescriptionText = t.DescriptionText ?? "N/A",

                              Notes = t.Notes ?? "N/A"
                          }).FirstOrDefault();

            return ticket;
        }
        public List<TicketReplyingDTO> GetRepliesByTicketID(Guid ticketID)
        {
            var replying = (from ticketreplying in _context.Replyings
                            join ticket in _context.Tickets
                            on ticketreplying.Ticket_ID equals ticket.Ticket_Id
                            join user in _context.aspnet_Users on ticketreplying.CreatedBy equals user.UserId
                            where ticketreplying.Ticket_ID == ticketID
                            select new HelpDesk.Db.DTO.TicketReplyingDTO
                            {
                                Reply_ID = ticketreplying.Reply_ID,
                                Ticket_ID = ticketreplying.Ticket_ID,
                                Reply = ticketreplying.Reply,
                                CreatedBy = user.FullName,
                                CreatedDate = ticketreplying.CreatedDate
                            }).ToList();

            return replying;
        }


    }
}
