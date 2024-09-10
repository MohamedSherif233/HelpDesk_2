namespace HelpDesk.Db
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Replying")]
    public partial class Replying
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Replying()
        {
            UploadedFiles = new HashSet<UploadedFile>();
        }

        [Key]
        public Guid Reply_ID { get; set; }

        public Guid? Ticket_ID { get; set; }

        [StringLength(1500)]
        public string Reply { get; set; }

       
        public Guid? CreatedBy { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? CreatedDate { get; set; }

     
        public Guid?ModifyBy { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? ModifyDate { get; set; }

        public bool? IsDeleted { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UploadedFile> UploadedFiles { get; set; }
    }
}
