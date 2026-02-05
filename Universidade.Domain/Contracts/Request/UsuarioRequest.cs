namespace Universidade.Domain.Contracts.Request
{
    public class UsuarioRequest
    {
        public int EnderecoId { get; set; }
        public int DepartamentoId { get; set; }
        public string Nome { get; set; }
        public string Cpf { get; set; }
        public DateTime DataNascimento { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }

    }
}