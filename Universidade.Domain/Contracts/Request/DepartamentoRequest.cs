using System.ComponentModel.DataAnnotations;

namespace Universidade.Domain.Contracts.Request
{
    public class DepartamentoRequest
    {
        public int EnderecoId { get; set; }
        [Required(ErrorMessage = "O campo 'Nome' é obrigatorio")]
        public string Nome { get; set; }
    }
}
