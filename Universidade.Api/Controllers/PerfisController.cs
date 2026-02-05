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
    public class PerfisController : BaseController<PerfilEntities, PerfilRequest, PerfilResponse>
    {
        private readonly IPerfilService _perfilService;
        private readonly IMapper _mapper;

        public PerfisController(IPerfilService service, IMapper mapper) : base(service, mapper)
        {
            _perfilService = service;
            _mapper = mapper;
        }

        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(201)]
        public override async Task<ActionResult> PostAsync([FromBody] PerfilRequest request)
        {
            var entity = _mapper.Map<PerfilEntities>(request);
            await _perfilService.AdicionarAsync(entity);

            return Created(nameof(PostAsync), new { id = entity.Id });
        }
    }
}