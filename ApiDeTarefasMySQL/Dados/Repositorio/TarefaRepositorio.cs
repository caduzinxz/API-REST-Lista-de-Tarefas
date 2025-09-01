namespace ApiDeTarefasMySQL.Dados.Repositorio;
using Microsoft.EntityFrameworkCore;
using ApiDeTarefasMySQL.Dominio;

public class TarefaRepositorio : ITarefaRepositorio
{
    private readonly AppDbContext _contexto;

    public TarefaRepositorio(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IEnumerable<Tarefa>> GetAllAsync()
    {
        return await _contexto.Tarefas.ToListAsync();
    }

    public async Task<Tarefa?> ObterPorIdAsync(int id)
    {
        return await _contexto.Tarefas.FindAsync(id);
    }
    
    public async Task<Tarefa> AdicionarAsync(Tarefa tarefa)
    {
        _contexto.Tarefas.Add(tarefa);
        await _contexto.SaveChangesAsync();
        return tarefa;
    }

    public async Task AtualizarAsync(Tarefa tarefa)
    {
        _contexto.Entry(tarefa).State = EntityState.Modified;
        await _contexto.SaveChangesAsync();
    }

    public async Task RemoverAsync(int id)
    {
        var tarefa = await ObterPorIdAsync(id);
        if (tarefa != null)
        {
            _contexto.Tarefas.Remove(tarefa);
            await _contexto.SaveChangesAsync();
        }
    }
}