using MediatR;
using SistemaInteligenteX.Application.Common.DTOs;

namespace SistemaInteligenteX.Application.Queries.Cidadaos
{
    public record GetCidadaoByIdQuery(Guid Id) : IRequest<CidadaoDto?>;
}

