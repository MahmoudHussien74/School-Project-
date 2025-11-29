using System.ComponentModel.DataAnnotations;

namespace SchoolProject.Core.Features.Students.Queries.Models
{
    public class GetStudentResponse
    {
        public int StudentId { get; set; }
        [StringLength(maximumLength: 200)]
        public string Name { get; set; }
        [StringLength(500)]
        public string Address { get; set; }
        [StringLength(500)]
        public string Phone { get; set; }
        public int? DID { get; set; }
    }
}
