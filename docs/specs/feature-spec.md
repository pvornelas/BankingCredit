# feature-spec.md

# BankingCredit - Especificação Funcional e Técnica V1

## 1. Visão geral

A solução `BankingCredit` será uma API bancária para gestão de propostas de crédito para pessoa jurídica.

A aplicação permitirá que representantes de empresas se cadastrem, façam login, cadastrem sua empresa, criem propostas de crédito, enviem propostas para análise e acompanhem o status. Usuários internos do banco poderão analisar, aprovar, reprovar ou encaminhar propostas para aprovação gerencial conforme regra de alçada.

## 2. Nome da solução

Nome da solução:

```text
BankingCredit
```

Projetos previstos:

```text
BankingCredit.Api
BankingCredit.Application
BankingCredit.Domain
BankingCredit.Infrastructure
BankingCredit.Tests
```

## 3. Arquitetura

A arquitetura será Clean Architecture:

```text
Api -> Application -> Domain
Api -> Infrastructure
Infrastructure -> Application
Infrastructure -> Domain
```

Regras:

- `Domain` não depende de nenhum outro projeto.
- `Application` depende de `Domain`.
- `Infrastructure` depende de `Application` e `Domain`.
- `Api` referencia `Application` e `Infrastructure`.
- EF Core ficará em `Infrastructure`.
- Identity ficará em `Infrastructure`, exposto para a Application por abstrações quando necessário.
- Controllers ficarão em `Api`.
- Casos de uso ficarão em `Application`.

## 4. Domínio principal

### 4.1 Empresa

Representa uma pessoa jurídica solicitante de crédito.

Campos mínimos:

- `Id`
- `RazaoSocial`
- `NomeFantasia`
- `Cnpj`
- `FaturamentoMensal`
- `DataAbertura`
- `ScoreCredito`
- `RepresentanteUsuarioId`
- `CriadoEm`
- `AtualizadoEm`

Regras:

- CNPJ obrigatório e válido.
- CNPJ deve ser único.
- Faturamento mensal deve ser maior que zero.
- Score deve estar em faixa válida, por exemplo 0 a 1000.
- Cada representante só pode ter uma empresa na V1.

### 4.2 PropostaCredito

Representa uma solicitação de crédito feita por uma empresa.

Campos mínimos:

- `Id`
- `EmpresaId`
- `ValorSolicitado`
- `PrazoMeses`
- `Finalidade`
- `FaturamentoMensalInformado`
- `ScoreCreditoInformado`
- `Recomendacao`
- `Status`
- `Observacao`
- `CriadoEm`
- `AtualizadoEm`

Regras:

- Toda proposta pertence a uma empresa.
- Proposta nasce como `Rascunho`.
- Proposta nasce com recomendação `NaoAvaliada`.
- Valor solicitado deve ser maior que zero.
- Prazo deve ser maior que zero.
- Faturamento e score da análise são copiados da empresa quando a proposta é enviada para análise.
- A recomendação de crédito é calculada ao enviar para análise.

### 4.3 HistoricoStatusProposta

Registra mudanças de status da proposta.

Campos mínimos:

- `Id`
- `PropostaCreditoId`
- `StatusAnterior`
- `StatusNovo`
- `UsuarioId`
- `PerfilUsuario`
- `Observacao`
- `CriadoEm`

Regras:

- Toda mudança de status deve gerar histórico.
- Deve registrar usuário responsável.
- Deve registrar perfil do usuário.
- Deve registrar data/hora.

## 5. Enums de domínio

### 5.1 PerfilUsuario

```csharp
public enum PerfilUsuario
{
    RepresentanteEmpresa = 1,
    AnalistaCredito = 2,
    GerenteCredito = 3,
    Administrador = 4
}
```

### 5.2 StatusPropostaCredito

```csharp
public enum StatusPropostaCredito
{
    Rascunho = 1,
    EmAnalise = 2,
    PendenteAprovacaoGerente = 3,
    Aprovada = 4,
    Reprovada = 5,
    Cancelada = 6
}
```

### 5.3 RecomendacaoCredito

```csharp
public enum RecomendacaoCredito
{
    NaoAvaliada = 1,
    Favoravel = 2,
    Atencao = 3,
    Desfavoravel = 4
}
```

### 5.4 FinalidadeCredito

```csharp
public enum FinalidadeCredito
{
    CapitalDeGiro = 1,
    Investimento = 2,
    Expansao = 3,
    Renegociacao = 4,
    CompraDeEquipamentos = 5,
    Outros = 99
}
```

## 6. Value Objects

### 6.1 Cnpj

Regras:

- normalizar para números;
- validar tamanho de 14 dígitos;
- validar dígitos verificadores;
- evitar sequências inválidas;
- expor valor normalizado.

### 6.2 Dinheiro

Regras:

- representar valores em reais;
- armazenar `decimal Valor`;
- não tratar moeda na V1;
- não aceitar valores negativos;
- em alguns cenários, exigir valor maior que zero.

## 7. Usuários e autenticação

### 7.1 Estratégia

A aplicação usará:

- ASP.NET Core Identity;
- login real;
- JWT;
- roles;
- policies.

### 7.2 Cadastro

Usuários externos:

- representantes de empresa podem se cadastrar pela API.

Usuários internos:

- analista, gerente e administrador serão criados por seed.

Não será permitido cadastro público de usuários internos.

### 7.3 Login

O login deve retornar:

- access token JWT;
- data/hora de expiração;
- dados básicos do usuário;
- perfil/role.

Refresh token não entra na V1.

## 8. Autorização

### 8.1 Abordagem

A V1 usará:

- roles para restrições simples;
- policies para operações relevantes;
- validação contextual nos use cases.

### 8.2 Policy principal

Policy sugerida:

```text
PodeAprovarPropostaCredito
```

Permitida para:

- `AnalistaCredito`
- `GerenteCredito`

A policy permite tentar aprovar. O use case decide se o usuário pode aprovar aquela proposta específica conforme valor, status e alçada.

## 9. Fluxo funcional

### 9.1 Cadastro inicial

1. Representante se cadastra.
2. Representante faz login.
3. Representante cadastra sua empresa.
4. Representante cria proposta.
5. Representante envia proposta para análise.

### 9.2 Criação da proposta

Ator:

- `RepresentanteEmpresa`

Entrada:

- valor solicitado;
- prazo em meses;
- finalidade;
- observação opcional.

Resultado:

- proposta criada como `Rascunho`;
- recomendação `NaoAvaliada`.

### 9.3 Envio para análise

Ator:

- `RepresentanteEmpresa`

Pré-condições:

- proposta pertence à empresa do representante;
- proposta está em `Rascunho`.

Ações:

- copiar faturamento mensal atual da empresa para a proposta;
- copiar score atual da empresa para a proposta;
- calcular recomendação automática;
- alterar status para `EmAnalise`;
- registrar histórico.

### 9.4 Recomendação automática

Regra V1:

Favorável:

- score >= 700;
- valor solicitado <= 20% do faturamento mensal.

Atenção:

- score entre 500 e 699;
- ou valor solicitado entre 20% e 40% do faturamento mensal.

Desfavorável:

- score < 500;
- ou valor solicitado > 40% do faturamento mensal.

A recomendação não aprova nem reprova a proposta.

### 9.5 Aprovação por alçada

Regra V1:

- propostas até R$ 50.000 podem ser aprovadas por `AnalistaCredito`;
- propostas acima de R$ 50.000 exigem `GerenteCredito`.

### 9.6 Encaminhar para gerente

Ator:

- `AnalistaCredito`

Pré-condições:

- proposta existe;
- proposta está em `EmAnalise`;
- valor solicitado é maior que R$ 50.000.

Ações:

- alterar status para `PendenteAprovacaoGerente`;
- registrar histórico.

Endpoint:

```text
POST /api/v1/propostas-credito/{id}/encaminhar-para-gerente
```

### 9.7 Aprovar proposta

Ator:

- `AnalistaCredito`, para propostas até R$ 50.000 em `EmAnalise`;
- `GerenteCredito`, para propostas em `PendenteAprovacaoGerente`.

Ações:

- validar status;
- validar alçada;
- alterar status para `Aprovada`;
- registrar histórico.

### 9.8 Reprovar proposta

Ator:

- `AnalistaCredito`, para propostas em `EmAnalise`;
- `GerenteCredito`, para propostas em `PendenteAprovacaoGerente`.

Ações:

- alterar status para `Reprovada`;
- registrar histórico.

### 9.9 Cancelar proposta

Ator:

- `RepresentanteEmpresa`

Pré-condições:

- proposta pertence à empresa do representante;
- status atual é `Rascunho` ou `EmAnalise`.

Ações:

- alterar status para `Cancelada`;
- registrar histórico.

Não será permitido cancelar proposta `Aprovada`, `Reprovada` ou `PendenteAprovacaoGerente` na V1.

## 10. Listagem de propostas

Endpoint:

```text
GET /api/v1/propostas-credito
```

Visibilidade:

- `RepresentanteEmpresa`: vê apenas propostas da própria empresa.
- `AnalistaCredito`: vê propostas em `EmAnalise`.
- `GerenteCredito`: vê propostas em `PendenteAprovacaoGerente`.

Filtros:

- status;
- data inicial;
- data final;
- página;
- tamanho da página;
- ordenação por data de criação.

Paginação:

```json
{
  "items": [],
  "page": 1,
  "pageSize": 20,
  "totalItems": 100,
  "totalPages": 5
}
```

## 11. Endpoints previstos

### Auth

```text
POST /api/v1/auth/registrar-representante
POST /api/v1/auth/login
```

### Empresas

```text
POST /api/v1/empresas
GET  /api/v1/empresas/minha-empresa
```

### Propostas

```text
POST /api/v1/propostas-credito
GET  /api/v1/propostas-credito
GET  /api/v1/propostas-credito/{id}
POST /api/v1/propostas-credito/{id}/enviar-para-analise
POST /api/v1/propostas-credito/{id}/encaminhar-para-gerente
POST /api/v1/propostas-credito/{id}/aprovar
POST /api/v1/propostas-credito/{id}/reprovar
POST /api/v1/propostas-credito/{id}/cancelar
```

### Técnico

```text
GET /health
GET /ready
```

## 12. Validação

Usar FluentValidation na camada Application.

Validações típicas:

- campos obrigatórios;
- tamanho máximo;
- e-mail válido;
- CNPJ válido;
- valor solicitado > 0;
- prazo > 0;
- score entre 0 e 1000;
- faturamento > 0.

Regras de domínio não devem ficar apenas no validator.

## 13. Tratamento de erros

Usar Result Pattern para erros esperados.

Exemplos:

- empresa não encontrada;
- proposta não encontrada;
- status inválido;
- usuário sem vínculo com empresa;
- CNPJ já cadastrado;
- alçada insuficiente.

Middleware global para erros inesperados.

## 14. Observabilidade

Implementar:

- Serilog;
- logs estruturados;
- Seq via Docker;
- CorrelationId;
- OpenTelemetry básico para traces/métricas;
- logs de eventos de negócio relevantes.

Não logar:

- senha;
- token JWT;
- CNPJ completo sem mascaramento;
- payloads sensíveis;
- dados secretos de configuração.

## 15. Docker

Docker Compose deve subir:

- SQL Server;
- Seq.

A API pode rodar localmente pela IDE/CLI na V1.

## 16. Testes

Usar:

- xUnit;
- FluentAssertions;
- NSubstitute;
- WebApplicationFactory.

Testes mínimos:

- CNPJ válido/inválido;
- Dinheiro válido/inválido;
- transições de status;
- recomendação de crédito;
- aprovação por analista;
- aprovação por gerente;
- bloqueio por alçada;
- listagem por perfil;
- endpoints principais autenticados.
