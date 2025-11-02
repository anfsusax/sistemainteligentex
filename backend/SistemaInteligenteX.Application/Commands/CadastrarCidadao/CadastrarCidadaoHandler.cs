using CidadaniaInteligenteX.Application.Common;
using CidadaniaInteligenteX.Application.DTOs;
using CidadaniaInteligenteX.Application.Interfaces;
using CidadaniaInteligenteX.Domain.Entities;
using MediatR;
using SistemaInteligenteX.Application.Commands.CadastrarCidadao;
using SistemaInteligenteX.Domain.Interfaces;

namespace CidadaniaInteligenteX.Application.Commands.CadastrarCidadao
{
    public class CadastrarCidadaoHandler : IRequestHandler<CadastrarCidadaoCommand, Result<CidadaoDto>>
    {
        private readonly ICidadaoRepository _cidadaoRepository;
        private readonly IUnitOfWork _uow;

        public CadastrarCidadaoHandler(ICidadaoRepository cidadaoRepository, IUnitOfWork uow)
        {
            _cidadaoRepository = cidadaoRepository;
            _uow = uow;
        }

        public async Task<Result<CidadaoDto>> Handle(CadastrarCidadaoCommand request, CancellationToken cancellationToken)
        {
            var endereco = new Endereco(
                request.Logradouro, request.Numero, request.Bairro,
                request.Cidade, request.Estado, request.Cep
            );

            var cidadao = new Cidadao(request.Nome, request.Cpf, request.DataNascimento, endereco);

            await _cidadaoRepository.AdicionarAsync(cidadao);
            await _uow.CommitAsync();

            var dto = new CidadaoDto
            {
                Id = cidadao.Id,
                Nome = cidadao.Nome,
                Cpf = cidadao.Cpf,
                DataNascimento = cidadao.DataNascimento,
                EnderecoCompleto = cidadao.Endereco.ToString()
            };

            return Result<CidadaoDto>.Ok(dto, "Cidadão cadastrado com sucesso!");
        }
    }
}
