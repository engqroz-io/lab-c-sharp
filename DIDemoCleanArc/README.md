# DIDemoCleanArc

## Overview

This demo shows a small Clean Architecture / Dependency Injection example in C#.
It demonstrates how a console application can use DI to build an application layer, a domain layer, and an infrastructure layer with loose coupling.

## What it does

- Prompts the user for a name.
- Uses a `GreetUserUseCase` to generate a greeting message.
- Logs the greeting through an `IGreetingLogger` implementation.
- Prints the greeting back to the console.

## Architecture

The solution is organized into separate layers:

- `Program.cs` - configures services, builds the DI container, and runs the use case.
- `src/Application` - contains the use case `GreetUserUseCase` and application ports.
- `src/Domain` - defines the domain entity `Greeting` and the `IGreetingService` interface.
- `src/Infraestructure` - contains infrastructure implementations:
  - `Logging/ConsoleGreetingLogger.cs` logs greeting details to the console.
  - `Services/GreetingServiceFactory.cs` chooses between formal and informal greeting services.
  - `Services/FormalGreetingService.cs` returns a formal greeting.
  - `Services/InformalGreetingService.cs` returns a casual greeting.

## Dependency Injection

The DI container is configured in `Program.cs`:

- `IGreetingLogger` is registered as a singleton with `ConsoleGreetingLogger`.
- `IGreetingService` is registered as a scoped service using `GreetingServiceFactory.Create(useFormal)`.
- `GreetUserUseCase` is registered as a scoped service.

The factory currently sets `useFormal = true`, so the demo uses `FormalGreetingService` by default.

## Run the demo

1. Open the project folder in your terminal.
2. Run `dotnet run`.
3. Enter a name when prompted.
4. The app prints a greeting and logs the greeting details.

## Useful commands
```bash
# Add package NuGet to dependency injection
dotnet add package Microsoft.Extensions.DependencyInjection
```


---

# DIDemoCleanArc

## Visão geral

Esta demo mostra um pequeno exemplo de Clean Architecture e Injeção de Dependência em C#.
Demonstra como uma aplicação de console pode usar DI para montar uma camada de aplicação, uma camada de domínio e uma camada de infraestrutura com baixo acoplamento.

## O que faz

- Solicita ao usuário um nome.
- Usa `GreetUserUseCase` para gerar uma mensagem de saudação.
- Registra a saudação por meio de uma implementação de `IGreetingLogger`.
- Exibe a saudação no console.

## Arquitetura

A solução está organizada em camadas separadas:

- `Program.cs` - configura serviços, constrói o container DI e executa o caso de uso.
- `src/Application` - contém o caso de uso `GreetUserUseCase` e portas da aplicação.
- `src/Domain` - define a entidade de domínio `Greeting` e a interface `IGreetingService`.
- `src/Infraestructure` - contém implementações de infraestrutura:
  - `Logging/ConsoleGreetingLogger.cs` registra os detalhes da saudação no console.
  - `Services/GreetingServiceFactory.cs` escolhe entre os serviços de saudação formal e informal.
  - `Services/FormalGreetingService.cs` retorna uma saudação formal.
  - `Services/InformalGreetingService.cs` retorna uma saudação informal.

## Injeção de Dependência

O container DI é configurado em `Program.cs`:

- `IGreetingLogger` é registrado como singleton com `ConsoleGreetingLogger`.
- `IGreetingService` é registrado como serviço scoped usando `GreetingServiceFactory.Create(useFormal)`.
- `GreetUserUseCase` é registrado como serviço scoped.

A fábrica define atualmente `useFormal = true`, portanto a demo usa `FormalGreetingService` por padrão.

## Executar a demo

1. Abra a pasta do projeto no terminal.
2. Execute `dotnet run`.
3. Digite um nome quando solicitado.
4. O aplicativo exibe a saudação e registra os detalhes no console.

## Comandos úteis
```bash
# Adicionar pacote NuGet para injeção de dependência
dotnet add package Microsoft.Extensions.DependencyInjection
```