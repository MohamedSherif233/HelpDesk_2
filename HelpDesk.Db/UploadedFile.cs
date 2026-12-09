namespace HelpDesk.Db
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public partial class UploadedFile
    {
        public Guid UploadedFileID { get; set; }

        public Guid? Ticket_ID { get; set; }
        public Guid? Reply_ID { get; set; }
        public Guid? Request_ID { get; set; }

        [Required]
        [StringLength(300)]
        public string FileName { get; set; }

        [StringLength(150)]
        public string HashFileName { get; set; }

        [StringLength(100)]
        public string Extension { get; set; }

        [StringLength(900)]
        public string filepath { get; set; }

        public byte[] FileContent { get; set; }
        public Guid? Createdby { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? CreatedDate { get; set; }

        public bool? IsDeleted { get; set; }

        public int FileCategory { get; set; }
        public virtual Replying Replying { get; set; }
    }
}