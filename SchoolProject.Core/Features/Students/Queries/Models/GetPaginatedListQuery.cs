using MediatR;
using SchoolProject.Core.Features.Students.Queries.Result;
using SchoolProject.Core.Wrapper;

namespace SchoolProject.Core.Features.Students.Queries.Models
{
    public class GetPaginatedListQuery : IRequest<PaginatedResult<GetStudentPaginatedListResponse>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
