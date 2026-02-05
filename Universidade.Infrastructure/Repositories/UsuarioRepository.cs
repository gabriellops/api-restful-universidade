using Universidade.Domain.Entities;
using Universidade.Domain.Interfaces.Repositories;
using Universidade.Infrastructure.Contexts;

namespace Universidade.Infrastructure.Repositories
{
    public class UsuarioRepository : BaseRepository<UsuarioEntities>, IUsuarioRepository
    {
        public UsuarioRepository(UniversidadeContext universidadeContext) : base(universidadeContext)
        {
        }
    }
}
