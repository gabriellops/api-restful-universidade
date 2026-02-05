using System.ComponentModel.DataAnnotations;

namespace Universidade.Domain.Contracts.Request
{
    public class CursoRequest
    {
        [Required(ErrorMessage = "O campo 'Nome' é obrigatorio")]
        public string Nome { get; set; }
        public string Turno { get; set; }
        public string Duracao { get; set; }
        public string TipoCurso { get; set; }
    }
}
