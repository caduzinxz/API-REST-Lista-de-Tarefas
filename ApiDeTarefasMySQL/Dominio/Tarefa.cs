namespace ApiDeTarefasMySQL.Dominio;
using System.ComponentModel.DataAnnotations;

public class Tarefa
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public string Titulo { get; set; } = String.Empty;  
    public bool Concluida { get; set; }
}