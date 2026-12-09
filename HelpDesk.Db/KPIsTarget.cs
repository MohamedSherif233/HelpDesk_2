using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db
{
    public partial class KPIsTarget
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(100)]
        public string Target { get; set; }
        public int KPI_ID { get; set; }
    }
}
