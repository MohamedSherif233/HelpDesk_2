using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Db
{
    public class IssueTypes
    {
        [Key]
        public int IssueTypeId { get; set; }

        public string IssueTypeName { get; set; }
        public string Description { get; set; }
        public string Message { get; set; }
        public int? Days { get; set; }
        public int? Hours { get; set; }
        public int? Minutes { get; set; }
    }
}