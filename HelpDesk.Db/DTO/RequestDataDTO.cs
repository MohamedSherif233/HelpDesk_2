using System;
using System.Collections.Generic;

namespace HelpDesk.Db.DTO
{
    public class RequestDataDTO
    {
        public int RequestTypeId { get; set; }
        public string RequestTypeName { get; set; }

        //---------------------------------------------
        public int StateId { get; set; }

        public string StateTxt { get; set; }

        //---------------------------------------------
        public int PriorityId { get; set; }

        public string PriorityTxt { get; set; }

        //---------------------------------------------
        public Guid Request_ID { get; set; }

        public Guid RequestId { get; set; }
        public string RequestNO { get; set; }
        public string RequestTitle { get; set; }
        public string Description { get; set; }
        public string Notes { get; set; }
        public string Requestedby { get; set; }

        public string Createdby { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string Modifyby { get; set; }
        public DateTime? ModifyOn { get; set; }
        public string Approvedby { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public string Rejectedby { get; set; }
        public DateTime? RejectedOn { get; set; }
        public bool? IsApproved { get; set; }
        public bool? IsDeleted { get; set; }

        public List<string> AssignedUsers { get; set; }

        public string AssignedUsersDisplay
        {
            get
            {
                return AssignedUsers != null ? string.Join(" & ", AssignedUsers) : "N/A";
            }
        }
    }
}