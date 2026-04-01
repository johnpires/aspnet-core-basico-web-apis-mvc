# TarefasApi — Projeto Final do Curso ASP.NET Core Básico

API REST completa para gerenciamento de tarefas, desenvolvida como projeto final do curso **ASP.NET Core Básico: Web APIs e MVC** da plataforma [DestinoDev](https://destinodev.com).

## Sobre o Projeto

A **TarefasApi** demonstra os conceitos fundamentais do ASP.NET Core na prática:

- ✅ CRUD completo via API REST
- ✅ Paginação e filtros nos resultados
- ✅ Validação de dados com Data Annotations
- ✅ Tratamento global de erros padronizado
- ✅ Documentação interativa com Swagger UI
- ✅ Injeção de Dependências
- ✅ Middleware customizado
- ✅ Health check endpoint

## Tecnologias

- **ASP.NET Core 8** — framework web
- **C# 12** — linguagem de programação
- **Swashbuckle 6** — documentação Swagger/OpenAPI
- **Data Annotations** — validação de dados

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- IDE: Visual Studio 2022, VS Code com C# Dev Kit, ou Rider

## Como Executar

```bash
# Clone o repositório
git clone https://github.com/seu-usuario/tarefas-api
cd tarefas-api/TarefasApi

# Restore e executar
dotnet restore
dotnet run

# A aplicação inicia em:
# http://localhost:5000  → Swagger UI (documentação interativa)
# https://localhost:5001 → HTTPS
```

## Endpoints da API

| Método | Rota | Descrição |
|--------|------|-----------|
| `GET` | `/api/tarefas` | Lista tarefas com paginação e filtros |
| `GET` | `/api/tarefas/{id}` | Busca tarefa por ID |
| `POST` | `/api/tarefas` | Cria nova tarefa |
| `PATCH` | `/api/tarefas/{id}` | Atualiza campos da tarefa |
| `PATCH` | `/api/tarefas/{id}/status` | Altera o status da tarefa |
| `DELETE` | `/api/tarefas/{id}` | Remove a tarefa |
| `GET` | `/health` | Status da API |

## Exemplos de Uso

```bash
# Criar uma tarefa
curl -X POST http://localhost:5000/api/tarefas \
  -H "Content-Type: application/json" \
  -d '{"titulo": "Estudar ASP.NET Core", "prioridade": 5}'

# Listar tarefas (página 1, 10 por página)
curl http://localhost:5000/api/tarefas

# Filtrar por status (0=Pendente, 1=EmAndamento, 2=Concluida, 3=Cancelada)
curl "http://localhost:5000/api/tarefas?status=0&busca=ASP&pagina=1"

# Marcar como concluída
curl -X PATCH http://localhost:5000/api/tarefas/1/status \
  -H "Content-Type: application/json" \
  -d '{"novoStatus": 2}'

# Deletar
curl -X DELETE http://localhost:5000/api/tarefas/1
```

## Estrutura do Projeto

```
TarefasApi/
├── Controllers/
│   └── TarefasController.cs       # Endpoints REST
├── DTOs/
│   ├── CriarTarefaDto.cs          # Payload de criação
│   ├── AtualizarTarefaDto.cs      # Payload de atualização parcial
│   ├── AlterarStatusDto.cs        # Payload de status
│   ├── TarefaResponseDto.cs       # Resposta da API
│   └── PagedResultDto.cs          # Paginação
├── Models/
│   ├── Tarefa.cs                  # Entidade de domínio
│   └── StatusTarefa.cs            # Enum de status
├── Services/
│   ├── ITarefaService.cs          # Interface do serviço
│   └── TarefaService.cs           # Implementação (in-memory)
├── Middleware/
│   └── ErrorHandlingMiddleware.cs # Tratamento global de erros
├── Exceptions/
│   ├── NotFoundException.cs       # Exceção 404
│   └── BusinessException.cs       # Exceção de negócio
├── appsettings.json
├── appsettings.Development.json
├── Program.cs                     # Configuração da aplicação
└── TarefasApi.csproj
```

## Status das Tarefas

| Valor | Nome | Descrição |
|-------|------|-----------|
| `0` | Pendente | Tarefa criada mas não iniciada |
| `1` | EmAndamento | Tarefa em progresso |
| `2` | Concluida | Tarefa finalizada |
| `3` | Cancelada | Tarefa cancelada (não editável) |

## Próximos Passos

Após dominar este projeto, explore:

- 🗄️ **Entity Framework Core** — substitua o armazenamento in-memory por SQL Server ou PostgreSQL
- 🔐 **JWT Authentication** — adicione autenticação com Bearer tokens
- 🧪 **Testes de Integração** — use `WebApplicationFactory` para testar a API
- 🐳 **Docker** — containerize com o Dockerfile incluso
- ☁️ **Deploy** — publique no Azure App Service ou Render

## Licença

MIT — use livremente para estudos e projetos pessoais.

---

**Curso:** [ASP.NET Core Básico: Web APIs e MVC — DestinoDev](https://destinodev.com)
