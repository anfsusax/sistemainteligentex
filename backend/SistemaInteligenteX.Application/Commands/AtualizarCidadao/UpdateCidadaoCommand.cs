using MediatR;

namespace SistemaInteligenteX.Application.Commands.AtualizarCidadao
{
    public class UpdateCidadaoCommand : IRequest<Unit>
    {
        public Guid Id { get; set; }
        public string? Nome { get; set; }
        public DateTime? DataNascimento { get; set; }
        public EnderecoDto? Endereco { get; set; }

        public class EnderecoDto
        {
            public string? Logradouro { get; set; }
            public string? Numero { get; set; }
            public string? Bairro { get; set; }
            public string? Cidade { get; set; }
            public string? Estado { get; set; }
            public string? Cep { get; set; }
        }
    }
}
