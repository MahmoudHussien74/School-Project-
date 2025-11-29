using System.ComponentModel.DataAnnotations;

namespace SchoolProject.Date.Entites
{
    public partial class Department
    {

        [Key]
        public int DID { get; set; }
        [StringLength(500)]
        public string DName { get; set; }
        public virtual ICollection<Student> Students { get; set; }
    }
}