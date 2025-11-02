namespace CidadaniaInteligenteX.Application.DTOs
{
    public class CidadaoDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public DateTime DataNascimento { get; set; }
        public string EnderecoCompleto { get; set; } = string.Empty;
    }
}
