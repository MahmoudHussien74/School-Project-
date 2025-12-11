using Microsoft.EntityFrameworkCore;
using SchoolProject.Date.Entites;

namespace SchoolProject.Infrustructure.Context
{
    public class ApplicationDbcontext(DbContextOptions<ApplicationDbcontext> options) : DbContext(options)
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<DepartmetSubject> DepartmetSubjects { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentSubject> StudentSubjects { get; set; }
        public DbSet<Subjects> Subjects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DepartmetSubject>()
                        .HasKey(x => new { x.SubID, x.DID });
            modelBuilder.Entity<Ins_Subject>()
                        .HasKey(x => new { x.SubID, x.InsID });

            modelBuilder.Entity<StudentSubject>()
                        .HasKey(x => new { x.SubID, x.StudID });


            modelBuilder.Entity<Instructor>()
                        .HasKey(x => x.InsID);

            modelBuilder.Entity<Instructor>()
                        .Property(c => c.Salary)
                        .HasColumnType("decimal(18, 2)");

            modelBuilder.Entity<Instructor>()
                        .HasOne(x => x.DepartmentManger)
                        .WithOne(x => x.Instructor)
                        .HasForeignKey<Department>(x => x.InsManger)
                        .OnDelete(DeleteBehavior.Restrict);




            base.OnModelCreating(modelBuilder);
        }
    }
}
