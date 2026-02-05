using Universidade.Domain.Entities;
using Universidade.Domain.Interfaces.Repositories;
using Universidade.Infrastructure.Contexts;

namespace Universidade.Infrastructure.Repositories
{
    public class PerfilRepository : BaseRepository<PerfilEntities>, IPerfilRepository
    {
        public PerfilRepository(UniversidadeContext universidadeContext) : base(universidadeContext)
        {
        }
    }
}
