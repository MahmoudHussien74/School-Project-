using MediatR;
using SchoolProject.Core.Base;
using SchoolProject.Core.Features.Students.Queries.Models;

namespace SchoolProject.Core.Features.Students.Queries.Query
{
    public class GetQuery:IRequest <Response<GetStudentResponse>>
    {
        public int Id { get; set; }
        public GetQuery(int id)
        {
            Id = id;
        }
    }
}
