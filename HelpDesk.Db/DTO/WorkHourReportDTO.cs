using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db.DTO
{
    public class WorkHourReportDTO
    {


        public Guid Ticket_Id { get; set; }
        public string Ticket_NO { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public int? YearValue { get; set; }
        public string QuarterValue { get; set; }
        public string IssueTypeName { get; set; }
        public string Description { get; set; }
        public int? Days { get; set; }
        public int? Hours { get; set; }
        public int? Minutes { get; set; }
        public int? Solving_Days { get; set; }
        public int? Solving_Hours { get; set; }
        public int? Solving_Minutes { get; set; }

    }
}
