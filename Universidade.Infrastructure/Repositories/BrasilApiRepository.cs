using Universidade.Domain.Entities;
using Universidade.Infrastructure.Repositories;

namespace Universidade.Domain.Interfaces.Repositories
{
    public class BrasilApiRepository : BaseApiRepository, IBrasilApiRepository
    {
        public BrasilApiRepository(HttpClient httpClient) : base(httpClient)
        {
        }

        public async Task<BrasilCepEntities> GetDadosPorCepAsync(string cep)
        {
            return await GetAsync<BrasilCepEntities>($"/?cep={cep}");
        }
    }
}