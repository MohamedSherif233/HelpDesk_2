using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Db
{
    [Table("Notifications")]
    public class Notification
    {
        [Key]
        public Guid NotificationId { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(300)]
        public string TableName { get; set; }

        [Required]
        public Guid RecordId { get; set; }

        [Required]
        [StringLength(900)]
        public string Message { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public bool IsRead { get; set; } = false;
    }
}
