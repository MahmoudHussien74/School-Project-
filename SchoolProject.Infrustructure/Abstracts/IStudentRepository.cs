using SchoolProject.Date.Entites;
using SchoolProject.Infrustructure.InfrastructureBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Infrustructure.Abstracts
{
    public interface IStudentRepository: IGenericRepositoryAsync<Student>
    {
        public Task<List<Student>> GetAllAsync();
        public Task<Student> GetAsync(int id);
    }
}
