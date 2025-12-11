using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolProject.Date.Entites
{
    public class Ins_Subject
    {
        [Key]
        public int InsID { get; set; }
        [Key]
        public int SubID { get; set; }

        [ForeignKey(nameof(InsID))]
        public Instructor Instructor { get; set; }
        [ForeignKey(nameof(SubID))]
        public Subjects Subjects { get; set; }
    }
}
