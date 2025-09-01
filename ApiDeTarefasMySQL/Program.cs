using Microsoft.EntityFrameworkCore; 
using ApiDeTarefasMySQL.Dados; 
using ApiDeTarefasMySQL.Dados.Repositorio; 
using ApiDeTarefasMySQL.Services; 
var builder = WebApplication.CreateBuilder(args); 
// 1. Configurar a conexão com o banco de dados 
var connectionString = builder.Configuration.GetConnectionString("ConexaoPadrao"); 
builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))); 
// 2. Adicionar serviços ao contêiner de injeção de dependência 
builder.Services.AddScoped<ITarefaRepositorio, TarefaRepositorio>(); 
builder.Services.AddScoped<ITarefaServico, TarefaServico>(); 
builder.Services.AddControllers(); 
builder.Services.AddEndpointsApiExplorer(); 
builder.Services.AddSwaggerGen(); 
var app = builder.Build(); 
// Configure the HTTP request pipeline. 
if (app.Environment.IsDevelopment()) 
{ 
    app.UseSwagger(); 
    app.UseSwaggerUI(); 
} 
app.UseHttpsRedirection(); 
app.UseAuthorization(); 
app.MapControllers(); 
app.Run(); 