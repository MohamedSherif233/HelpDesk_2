using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db
{
    public partial class InvolvedParties
    {

        public Guid ID { get; set; }

        public Guid? Request_ID { get; set; }

        public Guid UserId { get; set; }

        public Guid? Createdby { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? CreatedOn { get; set; }
    }
}
