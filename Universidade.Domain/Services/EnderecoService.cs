using Universidade.Domain.Entities;
using Universidade.Domain.Interfaces.Repositories;
using Universidade.Domain.Interfaces.Services;

namespace Universidade.Domain.Services
{
    public class EnderecoService : IEnderecoService
    {
        private readonly IBrasilApiRepository _brasilApiRepository;

        public EnderecoService(IBrasilApiRepository brasilApiRepository)
        {
            _brasilApiRepository = brasilApiRepository;
        }

        public async Task<BrasilCepEntities> ObterDadosPorCepAsync(string cep)
        {
            return await _brasilApiRepository.GetDadosPorCepAsync(cep);
        }
    }
}