using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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