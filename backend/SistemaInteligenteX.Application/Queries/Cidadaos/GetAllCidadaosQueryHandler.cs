using MediatR;
using SistemaInteligenteX.Application.Common.DTOs;
using SistemaInteligenteX.Application.Interfaces;
using SistemaInteligenteX.Domain.Entities;

namespace SistemaInteligenteX.Application.Queries.Cidadaos
{
    public class GetAllCidadaosQueryHandler : IRequestHandler<GetAllCidadaosQuery, List<CidadaoDto>>
    {
        private readonly ICidadaoRepository _repository;

        public GetAllCidadaosQueryHandler(ICidadaoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CidadaoDto>> Handle(GetAllCidadaosQuery request, CancellationToken cancellationToken)
        {
            var cidadaos = await _repository.ObterTodosAsync();

            return cidadaos.Select(c => new CidadaoDto
            {
                Id = c.Id,
                Nome = c.Nome,
                Cpf = c.Cpf,
                DataNascimento = c.DataNascimento,
                Logradouro = c.Endereco?.Logradouro ?? string.Empty,
                Numero = c.Endereco?.Numero ?? string.Empty,
                Bairro = c.Endereco?.Bairro ?? string.Empty,
                Cidade = c.Endereco?.Cidade ?? string.Empty,
                Estado = c.Endereco?.Estado ?? string.Empty,
                Cep = c.Endereco?.Cep ?? string.Empty
            }).ToList();
        }
    }
}

