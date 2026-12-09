namespace HelpDesk.Db
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("State")]
    public partial class State
    {
        public int StateId { get; set; }

        [StringLength(100)]
        public string StateTxt { get; set; }
    }
}