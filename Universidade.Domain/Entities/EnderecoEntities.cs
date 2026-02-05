namespace Universidade.Domain.Entities
{
    public class EnderecoEntities : BaseEntities
    {
        public string Rua { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public string Complemento { get; set; }

        public virtual ICollection<DepartamentoEntities> Departamentos { get; set; }
        public virtual ICollection<UsuarioEntities> Usuarios { get; set; }
    }
}