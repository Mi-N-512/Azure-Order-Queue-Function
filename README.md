# Cloud Order Queue Function

Accepts an order query parameter and adds it to an Azure Storage queue.

## Implemented behavior and limitations

Accepts an order query parameter and adds it to an Azure Storage queue.

Requires Azure Storage; no downstream order consumer is included. Live database/storage workflows were not exercised because external services and local credentials were not supplied.

## Technology and architecture

- Language: C#.
- Framework: Azure Functions v4.
- Application type: HTTP-triggered cloud function.
- Target framework(s): net8.0.
- Build system: .NET SDK / MSBuild.

The entry point and supporting classes implement the behavior directly; no separate backend is included.

Entry points: `Function1.cs`.

## Important structure

- `FunctionToQueue.csproj`
- `FunctionToQueue.sln`

## Prerequisites and setup

Install a .NET SDK compatible with the target framework listed above.  Clone the repository and run commands from its root.

### Restore dependencies

```powershell
dotnet restore "FunctionToQueue.csproj"
```

Declared dependencies:

- `Azure.Storage.Queues` 12.20.0
- `Microsoft.NET.Sdk.Functions` 4.4.1

### Build

```powershell
dotnet build "FunctionToQueue.csproj"
```

### Tests

No automated test project is included. A successful build is not a functional test.

### Run

```powershell
func start
```

## Environment and local configuration

- `AzureWebJobsStorage`: supply a local value.

Copy `local.settings.example.json` to `local.settings.json` in the function project directory, then set your own `Values.AzureWebJobsStorage` and the worker runtime. Install Azure Functions Core Tools v4.

Configuration files: `local.settings.example.json`. Replace placeholder values locally; use environment variables for secret values. ASP.NET Core maps double underscores in environment variable names to nested configuration keys.

Example (PowerShell):

```powershell
$env:AzureWebJobsStorage = "REPLACE_WITH_LOCAL_CONFIGURATION"
```

## Database, datasets and external systems

No external dataset or database is required; sample data is defined in source.

Azure integration requires the configured storage account/resources. Storage functions and queue/table code create resources only where their source explicitly calls CreateIfNotExists. Azure Files shares must already exist. No production services were invoked during verification.

## Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

## Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.
