# Packages

## src

```sh
# Core
dotnet add src/ContractsManager.Core/ContractsManager.Core.csproj package CsvHelper
dotnet add src/ContractsManager.Core/ContractsManager.Core.csproj package EPPlus
dotnet add src/ContractsManager.Core/ContractsManager.Core.csproj package Microsoft.AspNetCore.Identity
dotnet add src/ContractsManager.Core/ContractsManager.Core.csproj package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add src/ContractsManager.Core/ContractsManager.Core.csproj package Microsoft.AspNetCore.Mvc.DataAnnotations
dotnet add src/ContractsManager.Core/ContractsManager.Core.csproj package Microsoft.AspNetCorel.Mvc.ViewFeatures
dotnet add src/ContractsManager.Core/ContractsManager.Core.csproj package Newtonsoft.Json
dotnet add src/ContractsManager.Core/ContractsManager.Core.csproj package Serilog
dotnet add src/ContractsManager.Core/ContractsManager.Core.csproj package Serilog.Extensions.Hosting
dotnet add src/ContractsManager.Core/ContractsManager.Core.csproj package SerilogTimings

# Infrastructure
dotnet add src/ContractsManager.Infrastructure/ContractsManager.Infrastructure.csproj package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add src/ContractsManager.Infrastructure/ContractsManager.Infrastructure.csproj package Microsoft.EntityFrameworkCore
dotnet add src/ContractsManager.Infrastructure/ContractsManager.Infrastructure.csproj package Microsoft.EntityFrameworkCore.SqlServer
dotnet add src/ContractsManager.Infrastructure/ContractsManager.Infrastructure.csproj package Newtonsoft.Json

# UI
dotnet add src/ContractsManager.UI/ContractsManager.UI.csproj package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add src/ContractsManager.UI/ContractsManager.UI.csproj package Microsoft.EntityFrameworkCore
dotnet add src/ContractsManager.UI/ContractsManager.UI.csproj package Microsoft.EntityFrameworkCore.Design
dotnet add src/ContractsManager.UI/ContractsManager.UI.csproj package Microsoft.EntityFrameworkCore.SqlServer
dotnet add src/ContractsManager.UI/ContractsManager.UI.csproj package Microsoft.EntityFrameworkCore.Tools
dotnet add src/ContractsManager.UI/ContractsManager.UI.csproj package Microsoft.VisualStudio.Web.CodeGeneration.Design
dotnet add src/ContractsManager.UI/ContractsManager.UI.csproj package Rotativa.AspNetCore
dotnet add src/ContractsManager.UI/ContractsManager.UI.csproj package Scalar.AspNetCore
dotnet add src/ContractsManager.UI/ContractsManager.UI.csproj package Serilog
dotnet add src/ContractsManager.UI/ContractsManager.UI.csproj package Serilog.AspNetCore
dotnet add src/ContractsManager.UI/ContractsManager.UI.csproj package Serilog.Sinks.MSSqlServer
dotnet add src/ContractsManager.UI/ContractsManager.UI.csproj package Serilog.Sinks.Seq
```

## tests

```sh
# ControllerTest
dotnet add tests/ContractsManager.ControllerTest/ContractsManager.ControllerTest.csproj package AutoFixture
dotnet add tests/ContractsManager.ControllerTest/ContractsManager.ControllerTest.csproj package FluentAssertions
dotnet add tests/ContractsManager.ControllerTest/ContractsManager.ControllerTest.csproj package Moq

# IntegrationTest
dotnet add tests/ContractsManager.IntegrationTest/ContractsManager.IntegrationTest.csproj package AutoFixture
dotnet add tests/ContractsManager.IntegrationTest/ContractsManager.IntegrationTest.csproj package FluentAssertions
dotnet add tests/ContractsManager.IntegrationTest/ContractsManager.IntegrationTest.csproj package FluentAssertions.Web
dotnet add tests/ContractsManager.IntegrationTest/ContractsManager.IntegrationTest.csproj package Moq
dotnet add tests/ContractsManager.IntegrationTest/ContractsManager.IntegrationTest.csproj package Fizzler
dotnet add tests/ContractsManager.IntegrationTest/ContractsManager.IntegrationTest.csproj package Fizzler.Systems.HtmlAgilityPack
dotnet add tests/ContractsManager.IntegrationTest/ContractsManager.IntegrationTest.csproj package Microsoft.AspNetCore.Mvc.Testing
dotnet add tests/ContractsManager.IntegrationTest/ContractsManager.IntegrationTest.csproj package Microsoft.EntityFrameworkCore.InMemory

# ServiceTest
dotnet add tests/ContractsManager.ServiceTest/ContractsManager.ServiceTest.csproj package AutoFixture
dotnet add tests/ContractsManager.ServiceTest/ContractsManager.ServiceTest.csproj package EntityFrameworkCoreMock.Moq
dotnet add tests/ContractsManager.ServiceTest/ContractsManager.ServiceTest.csproj package FluentAssertions
dotnet add tests/ContractsManager.ServiceTest/ContractsManager.ServiceTest.csproj package Moq
```
