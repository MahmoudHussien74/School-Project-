using SchoolProject.Core.Features.Students.Commands.Model;
using SchoolProject.Date.Entites;

namespace SchoolProject.Core.Features.Students.Queries
{
    public partial class StudentProfile
    {
        public void EditStudentMapping()
        {
            CreateMap<EditStudentCommand, Student>()
              .ForMember(dest => dest.StudID, op => op.MapFrom(src => src.Id)).
              ForMember(dest => dest.DID, op => op.MapFrom(src => src.DID));


        }
    }
}
