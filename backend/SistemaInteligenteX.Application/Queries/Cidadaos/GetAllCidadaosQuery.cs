using MediatR;
using SistemaInteligenteX.Application.Common.DTOs;

namespace SistemaInteligenteX.Application.Queries.Cidadaos
{
    public class GetAllCidadaosQuery : IRequest<List<CidadaoDto>>
    {
    }
}

