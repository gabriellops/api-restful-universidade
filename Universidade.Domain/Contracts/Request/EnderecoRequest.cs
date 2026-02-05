using System.ComponentModel.DataAnnotations;

namespace Universidade.Domain.Contracts.Request
{
    public class EnderecoRequest
    {
        [Required(ErrorMessage = "O campo 'Cep' é obrigatorio")]
        public string Cep { get; set; }
        public string Rua { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public string Complemento { get; set; }
    }
}