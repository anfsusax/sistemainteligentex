using MediatR;

namespace SistemaInteligenteX.Application.Commands.DeletarCidadao
{
    public class DeletarCidadaoCommand : IRequest<bool>
    {
        public Guid Id { get; set; }

        public DeletarCidadaoCommand(Guid id)
        {
            Id = id;
        }
    }
}

