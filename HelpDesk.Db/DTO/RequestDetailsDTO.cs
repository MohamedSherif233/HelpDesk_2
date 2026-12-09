using System;

namespace HelpDesk.Db.DTO
{
    public class RequestDetailsDTO
    {
        public int StateId { get; set; }
        public string StateTxt { get; set; }
        public Guid RequestDetail_ID { get; set; }
        public Guid Request_ID { get; set; }
        public string Description { get; set; }
        public string Note { get; set; }
        public string Createdby { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string Modifyby { get; set; }
        public DateTime? ModifyOn { get; set; }
        public bool? IsDone { get; set; }
        public bool? IsDeleted { get; set; }
    }
}