namespace HelpDesk.Db
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public partial class AssignTicket
    {
        public Guid ID { get; set; }

        public Guid? Ticket_Id { get; set; }

        public Guid? UserId { get; set; }

        public Guid? Createdby { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? CreatedOn { get; set; }
    }
}