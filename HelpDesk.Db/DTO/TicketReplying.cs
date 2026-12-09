using System;

namespace HelpDesk.Db.DTO
{
    public class TicketReplyingDTO
    {
        public Guid? UploadedFileID { get; set; }
        public Guid Reply_ID { get; set; }

        public Guid? Ticket_ID { get; set; }

        public string Reply { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public Guid? ModifyBy { get; set; }
        public DateTime? ModifyDate { get; set; }

        public bool? IsDeleted { get; set; }

        public string HashFileName { get; set; }
    }
}