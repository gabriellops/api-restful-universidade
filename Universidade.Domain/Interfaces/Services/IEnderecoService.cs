
using Universidade.Domain.Contracts.Response;
using Universidade.Domain.Entities;

namespace Universidade.Domain.Interfaces.Services
{
    public interface IEnderecoService
    {
        Task<BrasilCepEntities> ObterDadosPorCepAsync(string cep);
    }
}