namespace HelpDesk.Db
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public partial class Department
    {
        public int DepartmentID { get; set; }

        public Guid? RoleId { get; set; }

        [Required]
        [StringLength(50)]
        public string DepartmentName { get; set; }

        public bool? RW { get; set; }

    }
}