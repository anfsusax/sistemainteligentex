using MediatR;
using CidadaniaInteligenteX.Domain.Entities;
using CidadaniaInteligenteX.Application.Interfaces;

namespace CidadaniaInteligenteX.Application.Cidadaos.Queries
{
    public class GetCidadaoByIdQueryHandler : IRequestHandler<GetCidadaoByIdQuery, Cidadao?>
    {
        private readonly ICidadaoRepository _repository;

        public GetCidadaoByIdQueryHandler(ICidadaoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Cidadao?> Handle(GetCidadaoByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.ObterPorIdAsync(request.Id);
        }
    }
}
