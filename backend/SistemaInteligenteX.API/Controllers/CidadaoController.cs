using MediatR;
using Microsoft.AspNetCore.Mvc;
using SistemaInteligenteX.Application.Commands.CadastrarCidadao;
using SistemaInteligenteX.Application.Commands.AtualizarCidadao;
using SistemaInteligenteX.Application.Commands.DeletarCidadao;
using SistemaInteligenteX.Application.Queries.Cidadaos;

namespace SistemaInteligenteX.API.Controllers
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
        public async Task<IActionResult> CadastrarCidadao([FromBody] CadastrarCidadaoCommand comando)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _mediator.Send(comando);
            
            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtAction(nameof(ObterCidadaoPorId), new { id = result.Data!.Id }, result.Data);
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
         
        [HttpGet]
        public async Task<IActionResult> ObterTodosCidadaos()
        {
            var query = new GetAllCidadaosQuery();
            var cidadaos = await _mediator.Send(query);

            return Ok(cidadaos);
        }
          
        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarCidadao(Guid id, [FromBody] UpdateCidadaoCommand? comando)
        {
            if (comando == null)
            {
                return BadRequest(new { error = "O corpo da requisição não pode ser vazio. Formato esperado: { \"nome\": \"string\", \"dataNascimento\": \"2023-01-01T00:00:00Z\", \"endereco\": { \"logradouro\": \"string\", \"numero\": \"string\", \"bairro\": \"string\", \"cidade\": \"string\", \"estado\": \"SP\", \"cep\": \"12345678\" } }" });
            }

            comando.Id = id;

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _mediator.Send(comando);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarCidadao(Guid id)
        {
            var comando = new DeletarCidadaoCommand(id);
            var removido = await _mediator.Send(comando);

            if (!removido)
                return NotFound();

            return NoContent();
        }
    }
}
