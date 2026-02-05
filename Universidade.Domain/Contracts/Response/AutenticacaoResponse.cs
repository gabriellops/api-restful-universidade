namespace Universidade.Domain.Contracts.Response
{
    public class AutenticacaoResponse
    {
        public string Token { get; set; }
        public DateTime? DataExpiracao { get; set; }
    }
}