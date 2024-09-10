namespace HelpDesk.Db
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BusinessUnit")]
    public partial class BusinessUnit
    {
        [Key]
        public int BID { get; set; }

        [StringLength(150)]
        public string BTxt { get; set; }
    }
}
