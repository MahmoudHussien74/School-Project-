using Microsoft.EntityFrameworkCore;
using SchoolProject.Date.Entites;
using SchoolProject.Infrustructure.Abstracts;
using SchoolProject.Infrustructure.Context;
using SchoolProject.Infrustructure.InfrastructureBase;

namespace SchoolProject.Infrustructure.Repository
{
    public class SubjentRepository : GenericRepositoryAsync<Subjects>, ISubjentRepository
    {
        private readonly DbSet<Subjects> _subjects;
        public SubjentRepository(ApplicationDbcontext dbcontext) : base(dbcontext)
        {
            _subjects = dbcontext.Set<Subjects>();
        }
    }
}
