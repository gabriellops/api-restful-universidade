using Universidade.Domain.Entities;

namespace Universidade.Domain.Interfaces.Repositories
{
    public interface IBrasilApiRepository
    {
        Task<BrasilCepEntities> GetDadosPorCepAsync(string cep);
    }
}