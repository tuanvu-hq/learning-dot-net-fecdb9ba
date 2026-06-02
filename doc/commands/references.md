# References

## src

```sh
# Infrastructure
dotnet add src/ContractsManager.Infrastructure/ContractsManager.Infrastructure.csproj reference src/ContractsManager.Core/ContractsManager.Core.csproj

# UI
dotnet add src/ContractsManager.UI/ContractsManager.UI.csproj reference src/ContractsManager.Core/ContractsManager.Core.csproj
dotnet add src/ContractsManager.UI/ContractsManager.UI.csproj reference src/ContractsManager.Infrastructure/ContractsManager.Infrastructure.csproj
```

```sh
dotnet add tests/ContractsManager.ServiceTest/ContractsManager.ServiceTest.csproj reference src/ContractsManager.Core/ContractsManager.Core.csproj
dotnet add tests/ContractsManager.ServiceTest/ContractsManager.ServiceTest.csproj reference src/ContractsManager.Infrastructure/ContractsManager.Infrastructure.csproj
```

## tests

```sh

```
