using AutoMapper;
using MediatR;
using SchoolProject.Core.Base;
using SchoolProject.Core.Features.Students.Commands.Model;
using SchoolProject.Core.Features.Students.Commands.Query;
using SchoolProject.Date.Entites;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Core.Features.Students.Commands.Handler
{

    public class StudentCommandHandler(IStudentService studentService, IMapper mapper) : ResponseHandler,
        IRequestHandler<AddStudentCommand, Student>,
        IRequestHandler<EditStudentCommand, Response<string>>,
        IRequestHandler<DeleteStudentCommand, Response<string>>
    {
        private readonly IStudentService _studentService = studentService;
        private readonly IMapper _mapper = mapper;

        public async Task<Student> Handle(AddStudentCommand request, CancellationToken cancellationToken)
        {

            var std = await _studentService.AddAsync(_mapper.Map<Student>(request));

            return std;
        }

        public async Task<Response<string>> Handle(EditStudentCommand request, CancellationToken cancellationToken)
        {
            var std = await _studentService.GetStudent(request.Id);

            if (std is null)
                return NotFound<string>();

            var studentMap = _mapper.Map<Student>(request);

            var result = await _studentService.EditAsync(studentMap);

            if (result is null)
                return NotFound<string>();

            if (result == "Updated")
                return Created<string>($"Edit Success{studentMap.StudID}");

            return BadRequest<string>();
        }

        public async Task<Response<string>> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentService.DeleteAsync(request.Id);

            if (!student)
                return NotFound<string>();

            return RemovedSuccess("Deleted");

        }
    }
}
