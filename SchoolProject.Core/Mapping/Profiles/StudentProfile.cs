using AutoMapper;
using SchoolProject.Core.Features.Students.Commands.Query;
using SchoolProject.Date.Entites;

namespace SchoolProject.Core.Features.Students.Queries
{
    public partial class StudentProfile : Profile
    {
        public StudentProfile()
        {
            GetResponseMapping();
            CreateMap<AddStudentCommand, Student>();
            EditStudentMapping();
        }
    }
}
