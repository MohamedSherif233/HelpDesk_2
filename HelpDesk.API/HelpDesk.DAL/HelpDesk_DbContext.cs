using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HelpDesk.CORE;
using System.Diagnostics.Metrics;
//using System.Data.Entity;
//using System.Data.Entity;


//namespace HelpDesk.DAL
//{
//    public class HelpDesk_DbContext : DbContext
//    {

//        public HelpDesk_DbContext(DbContextOptions<HelpDesk_DbContext> options) : base(options)
//        {

//        }

//        public virtual DbSet<aspnet_Applications> aspnet_Applications { get; set; }
//        public virtual DbSet<aspnet_Membership> aspnet_Membership { get; set; }
//        public virtual DbSet<aspnet_Paths> aspnet_Paths { get; set; }
//        public virtual DbSet<aspnet_PersonalizationAllUsers> aspnet_PersonalizationAllUsers { get; set; }
//        public virtual DbSet<aspnet_PersonalizationPerUser> aspnet_PersonalizationPerUser { get; set; }
//        public virtual DbSet<aspnet_Profile> aspnet_Profile { get; set; }
//        public virtual DbSet<aspnet_Roles> aspnet_Roles { get; set; }
//        public virtual DbSet<aspnet_SchemaVersions> aspnet_SchemaVersions { get; set; }
//        public virtual DbSet<aspnet_Users> aspnet_Users { get; set; }
//        public virtual DbSet<aspnet_WebEvent_Events> aspnet_WebEvent_Events { get; set; }
//        public virtual DbSet<AssignTicket> AssignTickets { get; set; }
//        public virtual DbSet<BusinessUnit> BusinessUnits { get; set; }
//        public virtual DbSet<Category> Categories { get; set; }
//        public virtual DbSet<Department> Departments { get; set; }
//        public virtual DbSet<Priority> Priorities { get; set; }
//        public virtual DbSet<Replying> Replyings { get; set; }
//        public virtual DbSet<State> States { get; set; }
//        public virtual DbSet<SubCategory> SubCategories { get; set; }
//        public virtual DbSet<Ticket> Tickets { get; set; }
//        public virtual DbSet<UploadedFile> UploadedFiles { get; set; }

//        //protected override void OnModelCreating(ModelBuilder modelBuilder)
//        //{


//        //    base.OnModelCreating(modelBuilder);

//        //}




//        protected override void OnModelCreating(DbModelBuilder modelBuilder)
//        {
//            modelBuilder.Entity<aspnet_Applications>()
//                .HasMany(e => e.aspnet_Membership)
//                .WithRequired(e => e.aspnet_Applications)
//                .WillCascadeOnDelete(false);

//            modelBuilder.Entity<aspnet_Applications>()
//                .HasMany(e => e.aspnet_Paths)
//                .WithRequired(e => e.aspnet_Applications)
//                .WillCascadeOnDelete(false);

//            modelBuilder.Entity<aspnet_Applications>()
//                .HasMany(e => e.aspnet_Roles)
//                .WithRequired(e => e.aspnet_Applications)
//                .WillCascadeOnDelete(false);

//            modelBuilder.Entity<aspnet_Applications>()
//                .HasMany(e => e.aspnet_Users)
//                .WithRequired(e => e.aspnet_Applications)
//                .WillCascadeOnDelete(false);

//            modelBuilder.Entity<aspnet_Paths>()
//                .HasOptional(e => e.aspnet_PersonalizationAllUsers)
//                .WithRequired(e => e.aspnet_Paths);

//            modelBuilder.Entity<aspnet_Roles>()
//                .HasMany(e => e.aspnet_Users)
//                .WithMany(e => e.aspnet_Roles)
//                .Map(m => m.ToTable("aspnet_UsersInRoles").MapLeftKey("RoleId").MapRightKey("UserId"));

//            modelBuilder.Entity<aspnet_Users>()
//                .HasOptional(e => e.aspnet_Membership)
//                .WithRequired(e => e.aspnet_Users);

//            modelBuilder.Entity<aspnet_Users>()
//                .HasOptional(e => e.aspnet_Profile)
//                .WithRequired(e => e.aspnet_Users);

//            modelBuilder.Entity<aspnet_WebEvent_Events>()
//                .Property(e => e.EventId)
//                .IsFixedLength()
//                .IsUnicode(false);

//            modelBuilder.Entity<aspnet_WebEvent_Events>()
//                .Property(e => e.EventSequence)
//                .HasPrecision(19, 0);

//            modelBuilder.Entity<aspnet_WebEvent_Events>()
//                .Property(e => e.EventOccurrence)
//                .HasPrecision(19, 0);

//            modelBuilder.Entity<Category>()
//                .Property(e => e.CategoryName)
//                .IsUnicode(false);

//            modelBuilder.Entity<Category>()
//                .HasMany(e => e.Category1)
//                .WithOptional(e => e.Category2)
//                .HasForeignKey(e => e.ParentCategoryID);

//            modelBuilder.Entity<SubCategory>()
//                .Property(e => e.SubCategoryName)
//                .IsUnicode(false);

//            modelBuilder.Entity<SubCategory>()
//                .HasMany(e => e.SubCategory1)
//                .WithOptional(e => e.SubCategory2)
//                .HasForeignKey(e => e.ParentSubCategoryID);
//        }

//        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//        {
//            optionsBuilder.UseSqlServer("Server=HQLISMSHERIF\\SQLEXPRESS;Database=HelpDesk;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;");
//        }

//    }


//}




namespace HelpDesk.DAL
{
    public class HelpDesk_DbContext : DbContext
    {
        public HelpDesk_DbContext(DbContextOptions<HelpDesk_DbContext> options) : base(options)
        {
        }

        public virtual DbSet<aspnet_Applications> aspnet_Applications { get; set; }
        public virtual DbSet<aspnet_Membership> aspnet_Membership { get; set; }
        public virtual DbSet<aspnet_Paths> aspnet_Paths { get; set; }
        public virtual DbSet<aspnet_PersonalizationAllUsers> aspnet_PersonalizationAllUsers { get; set; }
        public virtual DbSet<aspnet_PersonalizationPerUser> aspnet_PersonalizationPerUser { get; set; }
        public virtual DbSet<aspnet_Profile> aspnet_Profile { get; set; }
        public virtual DbSet<aspnet_Roles> aspnet_Roles { get; set; }
        public virtual DbSet<aspnet_SchemaVersions> aspnet_SchemaVersions { get; set; }
        public virtual DbSet<aspnet_Users> aspnet_Users { get; set; }
        public virtual DbSet<aspnet_WebEvent_Events> aspnet_WebEvent_Events { get; set; }
        public virtual DbSet<AssignTicket> AssignTickets { get; set; }
        public virtual DbSet<BusinessUnit> BusinessUnits { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Priority> Priorities { get; set; }
        public virtual DbSet<Replying> Replyings { get; set; }
        public virtual DbSet<State> States { get; set; }
        public virtual DbSet<SubCategory> SubCategories { get; set; }
        public virtual DbSet<Ticket> Tickets { get; set; }
        public virtual DbSet<UploadedFile> UploadedFiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<aspnet_Applications>()
                .HasMany(e => e.aspnet_Membership)
                .WithOne(e => e.aspnet_Applications)
                .HasForeignKey(e => e.ApplicationId) // Adjust FK property as necessary
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<aspnet_Applications>()
                .HasMany(e => e.aspnet_Paths)
                .WithOne(e => e.aspnet_Applications)
                .HasForeignKey(e => e.ApplicationId) // Adjust FK property as necessary
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<aspnet_Applications>()
                .HasMany(e => e.aspnet_Roles)
                .WithOne(e => e.aspnet_Applications)
                .HasForeignKey(e => e.ApplicationId) // Adjust FK property as necessary
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<aspnet_Applications>()
                .HasMany(e => e.aspnet_Users)
                .WithOne(e => e.aspnet_Applications)
                .HasForeignKey(e => e.ApplicationId) // Adjust FK property as necessary
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<aspnet_Paths>()
                .HasOne(e => e.aspnet_PersonalizationAllUsers)
                .WithOne(e => e.aspnet_Paths)
                .HasForeignKey<aspnet_PersonalizationAllUsers>(e => e.PathId); // Adjust as necessary

            modelBuilder.Entity<aspnet_Roles>()
                .HasMany(e => e.aspnet_Users)
                .WithMany(e => e.aspnet_Roles)
                .UsingEntity<Dictionary<string, object>>(
                    "aspnet_UsersInRoles",
                    j => j
                        .HasOne<aspnet_Users>()
                        .WithMany()
                        .HasForeignKey("UserId"),
                    j => j
                        .HasOne<aspnet_Roles>()
                        .WithMany()
                        .HasForeignKey("RoleId"));

            modelBuilder.Entity<aspnet_Users>()
                .HasOne(e => e.aspnet_Membership)
                .WithOne(e => e.aspnet_Users)
                .HasForeignKey<aspnet_Membership>(e => e.UserId); // Adjust as necessary

            modelBuilder.Entity<aspnet_Users>()
                .HasOne(e => e.aspnet_Profile)
                .WithOne(e => e.aspnet_Users)
                .HasForeignKey<aspnet_Profile>(e => e.UserId); // Adjust as necessary

            modelBuilder.Entity<aspnet_WebEvent_Events>()
                .Property(e => e.EventId)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<aspnet_WebEvent_Events>()
                .Property(e => e.EventSequence)
                .HasPrecision(19, 0);

            modelBuilder.Entity<aspnet_WebEvent_Events>()
                .Property(e => e.EventOccurrence)
                .HasPrecision(19, 0);

            modelBuilder.Entity<Category>()
                .Property(e => e.CategoryName)
                .IsUnicode(false);

            modelBuilder.Entity<Category>()
                .HasMany(e => e.Category1)
                .WithOne(e => e.Category2)
                .HasForeignKey(e => e.ParentCategoryID);

            modelBuilder.Entity<SubCategory>()
                .Property(e => e.SubCategoryName)
                .IsUnicode(false);

            modelBuilder.Entity<SubCategory>()
                .HasMany(e => e.SubCategory1)
                .WithOne(e => e.SubCategory2)
                .HasForeignKey(e => e.ParentSubCategoryID);

            modelBuilder.Entity<aspnet_SchemaVersions>()
               .HasKey(s => new { s.Feature, s.CompatibleSchemaVersion });

            // Additional configurations can go here

            base.OnModelCreating(modelBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=HQLISMSHERIF\\SQLEXPRESS;Database=HelpDesk;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;");
            }
        }
    }
}
