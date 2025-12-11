using MediatR;
using SchoolProject.Core.Base;

namespace SchoolProject.Core.Features.Students.Queries.Models
{
    public class GetQuery : IRequest<Response<GetStudentResponse>>
    {
        public int Id { get; set; }
        public GetQuery(int id)
        {
            Id = id;
        }
    }
}
