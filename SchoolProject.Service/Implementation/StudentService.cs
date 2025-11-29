using SchoolProject.Date.Entites;
using SchoolProject.Infrustructure.Abstracts;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Service.Implementation
{
    public class StudentService(IStudentRepository studentRepository) : IStudentService
    {
        private readonly IStudentRepository _studentRepository = studentRepository;

        public async Task<Student> AddAsync(Student student)
        {
            var std = await _studentRepository.AddAsync(student);
            return std;
        }

        public async Task<List<Student>> GetListOfStudent()=>
            await _studentRepository.GetAllAsync();

        public async Task<Student> GetStudent(int id)=>
            await _studentRepository.GetAsync(id);
        
        
    }
}
