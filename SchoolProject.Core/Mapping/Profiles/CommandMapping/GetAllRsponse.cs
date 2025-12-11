using SchoolProject.Core.Features.Students.Queries.Models;
using SchoolProject.Date.Entites;

namespace SchoolProject.Core.Features.Students.Queries
{
    public partial class StudentProfile
    {
        public void GetAllRsponse()
        {
            CreateMap<Student, GetStudentResponse>()
               .ForMember(dest => dest.StudentId, option => option.MapFrom(src => src.StudID));
                
        }
    }
}
