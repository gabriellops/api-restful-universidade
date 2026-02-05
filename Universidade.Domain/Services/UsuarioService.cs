using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Universidade.Domain.Contracts.Response;
using Universidade.Domain.Entities;
using Universidade.Domain.Exceptions;
using Universidade.Domain.Interfaces.Repositories;
using Universidade.Domain.Interfaces.Services;
using Universidade.Domain.Services.Settings;
using Universidade.Domain.Utils;

namespace Universidade.Domain.Services
{
    public class UsuarioService : BaseService<UsuarioEntities>, IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly AppSetting _appSettings;

        public UsuarioService(IUsuarioRepository usuarioRepository) : base(usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;

        }

        public async Task CriarUsuarioAsync(UsuarioEntities usuario)
        {
            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha, BCrypt.Net.BCrypt.GenerateSalt());
            await AdicionarAsync(usuario);
        }

        public async Task AtualizarUsuarioAsync(UsuarioEntities usuario)
        {
            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha, BCrypt.Net.BCrypt.GenerateSalt());
            await AlterarAsync(usuario);
        }
        public async Task AtualizarNomeAsync(int id, string nome)
        {
            var entity = await ObterPorIdAsync(id);

            entity.Nome = nome;
            entity.DataAlteracao = DateTime.Now;
            entity.UsuarioAlteracao = UserId;

            await _usuarioRepository.EditAsync(entity);
        }

        public async Task<List<UsuarioEntities>> ObterTodosUsuarioAsync()
        {
            if (UserPerfil == ConstanteUtils.PerfilAlunoNome)
                return await ObterTodosAsync(x => x.Ativo && x.Id == UserId);
            else
                return await ObterTodosAsync();
        }

        public async Task<UsuarioEntities> ObterPorIdUsuarioAsync(int id)
        {
            if (UserPerfil == ConstanteUtils.PerfilAlunoNome)
                return await ObterAsync(x => x.Id == id && x.Ativo && x.Id == UserId);
            else
                return await ObterPorIdAsync(id);
        }

        public async Task<AutenticacaoResponse> AutenticarAsync(string cpf, string senha)
        {
            var entity = await ObterAsync(x => x.Cpf.Equals(cpf) && x.Ativo);

            if (!BCrypt.Net.BCrypt.Verify(senha, entity.Senha))
                throw new InformacaoException(Enums.EStatusException.FormatoIncorreto, "Usuário ou senha incorreta");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, entity.Id.ToString()),
                    new Claim(ClaimTypes.Name, entity.Nome),
                    new Claim(ClaimTypes.Email, entity.Cpf),
                    new Claim(ClaimTypes.Role, entity.Perfil.Nome)
                }),

                Expires = DateTime.UtcNow.AddDays(1),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_appSettings.JwtSecurityKey)),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return new AutenticacaoResponse
            {
                Token = tokenString,
                DataExpiracao = tokenDescriptor.Expires
            };
        }
    }
}