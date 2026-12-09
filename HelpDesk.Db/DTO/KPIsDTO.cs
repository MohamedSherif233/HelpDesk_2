using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db.DTO
{
    public class KPIsDTO
    {
        public int ID { get; set; }
 
        public string KPI_Name { get; set; }
        public bool IsActive { get; set; }
        public int DepartmentID { get; set; }

        public string DepartmentName { get; set; }

        public string Quarter { get; set; }
        public int Year { get; set; }

        public string Q1 { get; set; }
        public string Q2 { get; set; }
        public string Q3 { get; set; }
        public string Q4 { get; set; }
        public string KPIsTarget { get; set; }
        public string Formulas { get; set; }
        public int Weight { get; set; }
        public string Results { get; set; }
        public int Achieved { get; set; }
        public int KPIDepartmentPercentage { get; set; }
        public Guid? Createdby { get; set; }
        public DateTime? CreatedOn { get; set; }
    }
}
