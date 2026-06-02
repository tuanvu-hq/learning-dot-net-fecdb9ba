# slnx

```sh
# create
dotnet new sln -n learning-dot-net-fecdb9ba

# add src
dotnet sln add src/ContractsManager.Core/ContractsManager.Core.csproj
dotnet sln add src/ContractsManager.Infrastructure/ContractsManager.Infrastructure.csproj
dotnet sln add src/ContractsManager.UI/ContractsManager.UI.csproj

# add tests
dotnet sln add tests/ContractsManager.ControllerTest/ControllerTest.csproj
dotnet sln add tests/ContractsManager.IntegrationTest/IntegrationTest.csproj
dotnet sln add tests/ContractsManager.ServiceTest/ServiceTest.csproj
```
