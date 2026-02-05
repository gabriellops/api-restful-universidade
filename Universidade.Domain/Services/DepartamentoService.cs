using System.Linq.Expressions;
using Universidade.Domain.Entities;
using Universidade.Domain.Interfaces.Repositories;
using Universidade.Domain.Interfaces.Services;

namespace Universidade.Domain.Services
{
    public class DepartamentoService : BaseService<DepartamentoEntities>, IDepartamentoService
    {
        public readonly IDepartamentoRepository _departamentoRepository;
        public DepartamentoService(IDepartamentoRepository departamentoRepository) : base(departamentoRepository)
        {
        }

        public async Task  AtualizarNomeAsync(int id, string nome)
        {
            var entity = await ObterPorIdAsync(id);

            entity.Nome = nome;
            entity.DataAlteracao = DateTime.Now;
            entity.UsuarioAlteracao = UserId;

            await _departamentoRepository.EditAsync(entity);

        }
    }
}