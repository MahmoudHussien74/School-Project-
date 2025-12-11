using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolProject.Date.Entites
{
    public class Instructor
    {
        [Key]
        public int InsID { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }
        public string Position { get; set; }
        public int SupervisorId { get; set; }

        public decimal Salary { get; set; }
        public int DID { get; set; }
        [ForeignKey(nameof(DID))]

        public Department Department { get; set; }
        [InverseProperty("Instructor")]
        public Department DepartmentManger { get; set; }

    }
}
