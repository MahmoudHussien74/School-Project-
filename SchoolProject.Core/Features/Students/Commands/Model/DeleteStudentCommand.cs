using MediatR;
using SchoolProject.Core.Base;

namespace SchoolProject.Core.Features.Students.Commands.Model
{
    public class DeleteStudentCommand : IRequest<Response<string>>
    {
        public int Id { get; set; }
        public DeleteStudentCommand(int id)
        {
            Id = id;
        }
    }
}
