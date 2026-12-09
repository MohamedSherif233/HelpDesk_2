using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db.DTO
{
    public class GetKPIsReportDTO
    {
        public int Year { get; set; }
        public int DepartmentID { get; set; }

        public string Q1_KPI_Name { get; set; }
        public string Q1_Target { get; set; }
        public int? Q1_Weight { get; set; }
        public string Q1_Formulas { get; set; }
        public string Q1_Results { get; set; }
        public int? Q1_Achieved { get; set; }
        public int? Q1_KPIDepartmentPercentage { get; set; }
        public Guid? Q1_Createdby { get; set; }
        public DateTime? Q1_CreatedOn { get; set; }
        public string Q1_DepartmentName { get; set; }
        public string Q1_CreatedbyName { get; set; }

        public string Q2_KPI_Name { get; set; }
        public string Q2_Target { get; set; }
        public int? Q2_Weight { get; set; }
        public string Q2_Formulas { get; set; }
        public string Q2_Results { get; set; }
        public int? Q2_Achieved { get; set; }
        public int? Q2_KPIDepartmentPercentage { get; set; }
        public Guid? Q2_Createdby { get; set; }
        public DateTime? Q2_CreatedOn { get; set; }
        public string Q2_DepartmentName { get; set; }
        public string Q2_CreatedbyName { get; set; }

        public string Q3_KPI_Name { get; set; }
        public string Q3_Target { get; set; }
        public int? Q3_Weight { get; set; }
        public string Q3_Formulas { get; set; }
        public string Q3_Results { get; set; }
        public int? Q3_Achieved { get; set; }
        public int? Q3_KPIDepartmentPercentage { get; set; }
        public Guid? Q3_Createdby { get; set; }
        public DateTime? Q3_CreatedOn { get; set; }
        public string Q3_DepartmentName { get; set; }
        public string Q3_CreatedbyName { get; set; }

        public string Q4_KPI_Name { get; set; }
        public string Q4_Target { get; set; }
        public int? Q4_Weight { get; set; }
        public string Q4_Formulas { get; set; }
        public string Q4_Results { get; set; }
        public int? Q4_Achieved { get; set; }
        public int? Q4_KPIDepartmentPercentage { get; set; }
        public Guid? Q4_Createdby { get; set; }
        public DateTime? Q4_CreatedOn { get; set; }
        public string Q4_DepartmentName { get; set; }
        public string Q4_CreatedbyName { get; set; }
    }

}
