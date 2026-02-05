using Universidade.Domain.Entities;
using Universidade.Domain.Interfaces.Repositories;
using Universidade.Infrastructure.Contexts;

namespace Universidade.Infrastructure.Repositories
{
    public class CursoRepository : BaseRepository<CursoEntities>, ICursoRepository
    {
        public CursoRepository(UniversidadeContext universidadeContext) : base(universidadeContext)
        {
        }
    }
}
