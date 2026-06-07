# learning-roadmap.md

# BankingCredit - Roadmap de Aprendizado Direcionado

## 1. Objetivo do projeto

Construir uma API bancária em .NET 10 para gestão de propostas de crédito para pessoa jurídica, usando Clean Architecture, ASP.NET Core, Entity Framework Core, SQL Server em Docker, ASP.NET Core Identity, JWT, autorização por roles/policies, FluentValidation, Result Pattern, testes automatizados, Serilog, Seq e OpenTelemetry básico.

O objetivo principal não é criar um sistema bancário completo, mas preparar tecnicamente para um processo seletivo de Desenvolvedor C# Pleno com cobrança também de temas Sênior e Master.

## 2. Estratégia de aprendizado

A abordagem será orientada por especificação:

1. Entender o conceito.
2. Ler a especificação.
3. Gerar ou revisar a implementação com apoio de IA/Codex.
4. Estudar os pontos críticos do código gerado.
5. Fazer perguntas de entrevista sobre a decisão tomada.
6. Registrar trade-offs em design-decisions.md.

Como há pouco tempo, o foco será:
- codificar com apoio do Codex;
- aprender pelos artefatos;
- revisar criticamente o código gerado;
- conseguir explicar decisões em prova, entrevista ou vídeo.

## 3. Níveis de cobrança

### 3.1 Pleno

Você precisa dominar:
- C# moderno básico/intermediário;
- orientação a objetos;
- classes, records, enums, interfaces;
- async/await;
- ASP.NET Core Controllers;
- DTOs;
- validação;
- Entity Framework Core;
- migrations;
- CRUD;
- tratamento de erros;
- testes unitários básicos;
- Git, CLI e execução local.

No projeto, isso aparece em:
- entidades `Empresa` e `PropostaCredito`;
- controllers de autenticação, empresas e propostas;
- requests/responses;
- validators;
- repositórios;
- EF Core;
- testes unitários e integração.

### 3.2 Sênior

Você precisa saber explicar:
- Clean Architecture;
- separação entre Domain, Application, Infrastructure e Api;
- autenticação versus autorização;
- JWT, claims, roles e policies;
- Result Pattern versus exceptions;
- transações;
- paginação;
- logs estruturados;
- testes de integração;
- injeção de dependência;
- configuração por ambiente;
- trade-offs de persistência.

No projeto, isso aparece em:
- use cases explícitos;
- repositórios específicos;
- policy de aprovação;
- regra de alçada no caso de uso;
- histórico de status;
- Serilog + CorrelationId;
- WebApplicationFactory.

### 3.3 Master

Você não precisa implementar tudo, mas precisa saber discutir:
- microserviços versus monólito modular;
- versionamento de APIs;
- contratos;
- RBAC versus ABAC;
- OAuth2/OIDC e Identity Provider externo;
- refresh token;
- rotação e revogação de tokens;
- observabilidade com logs, métricas e traces;
- OpenTelemetry Collector;
- Prometheus, Grafana, Jaeger, Application Insights, ELK/Seq;
- testes de contrato;
- Testcontainers;
- governança de dados;
- auditoria;
- segregação de função;
- idempotência;
- consistência transacional;
- outbox pattern;
- mensageria;
- incidentes e análise de causa raiz.

No projeto, esses assuntos entram como reflexão arquitetural registrada em `design-decisions.md`.

## 4. Mapa de estudo por bloco

## Bloco 1 - Fundamentos C#/.NET

Estudar junto com o projeto:
- classes e encapsulamento;
- construtores privados;
- métodos de fábrica;
- enums;
- Value Objects;
- interfaces;
- async/await;
- CancellationToken;
- nullable reference types;
- decimal para valores monetários;
- DateTime versus DateOnly.

Aplicação prática:
- `Cnpj`;
- `Dinheiro`;
- `Empresa`;
- `PropostaCredito`;
- `HistoricoStatusProposta`.

Perguntas para treino:
- Por que usar `decimal` para dinheiro?
- Por que CNPJ pode ser um Value Object?
- Quando uma entidade deve proteger seu próprio estado?
- Qual a diferença entre validação de entrada e invariante de domínio?

## Bloco 2 - APIs REST com ASP.NET Core

Estudar:
- Controllers;
- rotas REST;
- status codes;
- requests/responses;
- Swagger/OpenAPI;
- versionamento `/api/v1`;
- filtros;
- middleware;
- autenticação com JWT;
- `[Authorize]`.

Aplicação prática:
- `AuthController`;
- `EmpresasController`;
- `PropostasCreditoController`;
- endpoints técnicos com Minimal APIs, como `/health`.

Perguntas para treino:
- Quando retornar 400, 401, 403, 404, 409 e 500?
- Por que não expor entidades diretamente na API?
- Qual a diferença entre Controller e Use Case?
- Quando Minimal APIs são melhores que Controllers?

## Bloco 3 - Persistência com EF Core

Estudar:
- DbContext;
- DbSet;
- migrations;
- Fluent API;
- relacionamentos;
- owned types ou value converters;
- índices;
- constraints;
- transações;
- tracking versus no tracking;
- paginação.

Aplicação prática:
- SQL Server via Docker;
- `BankingCreditDbContext`;
- Identity tables;
- mapeamentos de Empresa, PropostaCredito e HistoricoStatusProposta;
- repositórios EF Core.

Perguntas para treino:
- EF Core já é Repository e Unit of Work?
- Por que ainda usar repositórios na Application?
- O que é problema N+1?
- Quando usar `AsNoTracking`?
- Como modelar Value Objects no EF Core?

## Bloco 4 - Testes automatizados

Estudar:
- xUnit;
- FluentAssertions;
- NSubstitute;
- testes de domínio;
- testes de use cases;
- WebApplicationFactory;
- mocks versus fakes;
- teste unitário versus integração.

Aplicação prática:
- testar transições de status;
- testar recomendação de crédito;
- testar aprovação por alçada;
- testar autorização dos endpoints principais.

Perguntas para treino:
- O que deve ser testado sem mock?
- Quando usar mock?
- Por que teste com EF InMemory pode mascarar problemas?
- Quando usar Testcontainers?

## Bloco 5 - Segurança

Estudar:
- ASP.NET Core Identity;
- UserManager;
- SignInManager;
- RoleManager;
- hashing de senha;
- JWT;
- claims;
- roles;
- policies;
- autenticação versus autorização;
- RBAC;
- proteção de dados sensíveis nos logs.

Aplicação prática:
- registrar representante;
- seedar usuários internos;
- login;
- gerar JWT;
- proteger endpoints;
- aplicar policy `PodeAprovarPropostaCredito`.

Perguntas para treino:
- Por que não permitir cadastro público de gerente?
- O que são claims?
- Qual a diferença entre role e policy?
- Por que refresh token ficou fora da V1?
- Em produção, por que usar Entra ID/Keycloak/Identity Provider?

## Bloco 6 - Observabilidade

Estudar:
- logs estruturados;
- Serilog;
- Seq;
- CorrelationId;
- OpenTelemetry;
- traces;
- métricas;
- logs;
- cuidado com dados sensíveis.

Aplicação prática:
- configurar Serilog;
- enviar logs para console e Seq;
- adicionar CorrelationId;
- logar eventos de negócio;
- configurar OpenTelemetry básico.

Perguntas para treino:
- Qual a diferença entre log, métrica e trace?
- Por que usar CorrelationId?
- O que não deve ser logado?
- O que muda em ambiente distribuído?

## 5. Ordem sugerida de aprendizado com pouco tempo

1. Entender o fluxo funcional completo no `feature-spec.md`.
2. Entender as decisões no `design-decisions.md`.
3. Subir o esqueleto da solução.
4. Implementar domínio e Value Objects.
5. Implementar banco e migrations.
6. Implementar Identity + JWT.
7. Implementar casos de uso principais.
8. Implementar controllers.
9. Implementar autorização.
10. Implementar logs/observabilidade.
11. Implementar testes essenciais.
12. Fazer revisão final com perguntas de entrevista.

## 6. Critério de sucesso

Ao final, você deve conseguir responder com segurança:

- Por que Clean Architecture?
- Por que não microserviços?
- Por que Controllers?
- Por que Identity + JWT?
- Por que roles e policies?
- Por que Result Pattern?
- Por que histórico de status?
- Por que Serilog + OpenTelemetry?
- Por que SQL Server em Docker?
- Como a regra de alçada funciona?
- Como garantir que um usuário só veja dados permitidos?
- Como testar domínio, Application e API?
