# prompt-plan.md

# BankingCredit - Plano de Prompts para Codex

## 1. Como usar este arquivo

Use os prompts em sequência. Antes de cada prompt, anexe ou deixe acessível no contexto do Codex os arquivos:

- `feature-spec.md`
- `design-decisions.md`
- `task-plan.md`

Regra importante:

Peça ao Codex para implementar apenas a tarefa atual. Evite prompts como "implemente tudo". Isso reduz desvios arquiteturais.

## 2. Prompt base para qualquer tarefa

```text
Você está trabalhando na solução BankingCredit, uma API .NET 10 com Clean Architecture.

Antes de codificar, leia e siga estes artefatos:
- feature-spec.md
- design-decisions.md
- task-plan.md

Respeite obrigatoriamente:
- Domain não depende de Application, Infrastructure ou Api.
- Application depende de Domain.
- Infrastructure implementa persistência, Identity e integrações.
- Api contém Controllers, middlewares e configuração.
- Use cases ficam na Application.
- Não crie services genéricos se a task pedir use cases explícitos.
- Não coloque regra de negócio pesada em Controller.
- Use FluentValidation para validação de requests.
- Use Result Pattern para erros esperados.
- Result Pattern fica em `BankingCredit.Domain.Common.Results`.
- Use exceptions apenas para falhas inesperadas.
- Use linguagem de domínio, regras de negócio, mensagens de erro/validação e mensagens de exceção em português.
- Termos técnicos reconhecidos podem permanecer em inglês quando fizer sentido, como `Result`, `Error`, `Code`, `Message`, `Value`, `Errors`, `IsSuccess`, `IsFailure`, `Common`, `Tests`, `Program` e `appsettings`.
- Use nomes de domínio em português, como `Cnpj`, `Dinheiro`, `Empresa` e `PropostaCredito`.

Implemente somente a tarefa abaixo:
[TAREFA]

Ao final, explique:
1. arquivos criados/alterados;
2. decisões tomadas;
3. como testar;
4. riscos ou pontos que precisam de revisão humana.
```

## 3. Prompt para criar estrutura inicial

```text
Crie a estrutura inicial da solução BankingCredit em .NET 10 com os projetos:

- src/BankingCredit.Api
- src/BankingCredit.Application
- src/BankingCredit.Domain
- src/BankingCredit.Infrastructure
- tests/BankingCredit.Tests

Configure as referências:
- Api referencia Application e Infrastructure.
- Application referencia Domain.
- Infrastructure referencia Application e Domain.
- Tests referencia os projetos necessários.

Habilite nullable reference types e implicit usings.

Não implemente regras de negócio ainda. Apenas crie a solução, projetos, referências e uma estrutura inicial de pastas coerente com Clean Architecture.
```

## 4. Prompt para Docker Compose

```text
Crie um docker-compose para desenvolvimento local com:

1. SQL Server
2. Seq

Requisitos:
- SQL Server com usuário sa e senha forte de desenvolvimento.
- Porta local configurada.
- Volume persistente.
- Seq acessível pelo navegador.
- Não coloque segredos de produção.
- Inclua comentários no arquivo explicando como subir os containers.

Não dockerize a API nesta tarefa.
```

## 5. Prompt para enums de domínio

```text
Implemente no projeto BankingCredit.Domain os enums:

- PerfilUsuario
- StatusPropostaCredito
- RecomendacaoCredito
- FinalidadeCredito

Use exatamente a nomenclatura e valores definidos no feature-spec.md.

Não crie entidades ainda.
```

## 6. Prompt para Result Pattern

```text
Implemente um Result Pattern simples no projeto `BankingCredit.Domain`, namespace `BankingCredit.Domain.Common.Results`, para ser usado pelo domínio e pelos use cases.

Requisitos:
- Result para operações sem retorno.
- Result<T> para operações com retorno.
- Error para representar código e mensagem.
- Sucesso/falha explícitos.
- Lista ou coleção de erros.
- Código de erro opcional.
- Métodos estáticos de sucesso e falha.
- Não usar exceptions para erros esperados.
- Mensagens de exceção em português.
- Não criar projeto SharedKernel nesta V1.
- Não duplicar Result Pattern em Application.

Mantenha simples e adequado ao escopo da aplicação.
```

## 7. Prompt para CNPJ

```text
Implemente o Value Object Cnpj no projeto Domain.

Requisitos:
- usar/importar `BankingCredit.Domain.Common.Results`;
- normalizar entrada removendo caracteres não numéricos;
- exigir 14 dígitos;
- rejeitar sequências repetidas;
- validar dígitos verificadores;
- igualdade por valor;
- expor número normalizado;
- retornar `Result<Cnpj>` no método `Cnpj.Criar(...)`;
- mensagens de erro em português.

Também crie testes unitários com xUnit e FluentAssertions cobrindo CNPJs válidos e inválidos.
```

## 8. Prompt para Dinheiro

```text
Implemente o Value Object Dinheiro no projeto Domain.

Requisitos:
- usar/importar `BankingCredit.Domain.Common.Results`;
- armazenar decimal Valor;
- representar valores em reais, sem campo de moeda;
- rejeitar valores negativos;
- permitir método `Dinheiro.Criar(...)` retornando `Result<Dinheiro>` para valores maiores ou iguais a zero;
- permitir método/factory para valores obrigatoriamente maiores que zero, se fizer sentido;
- igualdade por valor;
- mensagens de erro em português.

Crie testes unitários com xUnit e FluentAssertions.
```

## 9. Prompt para entidade Empresa

```text
Implemente a entidade de domínio Empresa.

Siga feature-spec.md.

Requisitos:
- Id;
- RazaoSocial;
- NomeFantasia;
- Cnpj;
- FaturamentoMensal;
- DataAbertura;
- ScoreCredito;
- RepresentanteUsuarioId;
- CriadoEm;
- AtualizadoEm;
- encapsulamento com setters privados;
- construtor ou método de criação controlado;
- validar score;
- validar faturamento;
- usar Cnpj e Dinheiro;
- mensagens de erro em português;
- não usar EF Core attributes no Domain;
- não depender de Application, Infrastructure ou Api.

Crie ou atualize testes unitários da entidade Empresa nesta mesma tarefa.

Não implemente PropostaCredito, HistoricoStatusProposta, repositórios ou use cases nesta tarefa.
```

## 10. Prompt para entidade PropostaCredito

```text
Implemente a entidade de domínio PropostaCredito.

Siga feature-spec.md.

Requisitos:
- criação como Rascunho;
- recomendação inicial NaoAvaliada;
- valor solicitado maior que zero;
- prazo maior que zero;
- envio para análise;
- aprovação;
- reprovação;
- cancelamento;
- encaminhamento para gerente;
- copiar faturamento e score informados no envio para análise;
- proteger transições inválidas;
- encapsulamento com setters privados;
- métodos de domínio expressando intenção;
- mensagens de erro em português;
- não usar EF Core attributes no Domain;
- não depender de Application, Infrastructure ou Api;
- usar Cnpj e Dinheiro.

Crie ou atualize testes unitários da entidade PropostaCredito nesta mesma tarefa, cobrindo as transições principais.

Não implemente Empresa, HistoricoStatusProposta, repositórios ou use cases nesta tarefa.
```

## 11. Prompt para entidade HistoricoStatusProposta

```text
Implemente a entidade de domínio HistoricoStatusProposta.

Siga feature-spec.md.

Requisitos:
- Id;
- PropostaCreditoId;
- StatusAnterior;
- StatusNovo;
- UsuarioId;
- PerfilUsuario;
- Observacao;
- CriadoEm;
- encapsulamento com setters privados;
- método de criação controlado;
- registrar usuário responsável;
- registrar perfil do usuário;
- registrar data/hora;
- mensagens de erro em português;
- não usar EF Core attributes no Domain;
- não depender de Application, Infrastructure ou Api.

Crie ou atualize testes unitários da entidade HistoricoStatusProposta nesta mesma tarefa.

Não implemente Empresa, PropostaCredito, repositórios ou use cases nesta tarefa.
```

## 12. Prompt para testes de domínio da proposta

```text
Revise e amplie os testes unitários para as regras de domínio da PropostaCredito.

Cobrir:
- proposta nasce como Rascunho;
- recomendação nasce como NaoAvaliada;
- envio para análise altera status para EmAnalise;
- envio para análise copia faturamento/score informados;
- aprovação em status válido;
- reprovação em status válido;
- cancelamento permitido em Rascunho e EmAnalise;
- cancelamento bloqueado quando Aprovada/Reprovada;
- encaminhamento para gerente apenas a partir de EmAnalise.

Use xUnit e FluentAssertions.

Não altere comportamento de produção além do necessário para corrigir falhas descobertas por esses testes.
```

## 13. Prompt para Application abstractions

```text
Crie as abstrações da camada Application:

- IEmpresaRepository
- IPropostaCreditoRepository
- IUnitOfWork
- IUsuarioAtualService
- IDateTimeProvider

Use métodos assíncronos com CancellationToken.

Não implemente EF Core ainda.
```

## 14. Prompt para FluentValidation e requests/responses

```text
Crie os requests, responses e validators da camada Application para:

Auth:
- RegistrarRepresentanteRequest
- LoginRequest
- AuthResponse

Empresa:
- CriarEmpresaRequest
- EmpresaResponse

Proposta:
- CriarPropostaCreditoRequest
- PropostaCreditoResponse
- ListarPropostasCreditoRequest
- PagedResult<T>

Use FluentValidation.

Esta é a primeira tarefa que pode adicionar o pacote FluentValidation, se ele ainda não existir no projeto.

Não implemente controllers ainda.
```

## 15. Prompt para use cases de empresa

```text
Implemente os use cases:

- CriarEmpresaUseCase
- ObterMinhaEmpresaUseCase

Requisitos:
- usar IUsuarioAtualService;
- permitir apenas RepresentanteEmpresa;
- bloquear criação de segunda empresa para o mesmo representante;
- bloquear CNPJ duplicado;
- usar Result Pattern vindo de `BankingCredit.Domain.Common.Results`;
- usar repositório e UnitOfWork;
- não acessar DbContext diretamente.

Crie testes unitários com NSubstitute.

Esta é a primeira tarefa de testes de use case que pode adicionar o pacote NSubstitute, se ele ainda não existir no projeto de testes.
```

## 16. Prompt para recomendação de crédito

```text
Implemente o serviço de recomendação de crédito na Application.

Regra:
Favorável:
- score >= 700;
- valor solicitado <= 20% do faturamento mensal.

Atenção:
- score entre 500 e 699;
- ou valor solicitado entre 20% e 40% do faturamento mensal.

Desfavorável:
- score < 500;
- ou valor solicitado > 40% do faturamento mensal.

Crie testes unitários cobrindo os principais cenários e limites.
```

## 17. Prompt para use case CriarPropostaCredito

```text
Implemente o use case CriarPropostaCredito.

Requisitos:
- seguir feature-spec.md;
- usar Result Pattern vindo de `BankingCredit.Domain.Common.Results`;
- usar IUsuarioAtualService;
- permitir apenas RepresentanteEmpresa;
- representante precisa ter empresa;
- proposta nasce em Rascunho;
- recomendação nasce como NaoAvaliada;
- não copiar faturamento/score ainda;
- usar repositório e UnitOfWork;
- não acessar DbContext diretamente;
- mensagens de erro em português.

Crie testes unitários do use case usando NSubstitute.

Não implemente outros use cases de proposta nesta tarefa.
```

## 18. Prompt para use case EnviarPropostaParaAnalise

```text
Implemente o use case EnviarPropostaParaAnalise.

Requisitos:
- seguir feature-spec.md;
- usar Result Pattern vindo de `BankingCredit.Domain.Common.Results`;
- usar IUsuarioAtualService;
- permitir apenas representante da empresa;
- proposta precisa estar em Rascunho;
- copiar faturamento e score atuais da empresa para a proposta;
- calcular recomendação de crédito;
- mudar status para EmAnalise;
- registrar histórico;
- usar UnitOfWork;
- não acessar DbContext diretamente;
- mensagens de erro em português.

Crie testes unitários do use case usando NSubstitute.

Não implemente outros use cases de proposta nesta tarefa.
```

## 19. Prompt para use case EncaminharPropostaParaGerente

```text
Implemente o use case EncaminharPropostaParaGerente.

Requisitos:
- seguir feature-spec.md;
- usar Result Pattern vindo de `BankingCredit.Domain.Common.Results`;
- usar IUsuarioAtualService;
- permitir apenas AnalistaCredito;
- proposta precisa estar em EmAnalise;
- valor solicitado precisa ser maior que R$ 50.000;
- mudar status para PendenteAprovacaoGerente;
- registrar histórico;
- usar UnitOfWork;
- não acessar DbContext diretamente;
- mensagens de erro em português.

Crie testes unitários do use case usando NSubstitute.

Não implemente outros use cases de proposta nesta tarefa.
```

## 20. Prompt para use case AprovarPropostaCredito

```text
Implemente o use case AprovarPropostaCredito.

Requisitos:
- seguir feature-spec.md;
- usar Result Pattern vindo de `BankingCredit.Domain.Common.Results`;
- usar IUsuarioAtualService;
- AnalistaCredito aprova até R$ 50.000 em EmAnalise;
- GerenteCredito aprova em PendenteAprovacaoGerente;
- bloquear alçada insuficiente;
- bloquear status inválido;
- registrar histórico;
- usar UnitOfWork;
- não acessar DbContext diretamente;
- mensagens de erro em português.

Crie testes unitários do use case usando NSubstitute.

Não implemente outros use cases de proposta nesta tarefa.
```

## 21. Prompt para use case ReprovarPropostaCredito

```text
Implemente o use case ReprovarPropostaCredito.

Requisitos:
- seguir feature-spec.md;
- usar Result Pattern vindo de `BankingCredit.Domain.Common.Results`;
- usar IUsuarioAtualService;
- AnalistaCredito reprova propostas em EmAnalise;
- GerenteCredito reprova propostas em PendenteAprovacaoGerente;
- bloquear status inválido;
- registrar histórico;
- usar UnitOfWork;
- não acessar DbContext diretamente;
- mensagens de erro em português.

Crie testes unitários do use case usando NSubstitute.

Não implemente outros use cases de proposta nesta tarefa.
```

## 22. Prompt para use case CancelarPropostaCredito

```text
Implemente o use case CancelarPropostaCredito.

Requisitos:
- seguir feature-spec.md;
- usar Result Pattern vindo de `BankingCredit.Domain.Common.Results`;
- usar IUsuarioAtualService;
- permitir apenas representante da empresa;
- permitir cancelamento em Rascunho e EmAnalise;
- bloquear Aprovada, Reprovada e PendenteAprovacaoGerente;
- registrar histórico;
- usar UnitOfWork;
- não acessar DbContext diretamente;
- mensagens de erro em português.

Crie testes unitários do use case usando NSubstitute.

Não implemente outros use cases de proposta nesta tarefa.
```

## 23. Prompt para query ListarPropostasCredito

```text
Implemente a query ListarPropostasCredito.

Requisitos:
- seguir feature-spec.md;
- usar Result Pattern vindo de `BankingCredit.Domain.Common.Results`;
- usar IUsuarioAtualService;
- RepresentanteEmpresa vê apenas propostas da própria empresa;
- AnalistaCredito vê propostas em EmAnalise;
- GerenteCredito vê propostas em PendenteAprovacaoGerente;
- suportar paginação;
- suportar filtros básicos;
- ordenar por data de criação;
- não acessar DbContext diretamente;
- mensagens de erro em português.

Crie testes unitários da query usando NSubstitute.

Não implemente outros use cases ou queries de proposta nesta tarefa.
```

## 24. Prompt para query ObterPropostaCreditoPorId

```text
Implemente a query ObterPropostaCreditoPorId.

Requisitos:
- seguir feature-spec.md;
- usar Result Pattern vindo de `BankingCredit.Domain.Common.Results`;
- usar IUsuarioAtualService;
- aplicar visibilidade por perfil;
- bloquear acesso indevido;
- retornar dados da proposta conforme response definida;
- incluir histórico ou resumo conforme decisão de response vigente;
- não acessar DbContext diretamente;
- mensagens de erro em português.

Crie testes unitários da query usando NSubstitute.

Não implemente outros use cases ou queries de proposta nesta tarefa.
```

## 25. Prompt para Infrastructure EF Core

```text
Configure o projeto Infrastructure com EF Core e SQL Server para os mapeamentos do domínio.

Implemente:
- BankingCreditDbContext;
- mapeamentos Fluent API para Empresa, PropostaCredito e HistoricoStatusProposta;
- configuração para Cnpj;
- configuração para Dinheiro como decimal(18,2);
- relacionamentos;
- índices importantes, incluindo CNPJ único.

Não implemente Identity completa nesta tarefa.
Antes de implementar, confirme a decisão registrada em design-decisions.md sobre usar um único DbContext herdando de IdentityDbContext ou contextos separados.
Não implemente repositórios EF Core nesta tarefa.
```

## 26. Prompt para repositórios EF Core

```text
Implemente os repositórios EF Core na Infrastructure.

Requisitos:
- EmpresaRepository;
- PropostaCreditoRepository;
- UnitOfWork;
- métodos assíncronos;
- CancellationToken;
- queries com AsNoTracking quando aplicável;
- não expor DbContext à Application.

Não implemente Identity, Controllers ou migrations nesta tarefa.
```

## 27. Prompt para Identity e JWT

```text
Implemente ASP.NET Core Identity e JWT.

Requisitos:
- ApplicationUser;
- roles para RepresentanteEmpresa, AnalistaCredito, GerenteCredito e Administrador;
- seed de usuários internos;
- registro público apenas para RepresentanteEmpresa;
- login com JWT;
- claims com UserId, Email e Role;
- configuração via appsettings;
- sem refresh token na V1.

Não exponha senha ou dados sensíveis em logs.
```

## 28. Prompt para Program.cs mínimo

```text
Configure o Program.cs mínimo da API.

Requisitos:
- registrar controllers;
- configurar rotas básicas;
- configurar versionamento por rota `/api/v1` se já houver suporte no projeto;
- registrar DI de Application e Infrastructure quando essas composições já existirem;
- configurar authentication/authorization somente se já tiverem sido implementadas;
- manter health checks simples;
- não antecipar Serilog;
- não antecipar OpenTelemetry;
- não configurar Swagger avançado nesta tarefa.

Não implemente controllers de negócio nesta tarefa.
```

## 29. Prompt para AuthController

```text
Implemente o AuthController.

Endpoints:
- POST /api/v1/auth/registrar-representante
- POST /api/v1/auth/login

Requisitos:
- rotas em /api/v1;
- usar os use cases de autenticação;
- não colocar regra de negócio pesada no controller;
- mapear Result para status HTTP adequado;
- documentar endpoints no Swagger quando possível;
- não expor senha, token ou dados sensíveis em logs.

Não implemente EmpresasController ou PropostasCreditoController nesta tarefa.
```

## 30. Prompt para EmpresasController

```text
Implemente o EmpresasController.

Endpoints:
- POST /api/v1/empresas
- GET /api/v1/empresas/minha-empresa

Requisitos:
- rotas em /api/v1;
- protegido por autenticação;
- apenas RepresentanteEmpresa cria empresa;
- usar os use cases de empresa;
- não colocar regra de negócio pesada no controller;
- mapear Result para status HTTP adequado;
- documentar endpoints no Swagger quando possível.

Não implemente AuthController ou PropostasCreditoController nesta tarefa.
```

## 31. Prompt para PropostasCreditoController

```text
Implemente o PropostasCreditoController.

Endpoints:
- POST /api/v1/propostas-credito
- GET /api/v1/propostas-credito
- GET /api/v1/propostas-credito/{id}
- POST /api/v1/propostas-credito/{id}/enviar-para-analise
- POST /api/v1/propostas-credito/{id}/encaminhar-para-gerente
- POST /api/v1/propostas-credito/{id}/aprovar
- POST /api/v1/propostas-credito/{id}/reprovar
- POST /api/v1/propostas-credito/{id}/cancelar

Requisitos:
- rotas /api/v1;
- aplicar [Authorize];
- usar policy PodeAprovarPropostaCredito quando necessário;
- usar os use cases e queries de proposta;
- não colocar regra de negócio pesada no controller;
- mapear Result para status HTTP adequado;
- documentar endpoints no Swagger quando possível.

Não implemente AuthController ou EmpresasController nesta tarefa.
```

## 32. Prompt para middleware de exceptions

```text
Implemente o middleware global de tratamento de exceptions.

Requisitos:
- capturar exceptions inesperadas;
- retornar problema padronizado;
- logar erro com CorrelationId quando disponível;
- não vazar stack trace em produção;
- mensagens de resposta em português quando forem mensagens controladas.

Não implemente CorrelationId, Serilog completo ou OpenTelemetry nesta tarefa.
```

## 33. Prompt para CorrelationId middleware

```text
Implemente o CorrelationId middleware.

Requisitos:
- ler header `X-Correlation-Id` se existir;
- gerar se não existir;
- adicionar na resposta;
- disponibilizar o valor para logs futuros.

Não implemente Serilog completo ou OpenTelemetry nesta tarefa.
```

## 34. Prompt para Swagger e health checks

```text
Configure Swagger/OpenAPI e endpoints técnicos.

Requisitos:
- Swagger com suporte a Bearer JWT quando autenticação já estiver implementada;
- organização por tags;
- principais status codes documentados;
- rotas /api/v1;
- GET /health;
- GET /ready;
- Minimal APIs podem ser usadas apenas para endpoints técnicos.

Não antecipe observabilidade nesta tarefa.
```

## 35. Prompt para Serilog

```text
Configure Serilog.

Requisitos:
- logs no console;
- logs no Seq;
- request logging;
- enriquecimento com ambiente;
- enriquecimento com CorrelationId quando o middleware já existir;
- não logar senha;
- não logar token JWT;
- mascarar CNPJ quando necessário.

Não implemente OpenTelemetry nesta tarefa.
```

## 36. Prompt para logs de negócio

```text
Adicione logs de negócio nos fluxos já implementados.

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

Requisitos:
- não logar senha;
- não logar token;
- mascarar CNPJ quando necessário;
- incluir IDs relevantes.

Não altere regras de negócio nesta tarefa.
```

## 37. Prompt para OpenTelemetry

```text
Configure OpenTelemetry básico.

Requisitos:
- tracing ASP.NET Core;
- métricas básicas;
- exportação simples no console ou configuração preparada;
- sem Jaeger, Prometheus, Grafana ou Collector na V1.

Não altere regras de negócio nesta tarefa.
```

## 38. Prompt para testes de integração

```text
Crie testes de integração com WebApplicationFactory para os endpoints principais.

Cobrir:
- registrar;
- login;
- bloquear endpoint sem token;
- criar empresa autenticado;
- criar proposta;
- enviar para análise;
- bloquear acesso com role incorreta.

Use uma configuração de teste simples. Não use SQL Server em container na V1.

Esta é a tarefa que pode adicionar o pacote Microsoft.AspNetCore.Mvc.Testing, se ele ainda não existir no projeto de testes.
```

## 39. Prompt de revisão final

```text
Revise a solução BankingCredit como um avaliador técnico de processo seletivo C#/.NET.

Avalie:
- Clean Architecture;
- separação de responsabilidades;
- Domain sem dependência indevida;
- Application sem EF Core;
- Controllers sem regra de negócio pesada;
- uso correto de Identity/JWT;
- autorização por roles/policies;
- regra de alçada;
- Result Pattern;
- FluentValidation;
- EF Core;
- logs estruturados;
- testes;
- clareza de nomenclatura.

Liste:
1. pontos fortes;
2. problemas críticos;
3. melhorias recomendadas;
4. riscos para entrevista;
5. perguntas que um avaliador poderia fazer.
```
