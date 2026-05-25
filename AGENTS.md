# GitQuest Development Rules

Project Stack

- Angular 21
- ASP.NET Core Web API (.NET 9)
- PostgreSQL 18
- Entity Framework Core
- SignalR

Architecture

- Clean Architecture
- CQRS with MediatR
- Repository Pattern only when necessary

General Rules

- Follow SOLID principles.
- Prefer simple solutions.
- Keep files small and maintainable.
- Avoid unnecessary abstractions.
- Avoid unnecessary comments.
- Use clear naming.

Backend Rules

- Controllers must remain thin.
- Business logic belongs in Application layer.
- Domain layer must not depend on Infrastructure.
- Use DTOs for API contracts.
- Use FluentValidation where appropriate.

Frontend Rules

- Prefer Angular Signals.
- Use standalone components.
- Use RxJS only when needed.
- Keep UI components small.

Database

Local PostgreSQL:
Host=localhost
Port=5432
Database=gitquest

Git Rules

- Commit after every completed feature.
- Commit after every migration.
- Commit after every bug fix.
- Use conventional commits.

Examples

feat: add authentication module
feat: create skill tree entities
fix: resolve JWT validation issue
refactor: simplify XP calculation service
docs: update architecture notes

Workflow

1. Analyze task.
2. Create plan.
3. Implement.
4. Build.
5. Fix errors.
6. Commit.