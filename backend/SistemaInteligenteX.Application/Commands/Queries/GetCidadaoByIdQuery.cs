using MediatR;
using CidadaniaInteligenteX.Domain.Entities;

namespace CidadaniaInteligenteX.Application.Cidadaos.Queries
{
    public record GetCidadaoByIdQuery(Guid Id) : IRequest<Cidadao?>;
}
