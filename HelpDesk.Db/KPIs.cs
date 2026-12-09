using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db
{
    public partial class KPIs
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(900)]
        public string KPI_Name { get; set; }  
        public bool IsActive { get; set; }  
      
    }

}
