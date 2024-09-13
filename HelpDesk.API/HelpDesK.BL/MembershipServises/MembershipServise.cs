using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.BL.MembershipServises
{
    public class MembershipServise
    {
        private readonly HelpDesk.DAL.HelpDesk_DbContext _context;
        public MembershipServise(HelpDesk.DAL.HelpDesk_DbContext context)
        {
            _context = context;
        }


    }
}
