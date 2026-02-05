using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Universidade.Api.Controllers;
using Universidade.Domain.Contracts.Response;
using Universidade.Domain.Interfaces.Services;

namespace Empresa.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EnderecosController : ControllerBase
    {
        private readonly IEnderecoService _enderecoService;
        private readonly IMapper _mapper;

        public EnderecosController(IEnderecoService service, IMapper mapper)
        {
            _enderecoService = service;
            _mapper = mapper;
        }


        [HttpGet("cep/{cep}")]
        [ProducesResponseType(200)]
        public async Task<ActionResult> GetByCep([FromRoute] string cep)
        {
            var entity = await _enderecoService.ObterDadosPorCepAsync(cep);
            var response = _mapper.Map<EnderecoResponse>(entity);

            return Ok(response);
        }
    }
}