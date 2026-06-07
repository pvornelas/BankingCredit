# AGENTS.md

## Project context

This repository contains a learning-oriented .NET banking credit solution built with Spec Driven Development.

The main goal is to implement the system incrementally, using the specification artifacts as the source of truth and preserving educational clarity over excessive abstraction.

## Source of truth

Before proposing or changing implementation code, read the relevant documents:

- `docs/specs/feature-spec.md`
- `docs/plans/task-plan.md`
- `docs/plans/prompt-plan.md`
- `docs/decisions/design-decisions.md`
- `docs/learning/learning-roadmap.md`

If any implementation decision conflicts with these documents, stop and ask for confirmation before proceeding.

## Working mode

Use Spec Driven Development in small, reviewable steps.

For each task:

1. Read the relevant specification and plan files.
2. Propose a short implementation plan before editing files.
3. Implement only the approved task.
4. Run build and tests.
5. Summarize files changed, commands executed, and validation result.

Do not continue to the next task unless explicitly asked.

## Architecture

Use the .NET SDK solution file format:

- `BankingCredit.slnx`

Do not create or convert to `BankingCredit.sln`. When using `dotnet sln`, specify `BankingCredit.slnx` explicitly.

Use Clean Architecture with the following intended structure:

- `src/BankingCredit.Domain`
- `src/BankingCredit.Application`
- `src/BankingCredit.Infrastructure`
- `src/BankingCredit.Api`
- `tests/BankingCredit.Tests`

Dependency direction:

- `Domain` must not reference any other project.
- `Application` may reference `Domain`.
- `Infrastructure` may reference `Application` and `Domain`.
- `Api` may reference `Application` and `Infrastructure`.
- The test project may reference the projects it validates.

Do not introduce circular dependencies.

## Implementation constraints

Prefer simple, explicit code over premature abstraction.

Do not add frameworks, packages, libraries, patterns, background services, messaging, caching, authentication, authorization, or database infrastructure unless the current task explicitly requires it or the user approves it.

Do not implement microservices. This project should remain a modular monolith for learning purposes.

Do not implement a robust RBAC system unless explicitly requested. If authorization is needed, keep it minimal and aligned with the specification.

Do not change public contracts, domain terminology, or business rules without checking the specification and documenting the decision.

Result Pattern types (`Result`, `Result<T>` and `Error`) must live in `BankingCredit.Domain.Common.Results`. `Application` may use them through its reference to `Domain`, but must not keep a duplicate copy. Do not create a `SharedKernel` project in this V1.

## .NET conventions

Use modern C# and .NET conventions.

Language policy:

- Domain language must be Portuguese.
- Entity, value object, enum, business rule, error message, and validation message names/text should use Portuguese.
- Internal exception messages should also use Portuguese.
- Test method names may use Portuguese when they describe system behavior.
- Widely recognized C# technical terms and conventions may remain in English when appropriate.
- Technical API names such as `Result`, `Result<T>`, `Error`, `Code`, `Message`, `Value`, `Errors`, `IsSuccess`, and `IsFailure` may remain in English.
- Technical folder/file names such as `Common`, `Tests`, `Program`, and `appsettings` may remain in English.

Prefer:

- Clear names in English for code.
- Small classes with focused responsibilities.
- Constructor injection when dependencies are needed.
- Immutable value objects when appropriate.
- Explicit validation for domain rules.
- Unit tests for domain and application rules.

Avoid:

- Anemic domain model when domain behavior is central to the task.
- Generic repositories unless justified.
- Overusing MediatR, CQRS, pipelines, or abstractions that do not add learning value.
- Implementing infrastructure before domain and application rules are clear.

## Testing expectations

When a task changes domain or application behavior, add or update tests.

Use unit tests for:

- Entities
- Value objects
- Domain services
- Application use cases
- Validation rules

Use integration tests only when validating API, persistence, or cross-project behavior.

After implementation, run:

```bash
dotnet build
dotnet test
```

If tests fail, report the failure and do not hide it.

## Git and commit discipline

Keep changes small and commit-ready.

Before starting a task, inspect the current state with:

```bash
git status
```

After completing a task, summarize the diff and suggest a commit message.

Use conventional commit style when suggesting commits, for example:

- `chore: bootstrap clean architecture solution`
- `feat: add credit proposal domain model`
- `test: cover credit proposal validation rules`
- `docs: record architecture decision`

Do not create commits unless explicitly asked.

## Documentation rules

When a relevant architecture or design choice is made, update:

- `docs/decisions/design-decisions.md`

When the task changes learning milestones or implementation order, update:

- `docs/learning/learning-roadmap.md`
- `docs/plans/task-plan.md`

Do not rewrite documentation broadly unless requested.

## Definition of done

A task is done only when:

1. The implementation matches the current specification.
2. The scope stayed limited to the approved task.
3. The code builds successfully.
4. Relevant tests were added or updated.
5. `dotnet build` and `dotnet test` were executed.
6. Changed files and validation results were summarized.
7. Any important decision was documented.

## Communication style

Be direct and implementation-oriented.

When explaining, include the reason behind the choice, but avoid long theoretical digressions.

When there is ambiguity, ask before implementing.

When suggesting alternatives, present a recommended default and explain why it is the safest option for this learning project.
