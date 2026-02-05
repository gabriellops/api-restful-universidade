
using Universidade.Domain.Entities;

namespace Universidade.Domain.Interfaces.Services
{
    public interface ICursoService : IBaseService<CursoEntities>
    {
        Task AtualizarTurnoAsync(int id, string turno);
    }
}