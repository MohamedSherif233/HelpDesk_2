using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db.DTO
{
    public class RequestTypeDTO
    {

        public int RequestTypeId { get; set; }

        public string RequestTypeName { get; set; }
        public string Description { get; set; }
        public bool? IsActive { get; set; }

        public DateTime? CreatedOn { get; set; }

        public Guid? CreatedBy { get; set; }

        public string CreatedByFullName { get; set; }

    }
}
