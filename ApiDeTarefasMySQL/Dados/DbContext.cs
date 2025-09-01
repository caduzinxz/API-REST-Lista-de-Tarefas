namespace ApiDeTarefasMySQL.Dados;
using Microsoft.EntityFrameworkCore;
using ApiDeTarefasMySQL.Dominio;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options): base(options){}
    public DbSet<Tarefa> Tarefas { get; set; }
}