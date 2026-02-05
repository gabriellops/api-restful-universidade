using Universidade.Domain.Enums;

namespace Universidade.Domain.Contracts.Response
{
    public class InformacaoResponse
    {
        public EStatusException Codigo { get; set; }
        public string Descricao { get; set; }
        public List<string> Mensagens { get; set; }
        public string Detalhe { get; set; }
    }
}