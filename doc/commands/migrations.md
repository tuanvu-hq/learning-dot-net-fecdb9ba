# Migrations

```sh
dotnet ef migrations add Initial --project src/ContractsManager.Infrastructure/ContractsManager.Infrastructure.csproj --startup-project src/ContractsManager.UI/ContractsManager.UI.csproj

dotnet ef database update --project src/ContractsManager.Infrastructure/ContractsManager.Infrastructure.csproj --startup-project src/ContractsManager.UI/ContractsManager.UI.csproj
```

## Enable Assets

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <!-- ... -->

  <ItemGroup>
    <None Update="Assets\*.json">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </None>
  </ItemGroup>

</Project>
```

```sh
dotnet ef migrations add SeedData --project src/ContractsManager.Infrastructure/ContractsManager.Infrastructure.csproj --startup-project src/ContractsManager.UI/ContractsManager.UI.csproj

dotnet ef database update --project src/ContractsManager.Infrastructure/ContractsManager.Infrastructure.csproj --startup-project src/ContractsManager.UI/ContractsManager.UI.csproj
```

# Troubleshooting

```sh
dotnet list package --include-transitive | grep -i entityframework
dotnet list package --include-transitive | grep -i rotativa
dotnet list package --include-transitive | grep -i serilog
```
