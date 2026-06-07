# task-plan.md

# BankingCredit - Plano de Tarefas V1

## Orientação de uso

Este plano foi desenhado para desenvolvimento acelerado com apoio do Codex. Cada tarefa deve gerar código pequeno, revisável e coerente com os artefatos de especificação.

Regra prática:

- uma tarefa por vez;
- pedir ao Codex para explicar as decisões;
- revisar se o código respeitou `feature-spec.md` e `design-decisions.md`;
- evitar aceitar código que crie atalhos fora da arquitetura.

## Fase 0 - Preparação do repositório

### Tarefa 0.1 - Criar solução e projetos

Criar:

```text
BankingCredit.slnx
src/BankingCredit.Api
src/BankingCredit.Application
src/BankingCredit.Domain
src/BankingCredit.Infrastructure
tests/BankingCredit.Tests
```

Referências:

```text
Api -> Application, Infrastructure
Application -> Domain
Infrastructure -> Application, Domain
Tests -> Api, Application, Domain, Infrastructure
```

Critérios de aceite:

- solução compila;
- solution usa `BankingCredit.slnx`;
- comandos `dotnet sln` especificam `BankingCredit.slnx` explicitamente;
- projetos estão referenciados corretamente;
- nullable habilitado;
- implicit usings habilitado;
- estrutura de pastas criada.

### Tarefa 0.2 - Criar docker-compose

Criar docker-compose com:

- SQL Server;
- Seq.

Critérios de aceite:

- SQL Server sobe localmente;
- Seq sobe localmente;
- portas configuradas;
- volumes configurados;
- variáveis sensíveis não hardcoded de forma inadequada para produção.

## Fase 1 - Domínio

### Tarefa 1.1 - Criar enums de domínio

Criar:

- `PerfilUsuario`
- `StatusPropostaCredito`
- `RecomendacaoCredito`
- `FinalidadeCredito`

Critérios de aceite:

- nomes em português;
- valores explícitos;
- compila sem dependências externas.

### Tarefa 1.2 - Criar Result Pattern básico

Criar tipos de resultado no projeto `BankingCredit.Domain`:

- `Result`
- `Result<T>`
- `Error`, se fizer sentido.

Critérios de aceite:

- representar sucesso/falha;
- permitir mensagem/código de erro;
- evitar exceptions para erro esperado;
- usar namespace `BankingCredit.Domain.Common.Results`;
- permitir uso por Value Objects de domínio sem dependência de Application.

Observação:

O Result Pattern deve ficar em `Domain`, não em `Application`, porque Value Objects como `Cnpj` e `Dinheiro` terão métodos de criação validados retornando `Result<T>`. Não criar projeto `SharedKernel` nesta fase.

### Tarefa 1.3 - Criar Value Object Cnpj

Implementar:

- normalização;
- validação de tamanho;
- validação de dígitos verificadores;
- igualdade por valor.
- método `Cnpj.Criar(...)` retornando `Result<Cnpj>` de `BankingCredit.Domain.Common.Results`.

Critérios de aceite:

- aceita CNPJ válido;
- rejeita CNPJ inválido;
- armazena número normalizado;
- retorna `Result<Cnpj>` no método de criação;
- possui testes unitários.

### Tarefa 1.4 - Criar Value Object Dinheiro

Implementar:

- `decimal Valor`;
- criação validada;
- comparação básica;
- igualdade por valor.
- método `Dinheiro.Criar(...)` retornando `Result<Dinheiro>` de `BankingCredit.Domain.Common.Results`.

Critérios de aceite:

- rejeita valor negativo;
- permite valor zero quando fizer sentido;
- permite validação de maior que zero nos cenários necessários;
- retorna `Result<Dinheiro>` no método de criação;
- possui testes unitários.

### Tarefa 1.5 - Criar entidade Empresa

Implementar entidade com:

- Id;
- RazaoSocial;
- NomeFantasia;
- Cnpj;
- FaturamentoMensal;
- DataAbertura;
- ScoreCredito;
- RepresentanteUsuarioId;
- CriadoEm;
- AtualizadoEm.

Critérios de aceite:

- construtor/método de criação controlado;
- valida score;
- valida faturamento;
- usa `Cnpj` e `Dinheiro`.

### Tarefa 1.6 - Criar entidade PropostaCredito

Implementar:

- criação como `Rascunho`;
- recomendação inicial `NaoAvaliada`;
- envio para análise;
- aprovação;
- reprovação;
- cancelamento;
- encaminhamento para gerente.

Critérios de aceite:

- transições inválidas são bloqueadas;
- status é protegido;
- métodos de domínio expressam intenção;
- possui testes unitários para transições.

### Tarefa 1.7 - Criar HistoricoStatusProposta

Implementar entidade de histórico.

Critérios de aceite:

- registra status anterior;
- registra status novo;
- registra usuário;
- registra perfil;
- registra observação;
- registra data/hora.

## Fase 2 - Application

### Tarefa 2.1 - Criar abstrações de usuário autenticado e clock

Criar:

- `IUsuarioAtualService`
- `IDateTimeProvider` ou similar.

Critérios de aceite:

- Application não depende de HttpContext;
- use cases conseguem saber usuário/perfil atual por abstração;
- testes conseguem substituir essas dependências.

### Tarefa 2.2 - Criar interfaces de repositório

Criar:

- `IEmpresaRepository`
- `IPropostaCreditoRepository`
- `IUnitOfWork`

Critérios de aceite:

- métodos específicos;
- sem repositório genérico;
- assíncronos;
- usam CancellationToken.

### Tarefa 2.3 - Criar contratos de autenticação

Criar requests/responses:

- `RegistrarRepresentanteRequest`
- `LoginRequest`
- `AuthResponse`

Criar abstração:

- `IAuthService` ou use cases com interface para Identity.

Critérios de aceite:

- Application não depende diretamente de UserManager se isso acoplar demais;
- retorno usa Result Pattern.

### Tarefa 2.4 - Criar validators de autenticação

Usar FluentValidation para:

- registro;
- login.

Critérios de aceite:

- e-mail obrigatório/válido;
- senha obrigatória;
- nome obrigatório se existir.

### Tarefa 2.5 - Criar use cases de autenticação

Criar:

- `RegistrarRepresentanteUseCase`
- `LoginUseCase`

Critérios de aceite:

- registra apenas RepresentanteEmpresa;
- login retorna JWT;
- falhas retornam Result.

### Tarefa 2.6 - Criar requests/responses e validators de empresa

Criar:

- `CriarEmpresaRequest`
- `EmpresaResponse`
- `CriarEmpresaValidator`

Critérios de aceite:

- CNPJ obrigatório/válido;
- faturamento > 0;
- score entre 0 e 1000;
- razão social obrigatória.

### Tarefa 2.7 - Criar use cases de empresa

Criar:

- `CriarEmpresaUseCase`
- `ObterMinhaEmpresaUseCase`

Critérios de aceite:

- representante autenticado cria apenas uma empresa;
- não permite CNPJ duplicado;
- não permite criar empresa para outro usuário;
- usa Result Pattern.

### Tarefa 2.8 - Criar requests/responses e validators de proposta

Criar:

- `CriarPropostaCreditoRequest`
- `PropostaCreditoResponse`
- `ListarPropostasCreditoRequest`
- `PagedResult<T>`

Critérios de aceite:

- valor solicitado > 0;
- prazo > 0;
- finalidade válida;
- observação opcional com tamanho máximo.

### Tarefa 2.9 - Criar serviço de recomendação de crédito

Criar:

- `IRecomendacaoCreditoService`
- `RecomendacaoCreditoService`

Critérios de aceite:

- favorável, atenção e desfavorável conforme regra V1;
- testes unitários cobrindo limites.

### Tarefa 2.10 - Criar use case CriarPropostaCredito

Critérios de aceite:

- apenas representante;
- representante precisa ter empresa;
- proposta nasce em Rascunho;
- não copia faturamento/score ainda;
- retorna response.

### Tarefa 2.11 - Criar use case EnviarPropostaParaAnalise

Critérios de aceite:

- apenas representante da empresa;
- proposta precisa estar em Rascunho;
- copia faturamento/score da empresa;
- calcula recomendação;
- muda para EmAnalise;
- registra histórico.

### Tarefa 2.12 - Criar use case EncaminharPropostaParaGerente

Critérios de aceite:

- apenas analista;
- proposta precisa estar em EmAnalise;
- valor precisa ser > R$ 50.000;
- muda para PendenteAprovacaoGerente;
- registra histórico.

### Tarefa 2.13 - Criar use case AprovarPropostaCredito

Critérios de aceite:

- analista aprova até R$ 50.000 em EmAnalise;
- gerente aprova em PendenteAprovacaoGerente;
- bloqueia alçada insuficiente;
- registra histórico.

### Tarefa 2.14 - Criar use case ReprovarPropostaCredito

Critérios de aceite:

- analista reprova EmAnalise;
- gerente reprova PendenteAprovacaoGerente;
- registra histórico.

### Tarefa 2.15 - Criar use case CancelarPropostaCredito

Critérios de aceite:

- apenas representante da empresa;
- permite Rascunho e EmAnalise;
- bloqueia demais status;
- registra histórico.

### Tarefa 2.16 - Criar query ListarPropostasCredito

Critérios de aceite:

- representante vê propostas da própria empresa;
- analista vê EmAnalise;
- gerente vê PendenteAprovacaoGerente;
- paginação;
- filtros básicos;
- ordenação por data.

### Tarefa 2.17 - Criar query ObterPropostaCreditoPorId

Critérios de aceite:

- aplica visibilidade por perfil;
- retorna histórico ou resumo conforme decisão de response;
- bloqueia acesso indevido.

## Fase 3 - Infrastructure

### Tarefa 3.1 - Configurar DbContext e mapeamentos do domínio

Criar `BankingCreditDbContext` focado nas entidades de domínio:

- Empresa;
- PropostaCredito;
- HistoricoStatusProposta.

Critérios de aceite:

- mapeamentos via Fluent API;
- decimal com precisão;
- CNPJ persistido normalizado;
- relacionamentos configurados;
- não implementar Identity completa nesta tarefa.

Observação:

Antes da Fase 3, confirmar a decisão sobre usar um único `DbContext` herdando de `IdentityDbContext` ou separar o contexto de domínio do contexto de Identity.

### Tarefa 3.2 - Configurar Identity

Criar:

- ApplicationUser;
- roles;
- seed de usuários internos.

Critérios de aceite:

- configurar ASP.NET Core Identity;
- representante é criado por endpoint;
- analista, gerente e admin por seed;
- roles existem no banco.

### Tarefa 3.3 - Implementar geração de JWT

Critérios de aceite:

- token assinado;
- expiração configurada;
- claims básicas;
- roles no token;
- segredo via configuração.

### Tarefa 3.4 - Implementar repositórios EF Core

Implementar:

- `EmpresaRepository`
- `PropostaCreditoRepository`
- `UnitOfWork`

Critérios de aceite:

- assíncronos;
- CancellationToken;
- queries com `AsNoTracking` quando aplicável;
- não expor DbContext à Application.

### Tarefa 3.5 - Criar migrations

Critérios de aceite:

- migration inicial criada;
- banco sobe no SQL Server;
- tabelas de Identity e domínio criadas;
- aplicação executa migrations ou documentação mostra comando.

## Fase 4 - Api

### Tarefa 4.1 - Configurar Program.cs

Configurar:

- Program.cs mínimo;
- controllers;
- versionamento `/api/v1`;
- DI de Application e Infrastructure quando essas composições já existirem;
- authentication e authorization somente se já tiverem sido implementadas;
- health checks.

Critérios de aceite:

- API sobe;
- controllers são registrados;
- health endpoint responde;
- não antecipar Serilog, OpenTelemetry ou Swagger avançado nesta tarefa.

### Tarefa 4.2 - Criar middleware de tratamento global de exceptions

Critérios de aceite:

- captura exceptions inesperadas;
- retorna problema padronizado;
- loga erro com CorrelationId;
- não vaza stack trace em produção.

### Tarefa 4.3 - Criar CorrelationId middleware

Critérios de aceite:

- lê header `X-Correlation-Id` se existir;
- gera se não existir;
- adiciona na resposta;
- enriquece logs.

### Tarefa 4.4 - Criar AuthController

Endpoints:

```text
POST /api/v1/auth/registrar-representante
POST /api/v1/auth/login
```

Critérios de aceite:

- usa use cases;
- retorna JWT;
- valida request;
- mapeia Result para HTTP.

### Tarefa 4.5 - Criar EmpresasController

Endpoints:

```text
POST /api/v1/empresas
GET /api/v1/empresas/minha-empresa
```

Critérios de aceite:

- protegido por autenticação;
- apenas representante cria empresa;
- retorna status codes adequados.

### Tarefa 4.6 - Criar PropostasCreditoController

Endpoints:

```text
POST /api/v1/propostas-credito
GET /api/v1/propostas-credito
GET /api/v1/propostas-credito/{id}
POST /api/v1/propostas-credito/{id}/enviar-para-analise
POST /api/v1/propostas-credito/{id}/encaminhar-para-gerente
POST /api/v1/propostas-credito/{id}/aprovar
POST /api/v1/propostas-credito/{id}/reprovar
POST /api/v1/propostas-credito/{id}/cancelar
```

Critérios de aceite:

- aplica `[Authorize]`;
- usa policy quando necessário;
- não contém regra de negócio pesada;
- mapeia Result para HTTP.

### Tarefa 4.7 - Configurar Swagger

Critérios de aceite:

- documentação por tags;
- suporte a Bearer JWT;
- principais status codes documentados;
- nomes claros.

## Fase 5 - Observabilidade

### Tarefa 5.1 - Configurar Serilog

Critérios de aceite:

- logs no console;
- logs no Seq;
- enriquecimento com ambiente;
- enriquecimento com CorrelationId;
- request logging habilitado.

### Tarefa 5.2 - Adicionar logs de negócio

Eventos mínimos:

- registro de representante;
- login bem-sucedido;
- criação de empresa;
- criação de proposta;
- envio para análise;
- encaminhamento para gerente;
- aprovação;
- reprovação;
- cancelamento;
- tentativa bloqueada por alçada.

Critérios de aceite:

- não logar senha;
- não logar token;
- mascarar CNPJ quando necessário;
- incluir IDs relevantes.

### Tarefa 5.3 - Configurar OpenTelemetry básico

Critérios de aceite:

- tracing ASP.NET Core;
- métricas básicas;
- exportação simples no console ou configuração preparada;
- sem stack pesada na V1.

## Fase 6 - Revisão e ampliação de cobertura de testes

Esta fase existe para revisar lacunas e ampliar cobertura. Ela não substitui os testes que pertencem às tarefas anteriores: sempre que uma tarefa alterar comportamento de domínio ou Application, seus testes devem ser criados ou atualizados na própria tarefa.

### Tarefa 6.1 - Testes de Value Objects

Testar:

- CNPJ válido;
- CNPJ inválido;
- dinheiro positivo;
- dinheiro negativo.

### Tarefa 6.2 - Testes de domínio da proposta

Testar:

- nasce como Rascunho;
- envia para análise;
- bloqueia transição inválida;
- cancela quando permitido;
- bloqueia cancelar aprovada/reprovada;
- aprova/reprova conforme status.

### Tarefa 6.3 - Testes da recomendação de crédito

Testar:

- favorável;
- atenção por score;
- atenção por percentual;
- desfavorável por score;
- desfavorável por percentual.

### Tarefa 6.4 - Testes de use cases com NSubstitute

Testar:

- criar empresa;
- bloquear CNPJ duplicado;
- criar proposta;
- enviar para análise;
- bloquear aprovação por alçada insuficiente;
- aprovar com gerente;
- listar por perfil.

### Tarefa 6.5 - Testes de integração com WebApplicationFactory

Testar endpoints principais:

- registrar;
- login;
- criar empresa;
- criar proposta;
- enviar para análise;
- bloquear endpoint sem token;
- bloquear endpoint com role errada.

## Fase 7 - Revisão final

### Tarefa 7.1 - Revisão arquitetural

Checar:

- Domain sem dependência externa;
- Application sem EF Core;
- Controllers sem regra pesada;
- Infrastructure com EF/Identity;
- Result Pattern consistente;
- validators funcionando;
- logs sem dados sensíveis.

### Tarefa 7.2 - Preparação para entrevista

Responder:

- Explique a arquitetura.
- Por que não microserviços?
- Como funciona autenticação?
- Como funciona autorização?
- Como funciona alçada?
- Como funciona histórico?
- Como funciona recomendação?
- Como você testou?
- Como você observaria isso em produção?
