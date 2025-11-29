using Microsoft.EntityFrameworkCore;
using SchoolProject.Date.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Infrustructure.Context
{
    public class ApplicationDbcontext(DbContextOptions<ApplicationDbcontext> options):DbContext(options)
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<DepartmetSubject> DepartmetSubjects { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentSubject> StudentSubjects { get; set; }
        public DbSet<Subjects> Subjects { get; set; }


    }
}
