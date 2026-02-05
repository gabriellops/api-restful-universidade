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
    public class DepartamentosController : BaseController<DepartamentoEntities, DepartamentoRequest, DepartamentoResponse>
    {
        private readonly IDepartamentoService _departamentoService;
        private readonly IMapper _mapper;

        public DepartamentosController(IDepartamentoService service, IMapper mapper) : base(service, mapper)
        {
            _departamentoService = service;
            _mapper = mapper;
        }


        [HttpPatch("{id}")]
        [ProducesResponseType(200)]
        public async Task<ActionResult> PatchAsync([FromRoute] int id, [FromBody] DepartamentoRequest request)
        {
            await _departamentoService.AtualizarNomeAsync(id, request.Nome);

            return Ok();
        }
    }
}