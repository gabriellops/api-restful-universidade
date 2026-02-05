using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Universidade.Api.Controllers;
using Universidade.Domain.Contracts.Request;
using Universidade.Domain.Contracts.Response;
using Universidade.Domain.Entities;
using Universidade.Domain.Interfaces.Services;
using Universidade.Domain.Services;
using Universidade.Domain.Utils;

namespace Empresa.Controllers
{
    [Authorize(Roles = ConstanteUtils.PerfilLogadoNome)]
    public class CursosController : BaseController<CursoEntities, CursoRequest, CursoResponse>
    {
        private readonly ICursoService _cursoService;
        private readonly IMapper _mapper;

        public CursosController(ICursoService service, IMapper mapper) : base(service, mapper)
        {
            _cursoService = service;
            _mapper = mapper;
        }

        [HttpPatch("{id}")]
        [ProducesResponseType(200)]
        public async Task<ActionResult> PatchAsync([FromRoute] int id, [FromBody] CursoTurnoRequest request)
        {
            await _cursoService.AtualizarTurnoAsync(id, request.Turno);
            return Ok();
        }

    }
}