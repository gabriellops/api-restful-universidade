namespace Universidade.Domain.Contracts.Response
{
    public class UsuarioResponse : BaseResponse
    {
        public EnderecoResponse EnderecoId { get; set; }
        public EnderecoResponse DepartamentoId { get; set; }
        public CursoResponse CursoId { get; set; }
        public PerfilResponse PerfilId { get; set; }
        public string Cpf { get; set; }
        public string Nome { get; set; }
        public DateTime DataNascimento { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
    }
}