using System.Linq.Expressions;
using Universidade.Domain.Entities;
using Universidade.Domain.Exceptions;
using Universidade.Domain.Interfaces.Repositories;
using Universidade.Domain.Interfaces.Services;

namespace Universidade.Domain.Services
{
    public class BaseService<T> : IBaseService<T> where T : BaseEntities
    {

        private readonly IBaseRepository<T> _repository;
        public readonly int? UserId;
        public readonly string UserPerfil;

        public BaseService(IBaseRepository<T> repository)
        {
            _repository = repository;
        }
        public async Task<List<T>> ObterTodosAsync(Expression<Func<T, bool>> expression)
        {
            return await _repository.ListAsync(expression);
        }

        public async Task<List<T>> ObterTodosAsync()
        {
            return await _repository.ListAsync(x => x.Ativo);
        }

        public async Task<T> ObterAsync(Expression<Func<T, bool>> expression)
        {
            var entity = await _repository.FindAsync(expression);

            if (entity == null)
                throw new InformacaoException(Enums.EStatusException.NaoEncontrado, $"Nenhum dado encontrado");

            return entity;
        }

        public async Task<T> ObterPorIdAsync(int id)
        {
            return await _repository.FindAsync(x => x.Id == id && x.Ativo);
        }

        public async Task AdicionarAsync(T entity)
        {
            entity.DataCriacao = DateTime.Now;
            entity.UsuarioCriacao = UserId;

            await _repository.AddAsync(entity);
        }

        public async Task AlterarAsync(T entity)
        {
            var find = await _repository.FindAsNoTrackingAsync(x => x.Id == entity.Id && x.Ativo);

            if (find == null)
                throw new InformacaoException(Enums.EStatusException.NaoEncontrado, $"Nenhum dado encontrado para o Id {entity.Id}");

            entity.DataCriacao = find.DataCriacao;
            entity.DataAlteracao = DateTime.Now;
            entity.UsuarioAlteracao = UserId;

            await _repository.EditAsync(entity);
        }

        public async Task DeletarAsync(int id)
        {
            var entity = await _repository.FindAsync(id);

            if (entity == null)
                throw new InformacaoException(Enums.EStatusException.NaoEncontrado, $"Nenhum dado encontrado para o Id {entity.Id}");

            entity.UsuarioAlteracao = UserId;
            entity.DataAlteracao = DateTime.Now;
            entity.Ativo = false;

            await _repository.EditAsync(entity);
        }
    }
}