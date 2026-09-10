# CLI Recipe Calorie Manager

Creates, lists, scales and deletes named recipes with ingredients, steps, food groups and calorie totals.

## Implemented behavior and limitations

Creates, lists, scales and deletes named recipes with ingredients, steps, food groups and calorie totals.

In-memory recipes; calorie and scaling behavior are limited to the supplied implementation.

## Technology and architecture

- Language: C#.
- Framework: .NET.
- Application type: Console application.
- Target framework(s): net8.0, net8.0.
- Build system: .NET SDK / MSBuild.

The entry point and supporting classes implement the behavior directly; no separate backend is included.

Entry points: `Prog6221_Project_PT2/Program.cs`.

## Important structure

- `Prog6221_Project_PT2/Prog6221_Project_PT2.csproj`
- `Prog6221_Project_PT2/Prog6221_Project_PT2.sln`
- `Prog6221_Project_PT2_Test/Prog6221_Project_PT2_Test.csproj`
- `Prog6221_Project_PT2/Model/`
- `Prog6221_Project_PT2/Util/`

## Prerequisites and setup

Install a .NET SDK compatible with the target framework listed above.  Clone the repository and run commands from its root.

### Restore dependencies

```powershell
dotnet restore "Prog6221_Project_PT2/Prog6221_Project_PT2.csproj"
```

Declared dependencies:

- `Microsoft.NET.Test.Sdk` 17.10.0
- `xunit` 2.8.1
- `xunit.runner.visualstudio` 2.8.1
- `coverlet.collector` 6.0.2
- `MSTest.TestAdapter` 3.4.2
- `MSTest.TestFramework` 3.4.2

### Build

```powershell
dotnet build "Prog6221_Project_PT2/Prog6221_Project_PT2.csproj"
```

### Tests

```powershell
dotnet test "Prog6221_Project_PT2_Test/Prog6221_Project_PT2_Test.csproj"
```

### Run

```powershell
dotnet run --project "Prog6221_Project_PT2/Prog6221_Project_PT2.csproj" --no-launch-profile
```

## Environment and local configuration

No required environment variables are read by the implemented code.

Example (PowerShell):

```powershell
# No secret configuration required for this sample.
```

## Database, datasets and external systems

No external dataset or database is required; sample data is defined in source.

## Verification

Build and tests passed. Verified on Windows on 2026-09-10 using the declared project files. Existing tests passed: 2 MSTest calorie-threshold cases.

## Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.
