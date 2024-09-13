using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Web;
using HelpDesk.CORE;
using HelpDesk.CORE.DTO;
using Microsoft.EntityFrameworkCore;

using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HelpDesk.BL.Servises
{
    public class TicketService
    {
        private readonly HelpDesk.DAL.HelpDesk_DbContext _context;
        public TicketService(HelpDesk.DAL.HelpDesk_DbContext context)
        {
            _context = context;
        }

 
        public List<HelpDesk.CORE.BusinessUnit> GetBusinessUnit()
        {
            return _context.BusinessUnits.ToList();
        }
        public List<HelpDesk.CORE.Department> GetDepartment()
        {
            return _context.Departments.ToList();
        }

       
        public List<HelpDesk.CORE.Department> GetToDepartment()
        {
            return _context.Departments.Where(t => t.DeptId == 1).ToList();
        }
        public List<HelpDesk.CORE.Priority> GetPriority()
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
                    sc.SubCategoryName,
                    sc.CategoryId
                    
                })
                .ToList()
                .Select(sc => new SubCategory
                {
                    SubCategoryId = sc.SubCategoryId,
                    SubCategoryName = sc.SubCategoryName,
                    CategoryId = sc.CategoryId  
                })
                .ToList();

            return subCategories;
        }
        public List<HelpDesk.CORE.State> GetState()
        {
            return _context.States.ToList();
        }


        //public List<HelpDesk.CORE.DTO.TicketDataDTO> GetTickets()
        //{
        //    var ticketEntities = (from t in _context.Tickets
        //                          join c in _context.Categories on t.CategoryId equals c.CategoryId into cj
        //                          from c in cj.DefaultIfEmpty()
        //                          join supc in _context.SubCategories on t.SubCategoryId equals supc.SubCategoryId into supcj
        //                          from supc in supcj.DefaultIfEmpty()
        //                          join b in _context.BusinessUnits on t.BID equals b.BID into bj
        //                          from b in bj.DefaultIfEmpty()
        //                          join dep in _context.Departments on t.DeptId equals dep.DeptId into depj
        //                          from dep in depj.DefaultIfEmpty()
        //                          join todep in _context.Departments on t.ToDeptId equals todep.DeptId into todepj
        //                          from todep in todepj.DefaultIfEmpty()
        //                          join s in _context.States on t.StateId equals s.StateId into sj
        //                          from s in sj.DefaultIfEmpty()
        //                          join p in _context.Priorities on t.PriorityId equals p.PriorityId into pj
        //                          from p in pj.DefaultIfEmpty()
        //                          join cby in _context.aspnet_Users on t.Createdby equals cby.UserId into cbyj
        //                          from cby in cbyj.DefaultIfEmpty()
        //                          join mby in _context.aspnet_Users on t.Modifyby equals mby.UserId into mbyj
        //                          from mby in mbyj.DefaultIfEmpty()
        //                          join rby in _context.aspnet_Users on t.Requestedby equals rby.UserId into rbyj
        //                          from rby in rbyj.DefaultIfEmpty()
        //                          join aby in _context.aspnet_Users on t.Approvedby equals aby.UserId into abyj
        //                          from aby in abyj.DefaultIfEmpty()
        //                          where t.IsDeleted != true
        //                          select new
        //                          {
        //                              t.Ticket_Id,
        //                              t.Ticket_NO,
        //                              Createdby = cby.FullName ?? "N/A",
        //                              Requestedby = rby.FullName ?? "N/A",
        //                              t.CreatedOn,
        //                              CategoryName = c.CategoryName ?? "N/A",
        //                              Modifyby = mby.FullName ?? "N/A",
        //                              t.ModifyOn,
        //                              Approvedby = aby.FullName ?? "N/A",
        //                              ApprovedOn = t.ApprovedOn,
        //                              SubCategoryName = supc.SubCategoryName ?? "N/A",
        //                              BTxt = b.BTxt ?? "N/A",
        //                              DeptTxt = dep.DeptTxt ?? "N/A",
        //                              ToDeptTxt = todep.DeptTxt ?? "N/A",
        //                              PriorityTxt = p.PriorityTxt ?? "N/A",
        //                              StateTxt = s.StateTxt ?? "N/A",
        //                              t.StartDate,
        //                              t.DueDate,
        //                              t.Subject,
        //                              AssignedUsers = (from at in _context.AssignTickets
        //                                               join u in _context.aspnet_Users on at.UserId equals u.UserId
        //                                               where at.Ticket_Id == t.Ticket_Id
        //                                               select u.FullName).ToList() ?? new List<string>()
        //                          }).ToList();

        //    var tickets = ticketEntities.Select(t => new TicketDataDTO
        //    {
        //        Ticket_Id = t.Ticket_Id,
        //        Ticket_NO = t.Ticket_NO,
        //        Createdby = t.Createdby,
        //        Requestedby = t.Requestedby,
        //        CreatedOn = t.CreatedOn,
        //        CategoryName = t.CategoryName,
        //        Modifyby = t.Modifyby,
        //        ModifyOn = t.ModifyOn,
        //        Approvedby = t.Approvedby,
        //        ApprovedOn = t.ApprovedOn,
        //        SubCategoryName = t.SubCategoryName,
        //        BTxt = t.BTxt,
        //        DeptTxt = t.DeptTxt,
        //        ToDeptTxt = t.ToDeptTxt,
        //        PriorityTxt = t.PriorityTxt,
        //        StateTxt = t.StateTxt,
        //        StartDate = t.StartDate,
        //        DueDate = t.DueDate,
        //        Subject = t.Subject,
        //        AssignedUsers = (from at in _context.AssignTickets
        //                         join u in _context.aspnet_Users on at.UserId equals u.UserId
        //                         where at.Ticket_Id == t.Ticket_Id
        //                         select u.FullName).ToList() ?? new List<string>()
        //    }).ToList();

        //    return tickets;
        //}


        public List<HelpDesk.CORE.DTO.TicketDataDTO> GetTickets()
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
                           join aby in _context.aspnet_Users on t.Approvedby equals aby.UserId into abyj
                           from aby in abyj.DefaultIfEmpty()
                           where t.IsDeleted != true
                           let assignedUsers = (from at in _context.AssignTickets
                                                join u in _context.aspnet_Users on at.UserId equals u.UserId
                                                where at.Ticket_Id == t.Ticket_Id
                                                select u.FullName).ToList()
                           select new TicketDataDTO
                           {
                               Ticket_Id = t.Ticket_Id,
                               Ticket_NO = t.Ticket_NO,
                               Createdby = cby.FullName ?? "N/A",
                               Requestedby = rby.FullName ?? "N/A",
                               CreatedOn = t.CreatedOn,
                               CategoryName = c.CategoryName ?? "N/A",
                               Modifyby = mby.FullName ?? "N/A",
                               ModifyOn = t.ModifyOn,
                               Approvedby = aby.FullName ?? "N/A",
                               ApprovedOn = t.ApprovedOn,
                               SubCategoryName = supc.SubCategoryName ?? "N/A",
                               BTxt = b.BTxt ?? "N/A",
                               DeptTxt = dep.DeptTxt ?? "N/A",
                               ToDeptTxt = todep.DeptTxt ?? "N/A",
                               PriorityTxt = p.PriorityTxt ?? "N/A",
                               StateTxt = s.StateTxt ?? "N/A",
                               StartDate = t.StartDate,
                               DueDate = t.DueDate,
                               Subject = t.Subject,
                               AssignedUsers = assignedUsers
                           }).ToList();

            return tickets;
        }



        //public List<HelpDesk.CORE.DTO.TicketDataDTO> GetPendingTickets()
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
        //                   join aby in _context.aspnet_Users on t.Approvedby equals aby.UserId into abyj
        //                   from aby in abyj.DefaultIfEmpty()
        //                   where t.IsDeleted != true && t.StateId.HasValue && !(new[] { 2, 4, 7 }.Contains(t.StateId.Value))
        //                   select new
        //                   {
        //                       t.Ticket_Id,
        //                       t.Ticket_NO,
        //                       Createdby = cby.FullName ?? "N/A",
        //                       Requestedby = rby.FullName ?? "N/A",
        //                       t.CreatedOn,
        //                       CategoryName = c.CategoryName ?? "N/A",
        //                       Modifyby = mby.FullName ?? "N/A",
        //                       t.ModifyOn,
        //                       Approvedby = aby.FullName ?? "N/A",
        //                       ApprovedOn = t.ApprovedOn,
        //                       SubCategoryName = supc.SubCategoryName ?? "N/A",
        //                       BTxt = b.BTxt ?? "N/A",
        //                       DeptTxt = dep.DeptTxt ?? "N/A",
        //                       ToDeptTxt = todep.DeptTxt ?? "N/A",
        //                       PriorityTxt = p.PriorityTxt ?? "N/A",
        //                       StateTxt = s.StateTxt ?? "N/A",
        //                       t.StartDate,
        //                       t.DueDate,
        //                       t.Subject,

        //                   }).ToList();

        //    var ticketDTOs = tickets.Select(t => new TicketDataDTO
        //    {
        //        Ticket_Id = t.Ticket_Id,
        //        Ticket_NO = t.Ticket_NO,
        //        Createdby = t.Createdby,
        //        Requestedby = t.Requestedby,
        //        CreatedOn = t.CreatedOn,
        //        CategoryName = t.CategoryName,
        //        Modifyby = t.Modifyby,
        //        ModifyOn = t.ModifyOn,
        //        Approvedby = t.Approvedby,
        //        ApprovedOn = t.ApprovedOn,
        //        SubCategoryName = t.SubCategoryName,
        //        BTxt = t.BTxt,
        //        DeptTxt = t.DeptTxt,
        //        ToDeptTxt = t.ToDeptTxt,
        //        PriorityTxt = t.PriorityTxt,
        //        StateTxt = t.StateTxt,
        //        StartDate = t.StartDate,
        //        DueDate = t.DueDate,
        //        Subject = t.Subject,
        //        AssignedUsers = (from at in _context.AssignTickets
        //                         join u in _context.aspnet_Users on at.UserId equals u.UserId
        //                         where at.Ticket_Id == t.Ticket_Id
        //                         select u.FullName).ToList() ?? new List<string>()
        //    }).ToList();

        //    return ticketDTOs;
        //}

        public List<HelpDesk.CORE.DTO.TicketDataDTO> GetPendingTickets()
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
                           join aby in _context.aspnet_Users on t.Approvedby equals aby.UserId into abyj
                           from aby in abyj.DefaultIfEmpty()
                           where t.IsDeleted != true && t.StateId.HasValue && !(new[] { 2, 4, 7 }.Contains(t.StateId.Value))
                           let assignedUsers = (from at in _context.AssignTickets
                                                join u in _context.aspnet_Users on at.UserId equals u.UserId
                                                where at.Ticket_Id == t.Ticket_Id
                                                select u.FullName).ToList()
                           select new TicketDataDTO
                           {
                               Ticket_Id = t.Ticket_Id,
                               Ticket_NO = t.Ticket_NO,
                               Createdby = cby.FullName ?? "N/A",
                               Requestedby = rby.FullName ?? "N/A",
                               CreatedOn = t.CreatedOn,
                               CategoryName = c.CategoryName ?? "N/A",
                               Modifyby = mby.FullName ?? "N/A",
                               ModifyOn = t.ModifyOn,
                               Approvedby = aby.FullName ?? "N/A",
                               ApprovedOn = t.ApprovedOn,
                               SubCategoryName = supc.SubCategoryName ?? "N/A",
                               BTxt = b.BTxt ?? "N/A",
                               DeptTxt = dep.DeptTxt ?? "N/A",
                               ToDeptTxt = todep.DeptTxt ?? "N/A",
                               PriorityTxt = p.PriorityTxt ?? "N/A",
                               StateTxt = s.StateTxt ?? "N/A",
                               StartDate = t.StartDate,
                               DueDate = t.DueDate,
                               Subject = t.Subject,
                               AssignedUsers = assignedUsers
                           }).ToList();

            return tickets;
        }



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



        public Guid AddTicket(string ticket_NO, int bid,
            int deptid,  int priorityid, int categoryId, int subCategoryId, string subject,
            string description, string notes , Guid requestedby , Guid createdby)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var newTicket = new HelpDesk.CORE.Ticket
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
                        DescriptionText = null,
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



    }
}
