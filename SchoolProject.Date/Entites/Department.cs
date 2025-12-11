using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolProject.Date.Entites
{
    public partial class Department
    {

        public Department()
        {
            Students = new HashSet<Student>();
            DepartmetSubjects = new HashSet<DepartmetSubject>();
        }


        [Key]
        public int DID { get; set; }
        [StringLength(200)]
        public string DName { get; set; }

        public int? InsManger { get; set; }

        [InverseProperty("Department")]
        public virtual ICollection<Student> Students { get; set; }

        [InverseProperty(nameof(Instructor.Department))]

        public virtual ICollection<Instructor> Instructors { get; set; }

        [InverseProperty("Department")]
        public virtual ICollection<DepartmetSubject> DepartmetSubjects { get; set; }

        [ForeignKey("InsManger")]
        public Instructor Instructor { get; set; }

    }
}