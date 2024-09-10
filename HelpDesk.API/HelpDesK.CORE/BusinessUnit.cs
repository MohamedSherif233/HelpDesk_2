namespace HelpDesk.CORE
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("BusinessUnit")]
    public partial class BusinessUnit
    {
        [Key]
        public int BID { get; set; }

        [StringLength(150)]
        public string BTxt { get; set; }
    }
}
