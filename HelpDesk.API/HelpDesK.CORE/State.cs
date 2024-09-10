using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.CORE
{

    [Table("State")]
    public partial class State
    {
        public int StateId { get; set; }

        [StringLength(100)]
        public string StateTxt { get; set; }
    }
}
