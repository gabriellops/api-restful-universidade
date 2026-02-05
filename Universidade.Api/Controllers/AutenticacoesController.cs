using Microsoft.AspNetCore.Mvc;
using Universidade.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Universidade.Domain.Contracts.Response;
using Universidade.Domain.Contracts.Request;

namespace Universidade.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(InformacaoResponse), 400)]
    [ProducesResponseType(typeof(InformacaoResponse), 401)]
    [ProducesResponseType(typeof(InformacaoResponse), 403)]
    [ProducesResponseType(typeof(InformacaoResponse), 404)]
    [ProducesResponseType(typeof(InformacaoResponse), 500)]
    public class AutenticacoesController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public AutenticacoesController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost]
        [ProducesResponseType(200)]
        public async Task<ActionResult<AutenticacaoResponse>> PostAsync([FromBody] AutenticacaoRequest request)
        {
            var response = await _usuarioService.AutenticarAsync(request.CPF, request.Senha);
            return Ok(response);
        }
    }
}