using AutoMapper;
using Universidade.Domain.Contracts.Request;
using Universidade.Domain.Contracts.Response;
using Universidade.Domain.Entities;

namespace Universidade.Api.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Entity to Request

            CreateMap<EnderecoRequest, EnderecoEntities>();
            CreateMap<DepartamentoRequest, DepartamentoEntities>();
            CreateMap<CursoRequest, CursoEntities>();
            CreateMap<UsuarioRequest, UsuarioEntities>();
            CreateMap<PerfilRequest, UsuarioEntities>();

            #endregion

            #region Request to Entity

            CreateMap<EnderecoEntities, EnderecoRequest>();
            CreateMap<DepartamentoEntities, DepartamentoRequest>();
            CreateMap<CursoEntities, CursoRequest>();
            CreateMap<UsuarioEntities, UsuarioRequest>();
            CreateMap<UsuarioEntities, PerfilRequest>();

            #endregion
        }
    }
}