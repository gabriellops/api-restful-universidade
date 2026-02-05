using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Universidade.Api.Controllers;
using Universidade.Domain.Contracts.Request;
using Universidade.Domain.Contracts.Response;
using Universidade.Domain.Entities;
using Universidade.Domain.Interfaces.Services;
using Universidade.Domain.Utils;

namespace Empresa.Controllers
{

    [Authorize(Roles = ConstanteUtils.PerfilLogadoNome)]
    public class UsuariosController : BaseController<UsuarioEntities, UsuarioRequest, UsuarioResponse>
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IMapper _mapper;


        public UsuariosController(IUsuarioService service, IMapper mapper) : base(service, mapper)
        {
            _usuarioService = service;
            _mapper= mapper;
        }

        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(201)]
        public override async Task<ActionResult> PostAsync([FromBody] UsuarioRequest request)
        {
            var entity = _mapper.Map<UsuarioEntities>(request);
            await _usuarioService.CriarUsuarioAsync(entity);

            return Created(nameof(PostAsync), new { id = entity.Id });
        }

        [HttpPatch("{id}")]
        [ProducesResponseType(200)]
        public async Task<ActionResult> PatchAsync([FromRoute] int id, [FromBody] UsuarioNomeRequest request)
        {
            await _usuarioService.AtualizarNomeAsync(id, request.Nome);
            return Ok();
        }

        [HttpGet("nome")]
        [ProducesResponseType(200)]
        public async Task<ActionResult<List<UsuarioResponse>>> GetAsync([FromQuery] string nome)
        {
            var entities = await _usuarioService.ObterTodosAsync(x => x.Nome.Contains(nome));
            var response = _mapper.Map<List<UsuarioResponse>>(entities);
            return Ok(response);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        public override async Task<ActionResult> PutAsync([FromRoute] int id, [FromBody] UsuarioRequest request)
        {
            var entity = _mapper.Map<UsuarioEntities>(request);
            entity.Id = id;
            await _usuarioService.AtualizarUsuarioAsync(entity);

            return NoContent();
        }

        [HttpGet("{id}")]
        [ProducesResponseType(200)]
        public override async Task<ActionResult<UsuarioResponse>> GetByIdAsync([FromRoute] int id)
        {
            var entity = await _usuarioService.ObterPorIdUsuarioAsync(id);
            return Ok(_mapper.Map<UsuarioResponse>(entity));
        }

        [HttpGet]
        [ProducesResponseType(200)]
        public override async Task<ActionResult<List<UsuarioResponse>>> GetAsync()
        {
            var entity = await _usuarioService.ObterTodosUsuarioAsync();
            return Ok(_mapper.Map<List<UsuarioResponse>>(entity));
        }
    }
}