using SistemaInteligenteX.Application.Common;
using SistemaInteligenteX.Application.Common.DTOs;
using SistemaInteligenteX.Application.Interfaces;
using SistemaInteligenteX.Domain.Entities;
using MediatR;

namespace SistemaInteligenteX.Application.Commands.CadastrarCidadao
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
            var cidadaoExistente = await _cidadaoRepository.GetByCpfAsync(request.Cpf);
            if (cidadaoExistente != null)
            {
                return Result<CidadaoDto>.Fail("Já existe um cidadão cadastrado com este CPF.");
            }

            var endereco = new Endereco(
                request.Logradouro, request.Numero, request.Bairro,
                request.Cidade, request.Estado, request.Cep
            );

            var cidadao = new Cidadao(request.Nome, request.Cpf, request.DataNascimento, endereco);

            await _cidadaoRepository.AddAsync(cidadao);
            await _uow.CommitAsync();

            var dto = new CidadaoDto
            {
                Id = cidadao.Id,
                Nome = cidadao.Nome,
                Cpf = cidadao.Cpf,
                DataNascimento = cidadao.DataNascimento,
                Logradouro = cidadao.Endereco.Logradouro,
                Numero = cidadao.Endereco.Numero,
                Bairro = cidadao.Endereco.Bairro,
                Cidade = cidadao.Endereco.Cidade,
                Estado = cidadao.Endereco.Estado,
                Cep = cidadao.Endereco.Cep
            };

            return Result<CidadaoDto>.Ok(dto, "Cidadão cadastrado com sucesso!");
        }
    }
}
