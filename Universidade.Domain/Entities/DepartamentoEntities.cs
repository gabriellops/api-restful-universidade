namespace Universidade.Domain.Entities
{
    public class DepartamentoEntities : BaseEntities
    {
        public int EnderecoId { get; set; }
        public virtual EnderecoEntities Endereco { get; set; }
        public string Nome { get; set; }

        public virtual ICollection<UsuarioEntities> Usuarios { get; set; }
    }
}