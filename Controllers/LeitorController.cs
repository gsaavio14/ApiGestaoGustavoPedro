using ApiGestaoProcessos.Dtos;
using ApiGestaoProcessos.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestaoProcessos.Controllers
{
    [Route("leitores")]
    [ApiController]
    public class LeitorController(LeitorService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await service.FindAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var leitor = await service.FindById(id);

            return leitor is null
                ? NotFound(new { Mensagem = $"Leitor {id} não encontrado" })
                : Ok(leitor);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] LeitorDto data)
        {
            var result = await service.Create(data);

            if (!result.Sucesso)
            {
                return BadRequest(new { Mensagem = result.Erro });
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Resultado!.Id }, result.Resultado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] LeitorDto data)
        {
            var result = await service.Update(id, data);

            if (!result.Encontrado)
            {
                return NotFound(new { Mensagem = $"Leitor {id} não encontrado" });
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
                return NotFound(new { Mensagem = $"Leitor {id} não encontrado" });
            }

            return result.Erro is null
                ? NoContent()
                : BadRequest(new { Mensagem = result.Erro });
        }

        [HttpGet("{id}/emprestimos")]
        public async Task<IActionResult> GetEmprestimos(int id)
        {
            var emprestimos = await service.FindEmprestimos(id);

            return emprestimos is null
                ? NotFound(new { Mensagem = $"Leitor {id} não encontrado" })
                : Ok(emprestimos);
        }
    }
}