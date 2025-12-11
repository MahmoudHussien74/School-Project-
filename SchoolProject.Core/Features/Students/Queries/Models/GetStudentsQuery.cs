using MediatR;
using SchoolProject.Core.Base;

namespace SchoolProject.Core.Features.Students.Queries.Models
{
    public class GetStudentsQuery : IRequest<Response<List<GetStudentResponse>>>
    {

    }
}

