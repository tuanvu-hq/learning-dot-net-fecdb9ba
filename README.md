# learning-dot-net-fecdb9ba

A learning repository for building .NET web applications. This project implements Clean Architecture, MVC, and identity security instead of using a standard monolithic design.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

## Setup & Running

1. **Start the Infrastructure:** Ensure Docker Desktop is running, then spin up the containerized database layer.

```bash
docker compose up -d
```

2. **Run the Application:** Execute the main project directly using the .NET CLI.

```bash
dotnet run --project src/ContractsManager.UI/ContractsManager.UI.csproj
```

## Key Concept Tracking (What I Learned)

| Core Focus Area                 | Core Framework Concepts / Technical Implementations                                                                 |
| :------------------------------ | :------------------------------------------------------------------------------------------------------------------ |
| **Model-View-Controller (MVC)** | Controllers & Actions, Routing, Views & Tag Helpers, Model Binding & Validation                                     |
| **Clean Architecture**          | Separation of Concerns (Core, Application, Infrastructure, Web), Dependency Injection (DI), Interface-driven Design |
| **Security**                    | Authentication & Authorization, Middleware (HTTPS, CORS), Data Protection                                           |
