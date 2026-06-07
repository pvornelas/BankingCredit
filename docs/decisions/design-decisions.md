# design-decisions.md

# BankingCredit - Decisões Arquiteturais

## DD-001 - Usar Clean Architecture

### Decisão

A solução usará Clean Architecture com os projetos:

```text
BankingCredit.Api
BankingCredit.Application
BankingCredit.Domain
BankingCredit.Infrastructure
BankingCredit.Tests
```

O arquivo de solution será `BankingCredit.slnx`, formato gerado pelo SDK .NET 10. Não será criada ou mantida uma `BankingCredit.sln` tradicional nesta fase. Comandos `dotnet sln` devem informar `BankingCredit.slnx` explicitamente.

### Motivo

A separação ajuda a isolar regras de negócio, casos de uso, infraestrutura e entrada HTTP. Isso melhora testabilidade, manutenção e clareza arquitetural.

### Alternativas consideradas

- API simples com controllers e services.
- Arquitetura em camadas tradicional.
- Vertical Slice Architecture.
- Microserviços.

### Trade-off

Clean Architecture adiciona estrutura e algum boilerplate. Para projetos muito pequenos, pode ser excesso. Neste projeto, faz sentido por ser um estudo voltado a processo seletivo e arquitetura corporativa.

### Reflexão Sênior/Master

Clean Architecture não garante bom design por si só. O principal é proteger dependências, manter regras de negócio fora da infraestrutura e evitar que a arquitetura vire burocracia.

## DD-002 - Não usar microserviços na V1

### Decisão

A V1 será um monólito Clean Architecture, com algumas decisões compatíveis com monólito modular.

### Motivo

Microserviços adicionariam complexidade operacional, comunicação distribuída, observabilidade distribuída, deploy independente, versionamento entre serviços e consistência eventual.

### Reflexão Sênior/Master

Microserviços fazem sentido quando há necessidade real de escala organizacional, deploy independente, isolamento de domínio, autonomia de times ou requisitos diferentes de escalabilidade. Para este estudo, o custo seria maior que o benefício.

## DD-003 - Domínio em português e convenções técnicas em inglês

### Decisão

Entidades, value objects, enums, regras de negócio, mensagens de erro e mensagens de validação serão nomeados ou escritos em português. Mensagens internas de exception também devem usar português.

Termos técnicos e convenções amplamente reconhecidas no ecossistema C#/.NET podem permanecer em inglês quando fizer sentido.

Exemplos:

- `Empresa`
- `PropostaCredito`
- `StatusPropostaCredito`
- `Result`
- `Result<T>`
- `Error`
- `Code`
- `Message`
- `Value`
- `Errors`
- `IsSuccess`
- `IsFailure`
- `Common`
- `Tests`
- `Program`
- `appsettings`
- `Controller`
- `Repository`
- `DbContext`
- `Middleware`
- `JWT`

### Motivo

O domínio é bancário brasileiro e a linguagem de negócio fica mais clara em português. Ao mesmo tempo, frameworks, padrões técnicos e APIs técnicas simples podem ser mais reconhecíveis em inglês.

### Reflexão Sênior/Master

O mais importante é consistência. Misturar idiomas sem critério prejudica legibilidade.

## DD-004 - Pessoa jurídica como cliente da V1

### Decisão

A V1 será focada em pessoa jurídica.

### Motivo

Pessoa jurídica combina melhor com fluxo de aprovação por usuários internos, alçada e auditoria. O domínio é mais rico que pessoa física, mas ainda simples o suficiente para o objetivo do projeto.

## DD-005 - Um representante por empresa na V1

### Decisão

Cada representante gerencia uma única empresa e cada empresa possui um representante principal.

### Motivo

Reduz complexidade de autorização, convites, poderes, procuração e múltiplos vínculos.

### Evolução futura

- múltiplos representantes por empresa;
- representante vinculado a várias empresas;
- papéis por empresa;
- convite de usuários;
- aprovação de vínculo;
- delegação de poderes.

## DD-006 - SQL Server em Docker

### Decisão

A aplicação usará SQL Server executando via Docker.

### Motivo

A escolha aproxima o projeto de ambientes corporativos .NET e evita dependência de instalação manual local.

### Reflexão Sênior/Master

Em produção, seria necessário considerar backup, alta disponibilidade, segurança, tuning, monitoramento, plano de migração e governança de schema.

## DD-007 - EF Core na Infrastructure

### Decisão

Entity Framework Core ficará encapsulado no projeto `Infrastructure`.

### Motivo

O domínio e a aplicação não devem depender diretamente de tecnologia de persistência.

### Trade-off

EF Core já implementa padrões Repository e Unit of Work em algum grau. Mesmo assim, neste projeto, usaremos repositórios específicos para deixar a Clean Architecture mais didática e testável.

## DD-008 - Repositórios específicos por agregado

### Decisão

Usar interfaces como:

- `IEmpresaRepository`
- `IPropostaCreditoRepository`

Evitar `IRepository<T>` genérico.

### Motivo

Repositórios específicos expressam melhor as operações do domínio e evitam abstrações fracas.

### Reflexão Sênior/Master

Em alguns projetos, uma interface de `IApplicationDbContext` pode ser mais pragmática. A escolha depende do time, complexidade do domínio e necessidade de isolamento.

## DD-009 - Use cases explícitos e CQRS leve sem MediatR

### Decisão

A camada Application terá casos de uso explícitos, como:

- `CriarEmpresaUseCase`
- `CriarPropostaCreditoUseCase`
- `AprovarPropostaCreditoUseCase`
- `ListarPropostasCreditoQuery`

Não usar MediatR na V1.

### Motivo

A separação por use case evita services genéricos grandes e deixa o fluxo mais claro. MediatR pode ser útil, mas não é necessário para a V1.

### Reflexão Sênior/Master

MediatR não é arquitetura. Ele é uma ferramenta de mediação. O valor principal está em separar comandos, queries, validação, regras e persistência.

## DD-010 - FluentValidation

### Decisão

Usar FluentValidation para validação de requests na Application.

### Motivo

Evita acoplar DTOs com DataAnnotations e permite validações mais expressivas.

### Regra

- Validação de entrada fica em validators.
- Invariantes ficam no domínio.
- Regras contextuais ficam nos use cases.

## DD-011 - Result Pattern para erros esperados

### Decisão

Use cases retornarão `Result` ou `Result<T>` para erros esperados.

`Result`, `Result<T>` e `Error` ficam no projeto `BankingCredit.Domain`, no namespace `BankingCredit.Domain.Common.Results`.

O projeto `Application` usa esses tipos a partir de `Domain` e não mantém uma cópia própria.

Factories de Value Objects de domínio podem retornar `Result<T>`, por exemplo `Cnpj.Criar(...)` retornando `Result<Cnpj>` e `Dinheiro.Criar(...)` retornando `Result<Dinheiro>`.

### Motivo

Evita usar exceptions como fluxo normal da aplicação e melhora testabilidade.

Value Objects de domínio, como `Cnpj` e `Dinheiro`, terão métodos de criação validados retornando `Result<T>`. Por isso, o Result Pattern precisa estar no `Domain`; o `Domain` não pode depender de `Application`.

Não será criado um projeto `SharedKernel` nesta fase para manter a solução simples e alinhada ao objetivo de aprendizado incremental.

### Exemplos de erro esperado

- proposta não encontrada;
- empresa não encontrada;
- status inválido;
- alçada insuficiente;
- CNPJ duplicado.

### Exceptions

Exceptions ficam reservadas para falhas inesperadas. O middleware global captura e padroniza a resposta.

## DD-012 - ASP.NET Core Identity + JWT

### Decisão

Usar ASP.NET Core Identity para usuários, senhas e roles. O login retornará access token JWT.

### Motivo

Permite praticar autenticação real, hashing de senha, roles, claims, `[Authorize]` e policies.

### Usuários externos

Representantes de empresa podem se cadastrar pela API.

### Usuários internos

Analista, gerente e administrador serão criados por seed.

### Reflexão Sênior/Master

Em ambiente corporativo real, pode ser mais adequado integrar com um Identity Provider externo, como Entra ID, Keycloak ou solução institucional.

## DD-013 - Não implementar refresh token na V1

### Decisão

A V1 terá apenas access token JWT.

### Motivo

Refresh token adiciona complexidade de armazenamento, rotação, revogação, expiração e segurança.

### Reflexão Sênior/Master

Em produção, refresh token pode ser necessário, especialmente para SPAs, mobile e sessões longas. Deve haver rotação, revogação e detecção de reutilização.

## DD-014 - Roles + Policies + validação contextual

### Decisão

Usar roles para restrições simples e policies para operações sensíveis. Regras contextuais ficam nos use cases.

### Exemplo

A policy `PodeAprovarPropostaCredito` permite que analistas e gerentes tentem aprovar. O use case verifica se aquele usuário pode aprovar aquela proposta específica.

### Motivo

A regra de alçada depende de valor, status e perfil. Isso não deve ficar apenas em atributos no controller.

## DD-015 - Regra de alçada fixa na V1

### Decisão

- Analista aprova até R$ 50.000.
- Acima de R$ 50.000 exige gerente.

### Motivo

Regra simples, testável e fácil de explicar.

### Evolução futura

- alçada por tabela;
- alçada por unidade;
- alçada por cargo;
- alçada por segmento;
- motor de regras;
- score + risco + valor;
- aprovação em múltiplos níveis.

## DD-016 - Remover status Enviada

### Decisão

Não usar o status `Enviada`. O fluxo irá de `Rascunho` para `EmAnalise`.

### Motivo

`Enviada` e `EmAnalise` seriam estados muito próximos na V1. Remover reduz ruído.

### Reflexão Sênior/Master

Status deve representar diferença real de responsabilidade, permissão, SLA ou comportamento.

## DD-017 - Encaminhamento explícito para gerente

### Decisão

Criar endpoint/caso de uso específico para encaminhar proposta ao gerente.

```text
POST /api/v1/propostas-credito/{id}/encaminhar-para-gerente
```

### Motivo

A transição é uma decisão de negócio relevante e deve gerar auditoria.

## DD-018 - Histórico de status

### Decisão

Criar tabela para histórico de mudança de status.

### Motivo

Sistemas bancários precisam de rastreabilidade. Guardar apenas o status atual é insuficiente para auditoria.

### Alternativas

- apenas campos de última alteração;
- trilha de eventos ampla;
- event sourcing.

### Reflexão Sênior/Master

Event sourcing é poderoso, mas adiciona complexidade de modelagem, consultas, versionamento de eventos e operação.

## DD-019 - Recomendação automática sem decisão automática

### Decisão

A V1 terá recomendação de crédito simples: Favoravel, Atencao ou Desfavoravel.

### Motivo

Permite treinar regra de domínio sem transformar o sistema em motor de crédito.

### Reflexão Sênior/Master

Decisão automatizada de crédito exigiria governança, explicabilidade, validação, auditoria, monitoramento e controle de risco.

## DD-020 - Dados da empresa copiados no envio para análise

### Decisão

Faturamento e score serão copiados da empresa para a proposta quando ela sair de `Rascunho` e entrar em `EmAnalise`.

### Motivo

Esse é o momento relevante para análise. A proposta deve guardar a fotografia usada na decisão.

## DD-021 - Controllers como padrão

### Decisão

Endpoints de negócio usarão Controllers. Minimal APIs poderão ser usadas apenas para endpoints técnicos simples, como health checks.

### Motivo

Controllers são claros para APIs corporativas com autenticação, autorização, versionamento, Swagger, filtros e contratos.

### Reflexão Sênior/Master

Minimal APIs são excelentes para endpoints simples, serviços pequenos ou rotas técnicas. A escolha deve considerar clareza e manutenção.

## DD-022 - Swagger/OpenAPI com /api/v1

### Decisão

Usar Swagger/OpenAPI e versionamento por rota `/api/v1`.

### Motivo

Facilita documentação, teste manual e evolução de contrato.

### Reflexão Sênior/Master

Versionamento cedo demais pode ser desnecessário, mas em APIs corporativas integradas pode evitar quebra de consumidores.

## DD-023 - Serilog + Seq + OpenTelemetry básico

### Decisão

Implementar:

- Serilog;
- logs estruturados;
- Seq via Docker;
- CorrelationId;
- OpenTelemetry básico.

### Motivo

Observabilidade é tema relevante para Sênior/Master e vale praticar no projeto.

### Escopo

- Seq para logs estruturados.
- OpenTelemetry básico para traces/métricas.
- Sem Jaeger, Prometheus, Grafana ou Collector na V1.

### Segurança

Não logar senha, token JWT, CNPJ completo ou payload sensível.

## DD-024 - Testes com xUnit, FluentAssertions, NSubstitute e WebApplicationFactory

### Decisão

Usar:

- xUnit;
- FluentAssertions;
- NSubstitute;
- WebApplicationFactory.

### Motivo

Cobre testes unitários e integração sem complexidade excessiva.

### Fora da V1

- SQL Server em container para testes;
- Testcontainers;
- testes de contrato;
- testes end-to-end completos.

## DD-025 - Paginação com page/pageSize, filtros e ordenação básica

### Decisão

A listagem usará paginação offset simples com filtros básicos.

### Motivo

Suficiente para APIs corporativas comuns e fácil de implementar.

### Reflexão Sênior/Master

Keyset pagination pode ser melhor para alto volume, mas reduz flexibilidade de navegação por página.

## DD-026 - Decisão futura sobre DbContext e Identity

### Decisão pendente

Antes da Fase 3, confirmar se a solução usará um único `DbContext` herdando de `IdentityDbContext` ou se manterá contextos separados para domínio e Identity.

### Motivo

A Tarefa 3.1 deve focar nos mapeamentos do domínio, enquanto a Tarefa 3.2 deve focar em Identity, `ApplicationUser`, roles e seed. Registrar essa decisão antes da implementação evita misturar persistência de domínio, autenticação e autorização em uma tarefa grande demais.

### Diretriz temporária

Até essa decisão ser confirmada, não antecipar a implementação completa de Identity na tarefa de DbContext do domínio.
