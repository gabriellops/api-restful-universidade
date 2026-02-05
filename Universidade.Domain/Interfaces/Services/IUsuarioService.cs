using Universidade.Domain.Contracts.Response;
using Universidade.Domain.Entities;

namespace Universidade.Domain.Interfaces.Services
{
    public interface IUsuarioService : IBaseService<UsuarioEntities>
    {
        Task CriarUsuarioAsync(UsuarioEntities usuario);
        Task AtualizarUsuarioAsync(UsuarioEntities usuario);
        Task<AutenticacaoResponse> AutenticarAsync(string email, string senha);
        Task AtualizarNomeAsync(int id, string nome);
        Task<List<UsuarioEntities>> ObterTodosUsuarioAsync();
        Task<UsuarioEntities> ObterPorIdUsuarioAsync(int id);

    }
}