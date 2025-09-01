using ApiDeTarefasMySQL.Dados.Repositorio;
using Microsoft.AspNetCore.Mvc;
using ApiDeTarefasMySQL.Dominio;
using ApiDeTarefasMySQL.Services;

namespace ApiDeTarefasMySQL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class TarefaController : ControllerBase
    {
        private readonly ITarefaServico _tarefaServico;

        public TarefaController(ITarefaServico tarefaServico)
        {
            _tarefaServico = tarefaServico;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tarefa>>> ObterTarefas()
        {
            var tarefas = await _tarefaServico.ObterTodasTarefasAsync();
            return Ok(tarefas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tarefa>> ObterTarefa(int id)
        {
            var tarefa = await _tarefaServico.ObterTarefaPorIdAsync(id);
            if(tarefa == null) return NotFound();
            return Ok(tarefa);
        }

        [HttpPost]
        public async Task<ActionResult<Tarefa>> CriarTarefa(Tarefa tarefa)
        {
            var tarefaCriada = await _tarefaServico.CriarTarefaAsync(tarefa);
            return CreatedAtAction(nameof(ObterTarefa), new { id = tarefaCriada.Id }, tarefaCriada);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarTarefa(int id, Tarefa tarefa)
        {
            if(id != tarefa.Id) return BadRequest();
            await _tarefaServico.AtualizarTarefaAsync(id, tarefa);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoverTarefa(int id)
        {
            await _tarefaServico.RemoverTarefaAsync(id);
            return NoContent();
        }
    }
}