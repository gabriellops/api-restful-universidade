namespace Universidade.Domain.Entities
{
    public class CursoEntities : BaseEntities
    {
        public int DepartamentoId { get; set; }
        public virtual DepartamentoEntities Departamento { get; set; }
        public string Nome { get; set; }
        public string Turno { get; set; }
        public string Duracao { get; set; }
        public string TipoCurso { get; set; }


        public virtual ICollection<UsuarioEntities> Usuarios { get; set; }
    }
}