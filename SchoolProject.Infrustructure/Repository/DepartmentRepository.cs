using Microsoft.EntityFrameworkCore;
using SchoolProject.Date.Entites;
using SchoolProject.Infrustructure.Abstracts;
using SchoolProject.Infrustructure.Context;
using SchoolProject.Infrustructure.InfrastructureBase;

namespace SchoolProject.Infrustructure.Repository
{
    public class DepartmentRepository : GenericRepositoryAsync<Department>, IDepartmentRepository
    {
        private readonly DbSet<Department> _Department;
        public DepartmentRepository(ApplicationDbcontext dbcontext) : base(dbcontext)
        {
            _Department = dbcontext.Set<Department>();
        }
    }
}
