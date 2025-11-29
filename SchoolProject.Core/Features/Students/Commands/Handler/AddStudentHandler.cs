using AutoMapper;
using MediatR;
using SchoolProject.Core.Features.Students.Commands.Query;
using SchoolProject.Date.Entites;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Core.Features.Students.Commands.Handler
{
    
    public class AddStudentHandler(IStudentService studentService,IMapper mapper) : IRequestHandler<AddStudentCommand, Student>
    {
        private readonly IStudentService _studentService = studentService;
        private readonly IMapper _mapper = mapper;

        public async Task<Student> Handle(AddStudentCommand request, CancellationToken cancellationToken)
        {

            var std =  await _studentService.AddAsync(_mapper.Map<Student>(request));

         

            return std ;
        }

        
    }
}
