namespace Universidade.Domain.Contracts.Response
{
    public class DepartamentoResponse : BaseResponse
    {
        public EnderecoResponse EnderecoId { get; set; }
        public string Nome { get; set; }
    }
}
