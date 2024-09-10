namespace HelpDesk.CORE
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Priority")]
    public partial class Priority
    {
        public int PriorityId { get; set; }

        [StringLength(100)]
        public string PriorityTxt { get; set; }
    }
}
