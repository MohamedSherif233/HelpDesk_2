namespace HelpDesk.Db
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Priority")]
    public partial class Priority
    {
        public int PriorityId { get; set; }

        [StringLength(100)]
        public string PriorityTxt { get; set; }
        public int? IssueTypeId { get; set; }
    }
}