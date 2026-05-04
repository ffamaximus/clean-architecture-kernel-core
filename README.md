# CleanArchitecture.Kernel

Lightweight, dependency-free primitives for implementing Clean Architecture, Domain-Driven Design (DDD) and CQRS in .NET.

## Overview

`CleanArchitecture.Kernel` provides a small, focused set of abstractions that make it easier to model domain-centered applications without pulling in infrastructure or framework dependencies.

Key goals:
- Minimal, well-documented primitives
- Framework-agnostic (suitable for web, serverless, desktop, or worker apps)
- No runtime dependencies
- Compatible with .NET 8 and later

Included primitives:

- `Result` / `Result<T>`
- `Entity<TId>`
- `AggregateRoot<TId>`
- `ValueObject`
- `DomainEvent`
- `ICommand`, `IQuery`
- `ICommandHandler<TCommand>`, `IQueryHandler<TQuery, TResult>`
- `Mediator`

These building blocks are intentionally minimal and designed to be composed into larger architectures (microservices, monoliths, event-driven systems, serverless functions, etc.).

## Installation

Install from NuGet:

```bash
dotnet add package CleanArchitecture.Kernel
```

## Quick examples

Result usage:

```csharp
var result = Result.Ok();
if (result.IsFailure) Console.WriteLine(result.Error);

var userResult = Result<string>.Ok("User created");
```

Entity / AggregateRoot:

```csharp
public class User : Entity<Guid>
{
    public string Email { get; }

    public User(Guid id, string email) : base(id)
    {
        Email = email;
    }
}

public class Order : AggregateRoot<Guid>
{
    public Order(Guid id) : base(id) { }
}
```

Value object:

```csharp
public class Email : ValueObject
{
    public string Value { get; }

    public Email(string value) => Value = value;

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
```

Commands / Queries and handlers:

```csharp
public record CreateUserCommand(string Email) : ICommand;
public record GetUserQuery(Guid Id) : IQuery<User>;

public class CreateUserHandler : ICommandHandler<CreateUserCommand>
{
    public Task<Result> Handle(CreateUserCommand command, CancellationToken ct)
    {
        // Domain logic...
        return Task.FromResult(Result.Ok());
    }
}

public class GetUserHandler : IQueryHandler<GetUserQuery, User>
{
    public Task<Result<User>> Handle(GetUserQuery query, CancellationToken ct)
    {
        var user = new User(query.Id, "test@mail.com");
        return Task.FromResult(Result<User>.Ok(user));
    }
}
```

Mediator usage:

```csharp
var mediator = new Mediator(serviceProvider);
var result = await mediator.Send(new CreateUserCommand("test@mail.com"));
```

## Design principles

- Single-responsibility, small API surface
- No external dependencies or opinionated frameworks
- Predictable behavior and explicit results
- Designed for testability and composition

## Roadmap

- Pipeline behaviors: logging, validation, metrics
- Async domain event dispatcher
- Notification pattern
- Optional integrations (Redis, Kafka, RabbitMQ)
- Source generators to reduce boilerplate

## Contributing

Contributions, issues and pull requests are welcome. Please follow these guidelines:

- Open an issue to discuss non-trivial changes before implementing
- Keep changes small and focused
- Add unit tests for new behavior

## License

MIT License
