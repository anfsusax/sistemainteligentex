
using CidadaniaInteligenteX.Application.Cidadaos.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SistemaInteligenteX.Application.Commands.CadastrarCidadao;

namespace CidadaniaInteligenteX.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CidadaoController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CidadaoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CriarCidadao([FromBody] CadastrarCidadaoCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(ObterCidadaoPorId), new { id }, new { id });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterCidadaoPorId(Guid id)
        {
            var query = new GetCidadaoByIdQuery(id);
            var cidadao = await _mediator.Send(query);

            if (cidadao == null)
                return NotFound();

            return Ok(cidadao);
        }
    }
}
