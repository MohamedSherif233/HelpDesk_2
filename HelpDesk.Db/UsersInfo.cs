namespace HelpDesk.Db
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UsersInfo")]
    public partial class UsersInfo
    {
        [Key]
        public Guid UserId { get; set; }

        public int? DepartmentID { get; set; }

        public int? BID { get; set; }

        public int? SectionID { get; set; }

        [StringLength(50)]
        public string FirstName { get; set; }

        [StringLength(50)]
        public string LastName { get; set; }

        [StringLength(50)]
        public string FullName { get; set; }

        [StringLength(50)]
        public string Email { get; set; }

        public int? JobRoleID { get; set; }

        public int? JobLevelID { get; set; }

        [StringLength(20)]
        public string Phone { get; set; }

        [StringLength(20)]
        public string Mobile1 { get; set; }

        [StringLength(20)]
        public string Mobile2 { get; set; }

        [StringLength(20)]
        public string Extension { get; set; }

        public int? EmployeeID { get; set; }

        public virtual aspnet_Users aspnet_Users { get; set; }
    }
}
