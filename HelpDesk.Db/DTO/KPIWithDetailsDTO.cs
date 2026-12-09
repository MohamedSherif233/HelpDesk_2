using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db.DTO
{
    public class KPIWithDetailsDTO
    {
        public int KPI_ID { get; set; }
        public string KPI_Name { get; set; }
        public string Target { get; set; }
        public int Weight { get; set; }
    }

}
