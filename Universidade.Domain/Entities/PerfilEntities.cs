namespace Universidade.Domain.Entities
{
    public class PerfilEntities : BaseEntities
    {
        public string Nome { get; set; }

        public virtual ICollection<UsuarioEntities> Usuarios { get; set; }
    }
}