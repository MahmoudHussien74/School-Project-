using AutoMapper;
using MediatR;
using SchoolProject.Core.Base;
using SchoolProject.Core.Features.Students.Queries.Models;
using SchoolProject.Core.Features.Students.Queries.Result;
using SchoolProject.Core.Wrapper;
using SchoolProject.Date.Entites;
using SchoolProject.Service.Abstracts;
using System.Linq.Expressions;

namespace SchoolProject.Core.Features.Students.Queries.Handler
{
    public class StudentHandler(IStudentService studentService, IMapper mapper) : ResponseHandler,
         IRequestHandler<GetStudentsQuery, Response<List<GetStudentResponse>>>,
         IRequestHandler<GetQuery, Response<GetStudentResponse>>,
         IRequestHandler<GetPaginatedListQuery, PaginatedResult<GetStudentPaginatedListResponse>>
    {
        private readonly IStudentService _studentService = studentService;
        private readonly IMapper _mapper = mapper;


        public async Task<Response<List<GetStudentResponse>>> Handle(GetStudentsQuery request, CancellationToken cancellationToken)
        {
            var std = await _studentService.GetListOfStudent();

            var mapStd = _mapper.Map<List<GetStudentResponse>>(std);

            return Success(mapStd);

        }

        public async Task<Response<GetStudentResponse>> Handle(GetQuery request, CancellationToken cancellationToken)
        {
            var std = await _studentService.GetStudent(request.Id);

            if (std is null)
                return new Response<GetStudentResponse>(
                message: "Student Not Found",
                succeeded: false);

            var mapStd = _mapper.Map<GetStudentResponse>(std);

            return new Response<GetStudentResponse>(mapStd);
        }

        public Task<PaginatedResult<GetStudentPaginatedListResponse>> Handle(GetPaginatedListQuery request, CancellationToken cancellationToken)
        {
            Expression<Func<Student, GetStudentPaginatedListResponse>> expression = e =>
            new GetStudentPaginatedListResponse(e.StudID, e.Name, e.Address, e.Department.DName);


            var quarable = _studentService.GetStudentPaginatedAsync();

            var paginated = quarable.Select(expression).ToPaginatedListAsync(request.PageNumber, request.PageSize);

            return paginated;
        }
    }
}
