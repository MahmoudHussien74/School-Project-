using Microsoft.EntityFrameworkCore;
using SchoolProject.Date.Entites;
using SchoolProject.Infrustructure.Abstracts;
using SchoolProject.Service.Abstracts;

namespace SchoolProject.Service.Implementation
{
    public class DepartmentService(IDepartmentRepository departmentRepository) : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository = departmentRepository;


        public async Task<Department> GetDepartmentById(int id)
        {
            var student = await _departmentRepository.GetTableNoTracking()
                .Where(x => x.DID == id)
                .Include(x => x.Students)
                .Include(x => x.Instructors)
                .Include(x => x.DepartmetSubjects)
                .ThenInclude(x => x.Subjects)
                .Include(x => x.Instructor)
                .FirstOrDefaultAsync();

            return student;

        }
    }
}
