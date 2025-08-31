# Blog

Aplicação de blog desenvolvida em **C# .NET 9** que permite registrar usuários, autenticar e gerir postagens de forma simples. O projeto segue o padrão **CQRS**, utiliza **Entity Framework Core** e envia notificações em tempo real via **SignalR** ultilizando banco de dados **SQL Server**.

---

## Estrutura do Projeto

```text
SimpleBlog/
├── Abstractions/
│   ├── InputOutput/
│   └── Interfaces/
├── Application/
│   ├── AutoMapper/
│   ├── Features/
│   │   ├── Auth/
│   │   └── Posts/
│   ├── Services/
│   └── Uteis/
├── Domain/
│   ├── Constants/
│   ├── Entities/
│   ├── Enums/
│   └── Extensions/
├── Infrastructure/
│   ├── Repositories/
│   ├── Migrations/
│   └── BlogDbContext.cs
├── Api/
│   └── Controllers/ e Program.cs
└── Test/
    └── Features/
        ├── Auth/
        └── Posts/
```

---

##  Lições aprendidas

### 1. Orientação a Objetos

**Herança múltipla**: C# não permite herança de múltiplas classes. Para compor comportamentos, utiliza-se a implementação de várias interfaces. Exemplo: os *command handlers* herdam de `IRequestHandler`, mas recebem outras funcionalidades através de interfaces injetadas (como `IPostRepository` e `IAuthService`).

**Polimorfismo**: é a capacidade de tratar diferentes implementações através de uma mesma interface. No projeto, `IPostRepository` é usado pelos handlers enquanto a implementação concreta `PostRepository` é definida na camada de infraestrutura, permitindo substituição e testes com `Moq`.

### 2. SOLID

**Responsabilidade Única (SRP)**: cada handler possui um único objetivo. Por exemplo, `DeletePostCommandHandler` cuida exclusivamente da remoção de postagens.

**Inversão de Dependência (DIP)**: os handlers dependem de abstrações, não de implementações concretas. `CreatePostCommandHandlerr` recebe interfaces como `IPostRepository` e `IAuthService`, facilitando substituição e testes.

### 3. Entity Framework (EF)

O EF mapeia entidades para tabelas do banco através do `BlogDbContext` e das configurações em `Infrastructure/Repositories`. Consultas podem ser otimizadas com métodos como `AsNoTracking`, utilizado em `PostRepository.GetAllAsync` para evitar o *tracking* desnecessário de entidades.

### 4. WebSockets

WebSockets permitem comunicação persistente entre cliente e servidor. No projeto, `CreatePostCommandHandlerr` usa `IHubContext<SignalRHubService>` para avisar todos os clientes quando uma nova postagem é criada, diferindo das requisições HTTP tradicionais que são desconectadas após a resposta. Considerações de segurança incluem autenticação dos usuários conectados e validação das mensagens enviadas.

### 5. Arquitetura

Arquiteturas **monolíticas** concentram toda a aplicação em um único deploy; **microsserviços** fragmentam em serviços independentes. Este projeto adota a arquitetura monolítica organizada por camadas, adequada para escopo reduzido e simplicidade de manutenção. Para aplicações altamente escaláveis e distribuídas, microsserviços oferecem melhor isolamento e escalabilidade independente.

---

## Testes

O projeto inclui testes unitários para os principais handlers (`Login`, `Register`, `Create`, `Delete`, `Update` e `GetAll`).

---

## Como Executar

```bash
dotnet test
```
---

## Executando a Aplicação

- Criando o banco de dados (SQL Server via EF Core). Execute os comandos abaixo para aplicar as migrations e criar o banco:
```bash
dotnet ef migrations add init --project Infrastructure --startup-project Api
dotnet ef database update --project Infrastructure --startup-project Api
```
- Executando localmente
```bash
dotnet run
```

-  Executando com Docker
```bash
docker-compose up -d
```
---
