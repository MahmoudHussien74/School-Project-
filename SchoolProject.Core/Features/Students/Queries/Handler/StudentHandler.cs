using AutoMapper;
using MediatR;
using SchoolProject.Core.Base;
using SchoolProject.Core.Features.Students.Queries.Models;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Core.Features.Students.Queries.Handler
{
    public class StudentHandler(IStudentService studentService,IMapper mapper) :ResponseHandler, IRequestHandler<GetStudentsQuery,Response<List<GetStudentResponse>>>
    {
        private readonly IStudentService _studentService = studentService;
        private readonly IMapper _mapper = mapper;

       
        public async Task<Response<List<GetStudentResponse>>> Handle(GetStudentsQuery request, CancellationToken cancellationToken)
        {
            var std = await _studentService.GetListOfStudent();

             var mapStd = _mapper.Map<List<GetStudentResponse>>(std);

            return Success(mapStd);
            
        }
    }
}
