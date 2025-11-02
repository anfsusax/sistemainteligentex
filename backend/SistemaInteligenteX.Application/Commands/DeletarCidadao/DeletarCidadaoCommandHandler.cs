using MediatR;
using SistemaInteligenteX.Application.Interfaces;
using SistemaInteligenteX.Domain.Entities;

namespace SistemaInteligenteX.Application.Commands.DeletarCidadao
{
    public class DeletarCidadaoCommandHandler : IRequestHandler<DeletarCidadaoCommand, bool>
    {
        private readonly ICidadaoRepository _repository;
        private readonly IUnitOfWork _uow;

        public DeletarCidadaoCommandHandler(ICidadaoRepository repository, IUnitOfWork uow)
        {
            _repository = repository;
            _uow = uow;
        }

        public async Task<bool> Handle(DeletarCidadaoCommand request, CancellationToken cancellationToken)
        {
            var cidadao = await _repository.ObterPorIdAsync(request.Id);
            
            if (cidadao == null)
                return false;

            await _repository.RemoverAsync(cidadao);
            await _uow.CommitAsync();

            return true;
        }
    }
}

