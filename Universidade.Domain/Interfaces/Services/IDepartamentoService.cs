
using Universidade.Domain.Entities;

namespace Universidade.Domain.Interfaces.Services
{
    public interface IDepartamentoService : IBaseService<DepartamentoEntities>
    {
        Task AtualizarNomeAsync(int id, string nome);

    }
}