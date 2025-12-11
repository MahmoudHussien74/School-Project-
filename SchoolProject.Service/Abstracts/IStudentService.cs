using SchoolProject.Date.Entites;

namespace SchoolProject.Service.Abstracts
{
    public interface IStudentService
    {
        Task<List<Student>> GetListOfStudent();
        Task<Student> GetStudent(int id);
        Task<Student> AddAsync(Student student);
        Task<string> EditAsync(Student student);
        Task<bool> DeleteAsync(int id);
        IQueryable<Student> GetStudentPaginatedAsync();
    }
}
