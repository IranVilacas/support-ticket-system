# Guia de entrevista — Sistema de Chamados de Suporte de TI

## Como explicar o projeto em 60 segundos

"Eu construí um sistema de chamados de suporte de TI full stack, com backend em ASP.NET Core e frontend em React com TypeScript. O técnico faz login com JWT, vê um dashboard com contadores por status e prioridade, abre e atende chamados com categoria, prioridade e responsável, e registra comentários de atualização. O backend usa Entity Framework Core com SQLite para desenvolvimento e PostgreSQL via variável de ambiente, tem regras de transição de status — por exemplo, um chamado fechado só pode ser reaberto, não volta direto para atendimento — e testes automatizados no backend e no frontend, com CI no GitHub Actions e Docker Compose para subir tudo com um comando."

## Perguntas prováveis

1. **Como funciona a autenticação?**
   Login valida e-mail e senha (hash PBKDF2 com salt, nunca senha em texto puro) e emite um JWT assinado, válido por 8 horas. O frontend guarda o token e manda no cabeçalho `Authorization: Bearer`. Endpoints de chamados e dashboard exigem o token; sem ele, a API responde 401.

2. **Por que SQLite e PostgreSQL?**
   SQLite deixa o projeto rodar com zero configuração para quem clona o repositório. Se a variável `DATABASE_URL` estiver definida, o EF Core troca para PostgreSQL sem mudar o código — é o que o Docker Compose usa.

3. **Onde ficam as regras de negócio?**
   No `TicketService`, separado dos controllers. É lá que estão as transições de status permitidas, os filtros e os contadores do dashboard. Isso permite testar as regras com xUnit sem precisar subir o servidor HTTP.

4. **Como você trata erros e validação?**
   DTOs com DataAnnotations e mensagens em português. Um middleware padroniza os erros em JSON: 400 para validação (com erro por campo), 404 para chamado inexistente, 422 para transição de status inválida e 401 para login inválido ou token ausente.

5. **O que você faria diferente numa versão 2?**
   Migrations do EF Core em vez de `EnsureCreated`, cadastro de usuários com perfis e autorização por papel, paginação na listagem, anexos e testes de integração com `WebApplicationFactory`.

## O que não exagerar

- O usuário demo e os chamados de exemplo são dados de demonstração, não de uma empresa real.
- Não há cadastro de usuários nem perfis de acesso ainda — só login de usuário semeado.
- O projeto é de portfólio/estudo; em produção faltariam migrations, HTTPS, segredos fora do código e observabilidade.
