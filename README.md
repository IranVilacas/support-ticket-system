# Sistema de Chamados de Suporte de TI

Aplicação full stack para abertura, atendimento e acompanhamento de chamados de suporte de TI, construída com **ASP.NET Core (.NET 8)**, **Entity Framework Core**, **React + Vite + TypeScript** e autenticação **JWT**.

Projeto de portfólio de **Iran Vilacas** — Analista de Desenvolvimento Jr. | Sistemas de Informação. A ideia nasceu da experiência com sustentação e integrações de sistemas no varejo: registrar o problema, priorizar, acompanhar o atendimento e deixar histórico do que foi feito.

## Funcionalidades

- Login com JWT e senha armazenada com hash PBKDF2 (salt por usuário)
- CRUD completo de chamados: título, descrição, solicitante, categoria, prioridade, status e responsável
- Regras de transição de status (ex.: chamado fechado só volta via reabertura)
- Comentários/atualizações em cada chamado, com autor e data
- Filtros por status, prioridade e busca textual
- Dashboard com contadores por status e prioridade
- Validação com mensagens em português e erros padronizados em JSON
- Swagger/OpenAPI em ambiente de desenvolvimento
- Dados de exemplo semeados na primeira execução

## Tecnologias

| Camada | Tecnologias |
| --- | --- |
| Backend | C#, ASP.NET Core Web API (.NET 8), EF Core, JWT Bearer, Swagger |
| Banco de dados | SQLite (desenvolvimento) ou PostgreSQL via `DATABASE_URL` |
| Frontend | React 18, Vite, TypeScript, CSS puro responsivo |
| Testes | xUnit (backend) e Vitest (frontend) |
| Infra | Docker, Docker Compose, GitHub Actions |

## Como rodar

### Opção 1 — Docker Compose (recomendado)

Sobe PostgreSQL, API e frontend de uma vez:

```bash
docker compose up --build
```

- Frontend: http://localhost:5173
- API: http://localhost:5080/api/health

### Opção 2 — Local, sem Docker

Pré-requisitos: **.NET SDK 8** e **Node.js 20+**.

```bash
# Terminal 1 — backend (SQLite local, criado automaticamente)
cd backend
dotnet run --project SupportTicket.Api --urls http://localhost:5080

# Terminal 2 — frontend (proxy /api -> localhost:5080)
cd frontend
npm install
npm run dev
```

Frontend em http://localhost:5173 e Swagger em http://localhost:5080/swagger.

### Usuário demo (somente desenvolvimento)

| E-mail | Senha |
| --- | --- |
| `admin@demo.local` | `Demo@123` |

> Esse usuário é semeado apenas para demonstração local. Não use em produção.

### Variáveis de ambiente

| Variável | Descrição |
| --- | --- |
| `DATABASE_URL` | Se definida, usa PostgreSQL (aceita URI `postgres://...` ou connection string). Sem ela, usa SQLite local. |
| `JWT_KEY` | Chave de assinatura do JWT. Obrigatória fora do ambiente local; há um fallback apenas para desenvolvimento. |

## Testes

```bash
# Backend (xUnit)
dotnet test backend/SupportTicket.sln

# Frontend (Vitest + build de produção)
cd frontend
npm test
npm run build
```

## Endpoints principais

| Método | Rota | Descrição |
| --- | --- | --- |
| `GET` | `/api/health` | Verifica se a API está no ar |
| `POST` | `/api/auth/login` | Login e emissão do token JWT |
| `GET` | `/api/dashboard` | Contadores por status e prioridade |
| `GET` | `/api/tickets` | Lista chamados. Filtros: `?status=`, `?priority=`, `?search=` |
| `GET` | `/api/tickets/{id}` | Detalhe do chamado com comentários |
| `POST` | `/api/tickets` | Cria um chamado |
| `PUT` | `/api/tickets/{id}` | Atualiza um chamado |
| `PATCH` | `/api/tickets/{id}/status` | Muda o status (com regras de transição) |
| `DELETE` | `/api/tickets/{id}` | Remove um chamado |
| `POST` | `/api/tickets/{id}/comments` | Adiciona comentário/atualização |

Exemplo:

```bash
TOKEN=$(curl -s -X POST http://localhost:5080/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@demo.local","password":"Demo@123"}' | jq -r .token)

curl -X POST http://localhost:5080/api/tickets \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"title":"Impressora não imprime","description":"Impressora do financeiro parou de responder.","requester":"Financeiro","category":"Impressora","priority":"Alta","assignee":null}'
```

## Arquitetura

```
backend/
  SupportTicket.Api/
    Controllers/   # Auth, Tickets, Dashboard, Health
    Services/      # Regras de negócio (chamados, status, autenticação, hash)
    Data/          # DbContext (EF Core) e seed de demonstração
    Models/        # User, Ticket, TicketComment e enums
    Dtos/          # Contratos de entrada/saída com validação em pt-BR
  SupportTicket.Tests/  # Testes xUnit das regras e do fluxo de serviço
frontend/
  src/
    pages/         # Login e tela principal de chamados
    components/    # Dashboard, formulário e detalhe do chamado
    services/      # Cliente HTTP da API (fetch + JWT)
    types.ts       # Tipos compartilhados e rótulos em pt-BR
```

Decisões técnicas:

- **Regras no serviço, não no controller:** transições de status, filtros e dashboard ficam em `TicketService`, testáveis sem subir o servidor.
- **Enums como texto** no JSON e no banco: leitura fácil e sem quebra se a ordem dos valores mudar.
- **SQLite por padrão, PostgreSQL por variável:** roda com zero configuração local e sobe para um banco real no Docker/produção sem mudar código.
- **Erros padronizados:** toda falha retorna `{ message }` (e `errors` por campo na validação), sempre em português.
- **Sem dependências desnecessárias no frontend:** React + fetch, sem biblioteca de UI ou roteador; o estado da tela é controlado localmente.

## Próximos passos

- Cadastro de usuários e perfis (solicitante, técnico, administrador) com autorização por papel
- Migrations do EF Core no lugar de `EnsureCreated`
- Anexos nos chamados e notificações por e-mail
- Paginação e ordenação configurável na listagem
- Testes de integração da API com `WebApplicationFactory`

## Licença

MIT

---
<!-- marca-iran-vilacas -->
### ✦ Marca do autor

<p align="center"><img src="https://raw.githubusercontent.com/IranVilacas/IranVilacas/main/assets/marca-iran.jpg" alt="Marca de Iran Vilacas" width="420"></p>

**Iran Vilacas** — Analista de Desenvolvimento Jr. | Sistemas de Informação  
[GitHub](https://github.com/IranVilacas) · [LinkedIn](https://www.linkedin.com/in/iran-vilacas-0ba99320a/) · Rio das Ostras/RJ, Brasil

> Construído com curiosidade, código e persistência. — **Iran Vilacas**
