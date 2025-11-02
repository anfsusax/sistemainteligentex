using MediatR;
using SistemaInteligenteX.Application.Common;
using SistemaInteligenteX.Application.Common.DTOs;

namespace SistemaInteligenteX.Application.Commands.CadastrarCidadao
{
    public class CadastrarCidadaoCommand : IRequest<Result<CidadaoDto>>
    {
        public string Nome { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public DateTime DataNascimento { get; set; }
        public string Logradouro { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Bairro { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
    }
}
