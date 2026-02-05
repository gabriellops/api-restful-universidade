using System.ComponentModel.DataAnnotations;

namespace Universidade.Domain.Contracts.Request
{
    public class AutenticacaoRequest
    {
        [Required(ErrorMessage = "O campo 'CPF' é obrigatorio")]
        public string CPF { get; set; }

        [Required(ErrorMessage = "O campo 'Senha' é obrigatorio")]
        public string Senha { get; set; }
    }
}