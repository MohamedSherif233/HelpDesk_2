using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db
{
    [Table("KPI")]
    public partial class KPI
    {
        [Key]
        public int ID { get; set; }
        public int DepartmentID { get; set; }
        public string Quarter { get; set; }
        public int Year { get; set; }
        public int KPI_ID { get; set; }
        public int KPIsTarget_ID { get; set; }
        public string Formulas { get; set; }
        public int Weight_ID { get; set; }
        public string Results { get; set; }
        public int Achieved { get; set; }
        public int KPIDepartmentPercentage { get; set; }

        public Guid? Createdby { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? CreatedOn { get; set; }

    }
}
