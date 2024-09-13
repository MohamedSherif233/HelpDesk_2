namespace HelpDesk.Db
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Department
    {
        public int DepartmentID { get; set; }

        public Guid? RoleId { get; set; }

        [Required]
        [StringLength(50)]
        public string DepartmentName { get; set; }

        public bool? RW { get; set; }

        public Guid rowguid { get; set; }
    }
}
