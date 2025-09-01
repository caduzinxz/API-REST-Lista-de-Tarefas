namespace ApiDeTarefasMySQL.Services;
using ApiDeTarefasMySQL.Dados.Repositorio;
using ApiDeTarefasMySQL.Dominio;

public class TarefaServico: ITarefaServico
{
    private readonly ITarefaRepositorio _tarefaRepositorio;

    public TarefaServico(ITarefaRepositorio tarefaRepositorio)
    {
        _tarefaRepositorio = tarefaRepositorio;
    }

    public async Task<IEnumerable<Tarefa>> ObterTodasAsync() => await
        _tarefaRepositorio.GetAllAsync();

    public async Task<Tarefa?> ObterTarefaPorIdAsync(int id)=> await 
        _tarefaRepositorio.ObterPorIdAsync(id); 

    public async Task<IEnumerable<Tarefa>> ObterTodasTarefasAsync()=>  await _tarefaRepositorio.GetAllAsync(); 

    public async Task<Tarefa> CriarTarefaAsync(Tarefa tarefa) => await 
        _tarefaRepositorio.AdicionarAsync(tarefa); 
    

    public async Task AtualizarTarefaAsync(int id, Tarefa tarefa)
    {
        if (id != tarefa.Id)
        {
            //Lançar exceção ou tratar erro
            return;
        }
        await _tarefaRepositorio.AtualizarAsync(tarefa);
    }

    public async Task RemoverTarefaAsync(int id)=> await _tarefaRepositorio.RemoverAsync(id);
    
}