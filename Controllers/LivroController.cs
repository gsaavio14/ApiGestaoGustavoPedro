using ApiGestaoProcessos.Dtos;
using ApiGestaoProcessos.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestaoProcessos.Controllers
{
    [Route("livros")]
    [ApiController]
    public class LivroController(LivroService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await service.FindAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var livro = await service.FindById(id);

            return livro is null
                ? NotFound(new { Mensagem = $"Livro {id} não encontrado" })
                : Ok(livro);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] LivroDto data)
        {
            var result = await service.Create(data);

            if (!result.Sucesso)
            {
                return BadRequest(new { Mensagem = result.Erro });
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Resultado!.Id }, result.Resultado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] LivroDto data)
        {
            var result = await service.Update(id, data);

            if (!result.Encontrado)
            {
                return NotFound(new { Mensagem = $"Livro {id} não encontrado" });
            }

            return result.Erro is null
                ? NoContent()
                : BadRequest(new { Mensagem = result.Erro });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.Delete(id);

            if (!result.Encontrado)
            {
                return NotFound(new { Mensagem = $"Livro {id} não encontrado" });
            }

            return result.Erro is null
                ? NoContent()
                : BadRequest(new { Mensagem = result.Erro });
        }
    }
}