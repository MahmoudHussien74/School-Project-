using SchoolProject.Date.Entites;
using SchoolProject.Infrustructure.InfrastructureBase;

namespace SchoolProject.Infrustructure.Abstracts
{
    public interface IStudentRepository : IGenericRepositoryAsync<Student>
    {
        public Task<List<Student>> GetAllAsync();
        public Task<Student> GetAsync(int id);
        public Task<string> NameIsExsistAsync(string Name);

    }
}
