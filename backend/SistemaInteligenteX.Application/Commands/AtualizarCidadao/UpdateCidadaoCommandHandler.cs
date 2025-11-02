using SistemaInteligenteX.Application.Interfaces;
using SistemaInteligenteX.Application.Exceptions;
using SistemaInteligenteX.Domain.Entities;
using MediatR;

namespace SistemaInteligenteX.Application.Commands.AtualizarCidadao
{
    public class UpdateCidadaoCommandHandler : IRequestHandler<UpdateCidadaoCommand, Unit>
    {
        private readonly ICidadaoRepository _repository;
        private readonly IUnitOfWork _uow;

        public UpdateCidadaoCommandHandler(ICidadaoRepository repository, IUnitOfWork uow)
        {
            _repository = repository;
            _uow = uow;
        }

        public async Task<Unit> Handle(UpdateCidadaoCommand request, CancellationToken cancellationToken)
        {
            var cidadao = await _repository.ObterPorIdAsync(request.Id);
            if (cidadao == null)
                throw new NotFoundException("Cidadão", request.Id);

            // Atualiza apenas os campos que foram fornecidos (PATCH-like)
            if (!string.IsNullOrWhiteSpace(request.Nome))
            {
                cidadao.AtualizarNome(request.Nome);
            }

            if (request.DataNascimento.HasValue)
            {
                cidadao.AtualizarDataNascimento(request.DataNascimento.Value);
            }

            // Atualiza endereço apenas se foi fornecido e se pelo menos um campo foi preenchido
            if (request.Endereco != null && 
                (!string.IsNullOrWhiteSpace(request.Endereco.Logradouro) ||
                 !string.IsNullOrWhiteSpace(request.Endereco.Numero) ||
                 !string.IsNullOrWhiteSpace(request.Endereco.Bairro) ||
                 !string.IsNullOrWhiteSpace(request.Endereco.Cidade) ||
                 !string.IsNullOrWhiteSpace(request.Endereco.Estado) ||
                 !string.IsNullOrWhiteSpace(request.Endereco.Cep)))
            {
                // Usa os valores fornecidos ou mantém os valores existentes
                var enderecoAtual = cidadao.Endereco;
                var novoEndereco = new Endereco(
                    !string.IsNullOrWhiteSpace(request.Endereco.Logradouro) ? request.Endereco.Logradouro : enderecoAtual.Logradouro,
                    !string.IsNullOrWhiteSpace(request.Endereco.Numero) ? request.Endereco.Numero : enderecoAtual.Numero,
                    !string.IsNullOrWhiteSpace(request.Endereco.Bairro) ? request.Endereco.Bairro : enderecoAtual.Bairro,
                    !string.IsNullOrWhiteSpace(request.Endereco.Cidade) ? request.Endereco.Cidade : enderecoAtual.Cidade,
                    !string.IsNullOrWhiteSpace(request.Endereco.Estado) ? request.Endereco.Estado : enderecoAtual.Estado,
                    !string.IsNullOrWhiteSpace(request.Endereco.Cep) ? request.Endereco.Cep : enderecoAtual.Cep
                );
                cidadao.AtualizarEndereco(novoEndereco);
            }

            await _repository.AtualizarAsync(cidadao);
            await _uow.CommitAsync();

            return Unit.Value;
        }
    }
}
