using SchoolProject.Core.Features.Departments.Queries.Results;
using SchoolProject.Date.Entites;
namespace SchoolProject.Core.Mapping.Departments
{
    partial class DepartmentProfile
    {
        public void GetDepartmentByIdMapping()
        {
            CreateMap<Department, GetDeparmentByIdResponse>()
                    .ForMember(dest => dest.DName, opt => opt.MapFrom(src => src.DName))
                    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.DID))
                    .ForMember(dest => dest.MangerName, opt => opt.MapFrom(src => src.Instructor.Name))
                    .ForMember(dest => dest.SubjectList, opt => opt.MapFrom(src => src.DepartmetSubjects))
                    .ForMember(dest => dest.StudentList, opt => opt.MapFrom(src => src.Students))
                    .ForMember(dest => dest.InstuctorList, opt => opt.MapFrom(src => src.Instructors));

            CreateMap<DepartmetSubject, SubjectResponse>()
                    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.SubID))
                    .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Subjects.SubjectName));


            CreateMap<Student, StudentResponse>()
                    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.StudID))
                    .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));


            CreateMap<Instructor, InstuctorResponse>()
                    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.InsID))
                    .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));



        }
    }
}
