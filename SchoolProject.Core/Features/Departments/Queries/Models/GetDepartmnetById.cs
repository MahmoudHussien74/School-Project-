using MediatR;
using SchoolProject.Core.Base;
using SchoolProject.Core.Features.Departments.Queries.Results;

namespace SchoolProject.Core.Features.Departments.Queries.Models
{
    public class GetDepartmnetByIdQuery : IRequest<Response<GetDeparmentByIdResponse>>
    {
        public int Id { get; set; }
        public GetDepartmnetByIdQuery(int id)
        {
            Id = id;
        }
    }
}
