using ApiDeTarefasMySQL.Dominio;

namespace ApiDeTarefasMySQL.Dados.Repositorio;

public interface ITarefaRepositorio
{
    Task<IEnumerable<Tarefa>> GetAllAsync();
    Task<Tarefa?> ObterPorIdAsync(int id);
    Task<Tarefa> AdicionarAsync(Tarefa tarefa);
    Task AtualizarAsync(Tarefa tarefa);
    Task RemoverAsync(int id);
    
}