using MediatR;
using SistemaInteligenteX.Application.Common.DTOs;
using SistemaInteligenteX.Application.Interfaces;
using SistemaInteligenteX.Domain.Entities;

namespace SistemaInteligenteX.Application.Queries.Cidadaos
{
    public class GetCidadaoByIdQueryHandler : IRequestHandler<GetCidadaoByIdQuery, CidadaoDto?>
    {
        private readonly ICidadaoRepository _repository;

        public GetCidadaoByIdQueryHandler(ICidadaoRepository repository)
        {
            _repository = repository;
        }

        public async Task<CidadaoDto?> Handle(GetCidadaoByIdQuery request, CancellationToken cancellationToken)
        {
            var cidadao = await _repository.ObterPorIdAsync(request.Id);
            
            if (cidadao == null)
                return null;

            return new CidadaoDto
            {
                Id = cidadao.Id,
                Nome = cidadao.Nome,
                Cpf = cidadao.Cpf,
                DataNascimento = cidadao.DataNascimento,
                Logradouro = cidadao.Endereco?.Logradouro ?? string.Empty,
                Numero = cidadao.Endereco?.Numero ?? string.Empty,
                Bairro = cidadao.Endereco?.Bairro ?? string.Empty,
                Cidade = cidadao.Endereco?.Cidade ?? string.Empty,
                Estado = cidadao.Endereco?.Estado ?? string.Empty,
                Cep = cidadao.Endereco?.Cep ?? string.Empty
            };
        }
    }
}

