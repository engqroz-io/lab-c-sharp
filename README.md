# lab-c-sharp

---

## 🇧🇷 Português / 🇺🇸 English

### Coleção de projetos e implementações em C# demonstrando conceitos de arquitetura, padrões de design e melhores práticas de desenvolvimento.

### Collection of C# projects and implementations demonstrating architecture concepts, design patterns, and development best practices.

---

## 📚 Tabela de Conteúdo / Table of Contents

### 🎮 Design Patterns with Games
#### Coleção de implementações de padrões de design utilizando temas de jogos populares.
#### Collection of design pattern implementations using popular game themes.

- **[Design Patterns with Games](design-patterns-with-games/README.md)** - Visão geral da coleção de padrões / Overview of the design patterns collection
  - **[Abstract Factory Pattern](design-patterns-with-games/creational_patterns/abstract-factory/README.md)** - Tema StarCraft (Protoss, Terran, Zerg) / StarCraft theme (Protoss, Terran, Zerg)
  - **[Factory Method Pattern](design-patterns-with-games/creational_patterns/factory-method/README.md)** - Tema Mortal Kombat / Mortal Kombat theme

### 🏗️ Arquitetura e Injeção de Dependência / Architecture and Dependency Injection
#### Exemplos práticos de arquitetura limpa e injeção de dependência.
#### Practical examples of clean architecture and dependency injection.

- **[Clean Architecture & DI Demo](DIDemoCleanArc/README.md)** - Demonstração de Clean Architecture com Dependency Injection / Clean Architecture demonstration with Dependency Injection

---

## 🛠️ Comandos Úteis / Useful Commands

### Criar Novos projetos / Create New Projects
```bash
dotnew new console -n {ProjectName}
```

### Criar Novos Arquivos / Create New Files
```bash
# Criar uma nova classe / Create a new class
dotnet new class -n {ClassName}

# Criar uma nova interface / Create a new interface
dotnet new interface -n {InterfaceName}
```

### Gerenciar Dependências / Manage Dependencies
```bash
# Adicionar pacote NuGet para injeção de dependência / Add NuGet package for dependency injection
dotnet add package Microsoft.Extensions.DependencyInjection
```

---

## 📂 Estrutura do Repositório / Repository Structure

```
lab-c#/
│
├── README.md (este arquivo / this file)
│
├── design-patterns-with-games/
│   ├── README.md
│   └── creational_patterns/
│       ├── abstract-factory/
│       │   └── README.md
│       └── factory-method/
│           └── README.md
│
└── DIDemoCleanArc/
    └── README.md
```

