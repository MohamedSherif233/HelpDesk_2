using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.CORE.DTO
{
    public class TicketDataDTO
    {
        public Guid Ticket_Id { get; set; }
        public string ?Ticket_NO { get; set; }
        public string?Createdby { get; set; }
        public string?Approvedby { get; set; }
        public string?Requestedby { get; set; }
        public string?Modifyby { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ModifyOn { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public string? CategoryName { get; set; }
        public string? SubCategoryName { get; set; }
        public string ?BTxt { get; set; }
        public string ?DeptTxt { get; set; }
        public string? ToDeptTxt { get; set; }
        public string ?PriorityTxt { get; set; }
        public string? StateTxt { get; set; }
        public string ?Subject { get; set; }

        //public Guid  Createdby { get; set; }
        //public Guid Requestedby { get; set; }
        //public int CategoryId { get; set; }
        //public int SubCategoryId { get; set; }
        //public int BID { get; set; }
        //public int DeptId { get; set; }
        //public int ToDeptId { get; set; }
        //public int PriorityId { get; set; }
        //public int StateId { get; set; }
        //public string Description { get; set; }
        //public string DescriptionText { get; set; }
        //public string Notes { get; set; }
        //public string AssignTo { get; set; }


        public List<string> ?AssignedUsers { get; set; }


        //public string AssignedUsersDisplay
        //{
        //    get
        //    {
        //        return AssignedUsers != null ? string.Join(" & ", AssignedUsers) : "N/A";
        //    }
        //}



    }


}
