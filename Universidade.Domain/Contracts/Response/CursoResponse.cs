namespace Universidade.Domain.Contracts.Response
{
    public class CursoResponse : BaseResponse
    {
        public DepartamentoResponse DepartamentoId { get; set; }
        public string Nome { get; set; }
        public string Turno { get; set; }
        public string Duracao { get; set; }
        public string TipoCurso { get; set; }
    }
}