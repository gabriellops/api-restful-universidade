using Universidade.Domain.Entities;
using Universidade.Domain.Interfaces.Repositories;
using Universidade.Infrastructure.Contexts;

namespace Universidade.Infrastructure.Repositories
{
    public class EnderecoRepository : BaseRepository<EnderecoEntities>, IEnderecoRepository
    {
        public EnderecoRepository(UniversidadeContext universidadeContext) : base(universidadeContext)
        {
        }
    }
}
