namespace HelpDesk.Db
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class BusinessUnit
    {
        [Key]
        public int BID { get; set; }

        [StringLength(250)]
        public string DSC { get; set; }

        [StringLength(150)]
        public string SDSC { get; set; }

        public bool? IsActive { get; set; }

        public Guid rowguid { get; set; }
    }
}
