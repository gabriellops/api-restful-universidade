using Universidade.Domain.Entities;
using Universidade.Domain.Interfaces.Repositories;
using Universidade.Infrastructure.Contexts;

namespace Universidade.Infrastructure.Repositories
{
    public class DepartamentoRepository : BaseRepository<DepartamentoEntities>, IDepartamentoRepository
    {
        public DepartamentoRepository(UniversidadeContext universidadeContext) : base(universidadeContext)
        {
        }
    }
}
