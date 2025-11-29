using AutoMapper;
using MediatR;
using SchoolProject.Core.Base;
using SchoolProject.Core.Features.Students.Queries.Models;
using SchoolProject.Core.Features.Students.Queries.Query;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Core.Features.Students.Queries.Handler
{
    public class GetHandler(IStudentService studentService,IMapper mapper) : IRequestHandler<GetQuery,Response<GetStudentResponse>>
    {
        private readonly IStudentService _studentService = studentService;
        private readonly IMapper _mapper = mapper;
       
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
    }
}
