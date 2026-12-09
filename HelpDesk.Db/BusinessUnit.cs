namespace HelpDesk.Db
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public partial class BusinessUnit
    {
        [Key]
        public int BID { get; set; }

        [StringLength(250)]
        public string DSC { get; set; }

        [StringLength(150)]
        public string SDSC { get; set; }

        public bool? IsActive { get; set; }

    }
}