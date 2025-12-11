using MediatR;
using SchoolProject.Date.Entites;

namespace SchoolProject.Core.Features.Students.Commands.Query
{
    public class AddStudentCommand : IRequest<Student>
    {

        public string Name { get; set; }
        public string Address { get; set; }

        public string Phone { get; set; }
        public int? DID { get; set; }
    }
}
