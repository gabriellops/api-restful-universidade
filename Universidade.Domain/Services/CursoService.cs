using System.Linq.Expressions;
using Universidade.Domain.Entities;
using Universidade.Domain.Interfaces.Repositories;
using Universidade.Domain.Interfaces.Services;

namespace Universidade.Domain.Services
{
    public class CursoService : BaseService<CursoEntities>, ICursoService
    {
        public readonly ICursoRepository _cursoRepository;
        public CursoService(ICursoRepository cursoRepository) : base(cursoRepository)
        {
            _cursoRepository = cursoRepository;
        }

        public async Task AtualizarTurnoAsync(int id, string turno)
        {
            var entity = await ObterPorIdAsync(id);

            entity.Turno = turno;
            entity.DataAlteracao = DateTime.Now;
            entity.UsuarioAlteracao = UserId;

            await _cursoRepository.EditAsync(entity);

        }
    }
}