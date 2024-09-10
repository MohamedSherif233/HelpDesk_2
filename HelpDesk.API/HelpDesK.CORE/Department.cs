namespace HelpDesk.CORE
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Department")]
    public partial class Department
    {
        [Key]
        public int DeptId { get; set; }

        [StringLength(150)]
        public string DeptTxt { get; set; }
    }
}
