using ApiDeTarefasMySQL.Dominio;

namespace ApiDeTarefasMySQL.Services;
using ApiDeTarefasMySQL.Services;

public interface ITarefaServico
{
    Task<IEnumerable<Tarefa>> ObterTodasTarefasAsync();
    Task<Tarefa?> ObterTarefaPorIdAsync(int id);
    Task<Tarefa> CriarTarefaAsync(Tarefa tarefa);
    Task AtualizarTarefaAsync(int id, Tarefa tarefa);
    Task RemoverTarefaAsync(int id);
}