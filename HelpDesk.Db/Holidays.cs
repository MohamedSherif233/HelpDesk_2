using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db
{
    public class Holidays
    {

        [Key] 
        public DateTime HolidayDate { get; set; }
        public string HolidayName { get; set; }
    }

}
