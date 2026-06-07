# prompt-plan.md

# BankingCredit - Plano de Prompts para Codex

## 1. Como usar este arquivo

Use os prompts em sequência. Antes de cada prompt, anexe ou deixe acessível no contexto do Codex os arquivos:

- `feature-spec.md`
- `design-decisions.md`
- `task-plan.md`

Regra importante:

Peça ao Codex para implementar apenas a tarefa atual. Evite prompts como “implemente tudo”. Isso reduz desvios arquiteturais.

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
- Use exceptions apenas para falhas inesperadas.
- Use nomes de domínio em português.
- Use inglês para termos técnicos do framework.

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
Implemente um Result Pattern simples para ser usado pelos use cases.

Requisitos:
- Result para operações sem retorno.
- Result<T> para operações com retorno.
- Sucesso/falha explícitos.
- Lista ou coleção de erros.
- Código de erro opcional.
- Métodos estáticos de sucesso e falha.
- Não usar exceptions para erros esperados.

Mantenha simples e adequado ao escopo da aplicação.
```

## 7. Prompt para CNPJ

```text
Implemente o Value Object Cnpj no projeto Domain.

Requisitos:
- normalizar entrada removendo caracteres não numéricos;
- exigir 14 dígitos;
- rejeitar sequências repetidas;
- validar dígitos verificadores;
- igualdade por valor;
- expor número normalizado;
- retornar Result<Cnpj> no método de criação.

Também crie testes unitários com xUnit e FluentAssertions cobrindo CNPJs válidos e inválidos.
```

## 8. Prompt para Dinheiro

```text
Implemente o Value Object Dinheiro no projeto Domain.

Requisitos:
- armazenar decimal Valor;
- representar valores em reais, sem campo de moeda;
- rejeitar valores negativos;
- permitir método de criação para valores maiores ou iguais a zero;
- permitir método/factory para valores obrigatoriamente maiores que zero, se fizer sentido;
- igualdade por valor.

Crie testes unitários com xUnit e FluentAssertions.
```

## 9. Prompt para entidades de domínio

```text
Implemente as entidades de domínio:

- Empresa
- PropostaCredito
- HistoricoStatusProposta

Siga feature-spec.md.

Requisitos:
- encapsulamento com setters privados;
- métodos de criação;
- métodos de transição de status na PropostaCredito;
- não usar EF Core attributes no Domain;
- não depender de Infrastructure;
- proteger transições inválidas;
- usar Cnpj e Dinheiro.

Não implemente repositórios nesta tarefa.
```

## 10. Prompt para testes de domínio

```text
Crie testes unitários para as regras de domínio da PropostaCredito.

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
```

## 11. Prompt para Application abstractions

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

## 12. Prompt para FluentValidation e requests/responses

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

Não implemente controllers ainda.
```

## 13. Prompt para use cases de empresa

```text
Implemente os use cases:

- CriarEmpresaUseCase
- ObterMinhaEmpresaUseCase

Requisitos:
- usar IUsuarioAtualService;
- permitir apenas RepresentanteEmpresa;
- bloquear criação de segunda empresa para o mesmo representante;
- bloquear CNPJ duplicado;
- usar Result Pattern;
- usar repositório e UnitOfWork;
- não acessar DbContext diretamente.

Crie testes unitários com NSubstitute.
```

## 14. Prompt para recomendação de crédito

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

## 15. Prompt para use cases de proposta

```text
Implemente os use cases de proposta:

- CriarPropostaCreditoUseCase
- EnviarPropostaParaAnaliseUseCase
- EncaminharPropostaParaGerenteUseCase
- AprovarPropostaCreditoUseCase
- ReprovarPropostaCreditoUseCase
- CancelarPropostaCreditoUseCase
- ObterPropostaCreditoPorIdQuery
- ListarPropostasCreditoQuery

Requisitos:
- seguir feature-spec.md;
- usar Result Pattern;
- usar IUsuarioAtualService;
- aplicar visibilidade por perfil;
- aplicar regra de alçada;
- registrar histórico;
- usar UnitOfWork;
- não colocar regra de negócio em Controller.

Crie testes unitários para os cenários principais usando NSubstitute.
```

## 16. Prompt para Infrastructure EF Core

```text
Configure o projeto Infrastructure com EF Core e SQL Server.

Implemente:
- BankingCreditDbContext;
- mapeamentos Fluent API para Empresa, PropostaCredito e HistoricoStatusProposta;
- configuração para Cnpj;
- configuração para Dinheiro como decimal(18,2);
- relacionamentos;
- índices importantes, incluindo CNPJ único;
- repositórios EF Core;
- UnitOfWork.

Não implemente Identity nesta tarefa se ficar grande demais; se necessário, separe em nova tarefa.
```

## 17. Prompt para Identity e JWT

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

## 18. Prompt para Controllers

```text
Implemente os Controllers da API:

- AuthController
- EmpresasController
- PropostasCreditoController

Requisitos:
- rotas em /api/v1;
- usar os use cases;
- aplicar [Authorize];
- aplicar policy PodeAprovarPropostaCredito quando necessário;
- não colocar regra de negócio pesada no controller;
- mapear Result para status HTTP adequado;
- documentar endpoints no Swagger quando possível.
```

## 19. Prompt para middleware e observabilidade

```text
Configure observabilidade na API.

Implementar:
- Serilog;
- logs no console;
- logs no Seq;
- request logging;
- CorrelationId middleware;
- middleware global de tratamento de exceptions;
- OpenTelemetry básico para ASP.NET Core.

Requisitos:
- não logar senha;
- não logar token JWT;
- mascarar CNPJ quando necessário;
- incluir CorrelationId nos logs;
- retornar X-Correlation-Id na resposta.
```

## 20. Prompt para Swagger e health checks

```text
Configure Swagger/OpenAPI e endpoints técnicos.

Requisitos:
- Swagger com suporte a Bearer JWT;
- organização por tags;
- rotas /api/v1;
- GET /health;
- GET /ready;
- Minimal APIs podem ser usadas apenas para endpoints técnicos.
```

## 21. Prompt para testes de integração

```text
Crie testes de integração com WebApplicationFactory para os endpoints principais.

Cobrir:
- registrar representante;
- login;
- bloquear endpoint sem token;
- criar empresa autenticado;
- criar proposta;
- enviar para análise;
- bloquear acesso com role incorreta.

Use uma configuração de teste simples. Não use SQL Server em container na V1.
```

## 22. Prompt de revisão final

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
