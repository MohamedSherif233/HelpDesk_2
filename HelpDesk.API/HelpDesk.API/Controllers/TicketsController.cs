using HelpDesk.BL.Servises;
using HelpDesk.CORE;
using HelpDesk.DAL;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

namespace HelpDesk.API.Controllers
{
    [Route("API/[controller]")]
    [ApiController]
   
    public class TicketsController : ControllerBase
    {
        private readonly TicketService _ticketService;
        private readonly HelpDesk_DbContext _context;

        public TicketsController(HelpDesk_DbContext context, TicketService ticketService)
        {
            _context = context;
            _ticketService = ticketService;
        }

        [HttpGet("BusinessUnitList")]
        public async Task<IActionResult> BusinessUnitList()
        {
            var businessUnits = _ticketService.GetBusinessUnit();
            return Ok(businessUnits);
        }  
        
        [HttpGet("DepartmentList")]
        public async Task<IActionResult>DepartmentList()
        {
            var department = _ticketService.GetDepartment();
            return Ok(department);
        }

        [HttpGet("PriorityList")]
        public async Task<IActionResult>PriorityList()
        {
            var priority = _ticketService.GetPriority();
            return Ok(priority);
        }

        [HttpGet("StateList")]
        public async Task<IActionResult> StateList()
        {
            var priority = _ticketService.GetState();
            return Ok(priority);
        }

        [HttpGet("CategoriesList")]
        public async Task<IActionResult> CategoriesList()
        {
            var categories = _ticketService.GetCategories();
            return Ok(categories);
        }

        [HttpGet("SubCategoriesList/{categoryId}")]
        public async Task<IActionResult> SubCategoriesList(int categoryId)
        {
            var subcategories = _ticketService.GetSubCategories(categoryId);
            return Ok(subcategories);
        }

        [HttpGet("TicketsList")]
        public async Task<IActionResult> TicketsList()
        {
            var tickets = _ticketService.GetTickets();
            return Ok(tickets);
        } 
        
        [HttpGet("PendingList")]
        public async Task<IActionResult> PendingList()
        {
            var p_tickets = _ticketService.GetPendingTickets();
            return Ok(p_tickets);
        }


        [HttpPost("CreateNewTicket")]
        public async Task<IActionResult> CreateNewTicket ([FromForm] Ticket ticket)
        {
            if (ticket.BID == null || ticket.DeptId == null || ticket.PriorityId == null || string.IsNullOrEmpty(ticket.Subject) || string.IsNullOrEmpty(ticket.Description))
            {
                return BadRequest("One or more required fields are missing or invalid.");
            }


            var ticket_NO = _ticketService.GenerateNextTicketNO();
            var ticket_Id = Guid.NewGuid();

            Guid ticketdata = _ticketService.AddTicket(
                ticket_NO,
                (int)ticket.BID,
                (int)ticket.DeptId,
                (int)ticket.PriorityId,
                ticket.CategoryId ?? 0,
                ticket.SubCategoryId ?? 0,
                ticket.Subject,
                ticket.Description,
                ticket.Notes,
                ticket.Requestedby,
                ticket.Createdby
            );

            return Ok(ticketdata);
        }





    }
}
