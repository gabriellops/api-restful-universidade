using Universidade.Domain.Enums;
using Universidade.Domain.Utils;

namespace Universidade.Domain.Exceptions
{
    public class InformacaoException : Exception
    {
        public InformacaoException(EStatusException status, List<string> mensagens, Exception exception = null) 
            : base(status.Description(), exception)
        {
            Codigo = status;
            Mensagens = mensagens;
        }

        public InformacaoException(EStatusException status, string mensagem, Exception exception = null) 
            : base(status.Description(), exception)
        {
            Codigo = status;
            Mensagens = new List<string> { mensagem };
        }


        public EStatusException Codigo { get; }

        public List<string> Mensagens { get; }
    }
}