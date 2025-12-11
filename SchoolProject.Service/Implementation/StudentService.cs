using Microsoft.EntityFrameworkCore;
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
        public async Task<List<Student>> GetListOfStudent() =>
            await _studentRepository.GetAllAsync();

        public async Task<Student> GetStudent(int id) =>
            await _studentRepository.GetAsync(id);


        public async Task<bool> NameIsExsist(string Name)
        {
            var std = await _studentRepository.NameIsExsistAsync(Name);

            if (std == "ok")
                return true;

            return false;
        }
        public async Task<bool> IsNameExcludeSelf(int id, string Name)
        {
            var std = await _studentRepository.GetTableNoTracking()
                                             .Where(x => x.Name == Name && x.StudID != id)
                                             .FirstOrDefaultAsync();

            if (std is null)
                return false;

            return true;
        }

        public async Task<string> EditAsync(Student student)
        {
            var std = await _studentRepository.GetAsync(student.StudID);

            if (std is null)
                return "null";

            std.Phone = student.Phone;
            std.Name = student.Name;
            std.Address = student.Address;

            await _studentRepository.UpdateAsync(std);
            await _studentRepository.SaveChangesAsync();


            return "Updated";
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var std = await _studentRepository.GetByIdAsync(id);

            if (std is null) return false;

            await _studentRepository.DeleteAsync(std);
            return true;
        }

        public IQueryable<Student> GetStudentPaginatedAsync()
        {
            return _studentRepository.
                     GetTableNoTracking()
                     .Include(x => x.Department)
                     .AsQueryable();

        }
    }
}
