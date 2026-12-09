using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db
{
    [Table("KPIsWeights")]
    public  class KPIsWeight
    {
        [Key]
        public int ID { get; set; }
        public int KPI_ID { get; set; }
        public int Weight { get; set; }
      
    }
}
