# Program Integration Test

`Program.cs`

```cs
// enable to auto-generate Program
public partial class Program { }
```

`src/ContractsManager.UI/ContractsManager.UI.csproj`

```xml
<ItemGroup>
  <InternalsVisibleTo Include="..\..\tests\ContractsManager.IntegrationTest\ContractsManager.IntegrationTest.csproj" />
</ItemGroup>
```
