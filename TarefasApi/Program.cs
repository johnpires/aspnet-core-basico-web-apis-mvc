using System.Reflection;
using Microsoft.OpenApi.Models;
using TarefasApi.Middleware;
using TarefasApi.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Serviços ───────────────────────────────────────────────────────────────

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TarefasApi",
        Version = "v1",
        Description = """
            API REST para gerenciamento de tarefas pessoais.

            **Projeto Final** do curso [ASP.NET Core Básico: Web APIs e MVC](https://destinodev.com).

            ## Status das Tarefas
            - `0` Pendente
            - `1` EmAndamento
            - `2` Concluida
            - `3` Cancelada
            """,
        Contact = new OpenApiContact
        {
            Name = "DestinoDev",
            Url = new Uri("https://destinodev.com")
        },
        License = new OpenApiLicense
        {
            Name = "MIT",
            Url = new Uri("https://opensource.org/licenses/MIT")
        }
    });

    // Inclui XML comments no Swagger
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

// CORS — ajuste as origens conforme necessário
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// Registra o serviço como Singleton para manter dados em memória
builder.Services.AddSingleton<ITarefaService, TarefaService>();

// ── Build ──────────────────────────────────────────────────────────────────

var app = builder.Build();

// ── Pipeline HTTP ──────────────────────────────────────────────────────────

// Middleware de tratamento de erros deve ser o PRIMEIRO
app.UseMiddleware<ErrorHandlingMiddleware>();

// Swagger disponível em todos os ambientes (remova em produção se necessário)
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "TarefasApi v1");
    options.RoutePrefix = string.Empty; // Swagger acessível na raiz: http://localhost:5000
    options.DocumentTitle = "TarefasApi — Documentação";
    options.DefaultModelsExpandDepth(-1); // Oculta schemas por padrão
});

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

// Health check simples
app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    servico = "TarefasApi",
    versao = "1.0.0",
    timestamp = DateTime.UtcNow
})).WithTags("Sistema");

app.Run();
