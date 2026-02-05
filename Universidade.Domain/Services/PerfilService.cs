using Universidade.Domain.Entities;
using Universidade.Domain.Interfaces.Repositories;
using Universidade.Domain.Interfaces.Services;

namespace Universidade.Domain.Services
{
    public class PerfilService : BaseService<PerfilEntities>, IPerfilService
    {
        public PerfilService(IPerfilRepository perfilRepository) : base(perfilRepository)
        {
        }
    }
}