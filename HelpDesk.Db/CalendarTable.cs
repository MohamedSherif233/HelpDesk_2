using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db
{
    public class CalendarTable
    {
        [Key]
        public DateTime CalendarDate { get; set; }
        public string DayOfWeek { get; set; }
    }
}
