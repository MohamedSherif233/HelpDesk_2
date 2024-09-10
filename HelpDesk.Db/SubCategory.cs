namespace HelpDesk.Db
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SubCategory")]
    public partial class SubCategory
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public SubCategory()
        {
            SubCategory1 = new HashSet<SubCategory>();
        }

        public int SubCategoryId { get; set; }

        [Required]
        [StringLength(255)]
        public string SubCategoryName { get; set; }

        public int? CategoryId { get; set; }

        public int? ParentSubCategoryID { get; set; }

        public virtual Category Category { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<SubCategory> SubCategory1 { get; set; }

        public virtual SubCategory SubCategory2 { get; set; }
    }
}
