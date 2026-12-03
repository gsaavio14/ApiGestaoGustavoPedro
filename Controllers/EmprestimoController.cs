using ApiGestaoProcessos.Dtos;
using ApiGestaoProcessos.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestaoProcessos.Controllers
{
    [Route("emprestimos")]
    [ApiController]
    public class EmprestimoController(EmprestimoService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await service.FindAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var emprestimo = await service.FindById(id);

            return emprestimo is null
                ? NotFound(new { Mensagem = $"Empréstimo {id} não encontrado" })
                : Ok(emprestimo);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] EmprestimoDto data)
        {
            var result = await service.Create(data);

            if (!result.Sucesso)
            {
                return BadRequest(new { Mensagem = result.Erro });
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Resultado!.Id }, result.Resultado);
        }

        // PUT: /emprestimos/{id} - Renova (muda a data prevista de devolução)
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] EmprestimoUpdateDto data)
        {
            var result = await service.Update(id, data);

            if (!result.Encontrado)
            {
                return NotFound(new { Mensagem = $"Empréstimo {id} não encontrado" });
            }

            return result.Erro is null
                ? NoContent()
                : BadRequest(new { Mensagem = result.Erro });
        }

        // POST: /emprestimos/{id}/devolucao - Devolve o livro e calcula a multa
        [HttpPost("{id}/devolucao")]
        public async Task<IActionResult> Devolucao(int id)
        {
            var result = await service.Devolver(id);

            if (!result.Encontrado)
            {
                return NotFound(new { Mensagem = $"Empréstimo {id} não encontrado" });
            }

            return result.Erro is null
                ? Ok(result.Resultado)
                : BadRequest(new { Mensagem = result.Erro });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await service.Delete(id);

            return deleted
                ? NoContent()
                : NotFound(new { Mensagem = $"Empréstimo {id} não encontrado" });
        }
    }
}