using Microsoft.AspNetCore.Mvc;

namespace Projeto02.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefasController : ControllerBase
    {
        private static readonly List<Tarefa> Tarefas = [];
        private static int idAtual = 1;

        [HttpGet("listar")]
        public ActionResult<List<Tarefa>> ListarTarefas()
        {
            return Ok(Tarefas);
        }

        [HttpPost("incluir")]
        public ActionResult<Tarefa> IncluirTarefa([FromBody] Tarefa novaTarefa)
        {
            novaTarefa.Id = idAtual;
            idAtual++;
            Tarefas.Add(novaTarefa);
            return novaTarefa;
        }
    }
    public class Tarefa
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public bool Concluída { get; set; }
    }
}