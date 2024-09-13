using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db.Membership
{
    [Table("aspnet_UsersInRoles")]
    public class aspnet_UsersInRoles
    {
        [Key]
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
    }
}
