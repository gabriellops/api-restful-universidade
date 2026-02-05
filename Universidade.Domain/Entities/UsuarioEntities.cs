namespace Universidade.Domain.Entities
{
    public class UsuarioEntities : BaseEntities
    {
        public virtual EnderecoEntities Endereco { get; set; }
        public virtual DepartamentoEntities Departamento { get; set; }
        public virtual CursoEntities Curso { get; set; }
        public string Nome { get; set; }
        public string Senha { get; set; }
        public string Cpf { get; set; }
        public DateTime DataNascimento { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }

        public int PerfilId { get; set; }
        public virtual PerfilEntities Perfil { get; set; }
    }   
}