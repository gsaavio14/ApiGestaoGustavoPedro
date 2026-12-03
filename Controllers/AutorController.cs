using ApiGestaoProcessos.Dtos;
using ApiGestaoProcessos.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestaoProcessos.Controllers
{
    [Route("autores")]
    [ApiController]
    public class AutorController(AutorService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await service.FindAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var autor = await service.FindById(id);

            return autor is null
                ? NotFound(new { Mensagem = $"Autor {id} não encontrado" })
                : Ok(autor);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AutorDto data)
        {
            var autor = await service.Create(data);

            return CreatedAtAction(nameof(GetById), new { id = autor.Id }, autor);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] AutorDto data)
        {
            var updated = await service.Update(id, data);

            return updated
                ? NoContent()
                : NotFound(new { Mensagem = $"Autor {id} não encontrado" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await service.Delete(id);

            return deleted
                ? NoContent()
                : NotFound(new { Mensagem = $"Autor {id} não encontrado" });
        }

        [HttpGet("{id}/livros")]
        public async Task<IActionResult> GetLivros(int id)
        {
            var livros = await service.FindLivros(id);

            return livros is null
                ? NotFound(new { Mensagem = $"Autor {id} não encontrado" })
                : Ok(livros);
        }
    }
}