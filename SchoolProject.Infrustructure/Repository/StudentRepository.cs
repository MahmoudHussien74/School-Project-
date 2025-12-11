using Microsoft.EntityFrameworkCore;
using SchoolProject.Date.Entites;
using SchoolProject.Infrustructure.Abstracts;
using SchoolProject.Infrustructure.Context;
using SchoolProject.Infrustructure.InfrastructureBase;

namespace SchoolProject.Infrustructure.Repository
{
    public class StudentRepository : GenericRepositoryAsync<Student>, IStudentRepository
    {
        private readonly DbSet<Student> _students;
        public StudentRepository(ApplicationDbcontext context) : base(context)
        {
            _students = context.Set<Student>();
        }
        public async Task<List<Student>> GetAllAsync()
        {
            return await _students.AsNoTracking().ToListAsync();
        }
        public async Task<Student> GetAsync(int id)
        {
            var student = await GetByIdAsync(id);
            return student;
        }
        public async Task<string> NameIsExsistAsync(string Name)
        {
            var student = await _students.Where(x => x.Name == Name).FirstOrDefaultAsync();

            if (student is null)
                return "null";
            return "ok";
        }

    }
}