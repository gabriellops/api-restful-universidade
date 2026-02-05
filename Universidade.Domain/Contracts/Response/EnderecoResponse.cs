namespace Universidade.Domain.Contracts.Response
{
    public class EnderecoResponse : BaseResponse
    {
        public string Cep { get; set; }
        public string Rua { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public string Complemento { get; set; }
    }
}