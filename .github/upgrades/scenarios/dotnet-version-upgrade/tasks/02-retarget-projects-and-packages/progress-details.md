# Progress: 02-retarget-projects-and-packages

## Changes
- `src/BrevoDotNet/BrevoDotNet.csproj`:
  - `TargetFramework`: net8.0 → net10.0
  - `Microsoft.Extensions.Http`: 8.0.0 → 11.0.0
  - `Microsoft.Extensions.Hosting`: 8.0.0 → 11.0.0
  - `Microsoft.Extensions.Http.Polly`: 8.0.8 → 11.0.0
  - `Microsoft.Net.Http.Headers`: 8.0.8 → 10.0.15
  - `Microsoft.SourceLink.GitHub`: 8.0.0 → 11.0.100
- `src/BrevoDotNet.Test/BrevoDotNet.Test.csproj`:
  - `TargetFramework`: net8.0 → net10.0
  - `Microsoft.NET.Test.Sdk`: 17.12.0 → 18.12.0
  - `xunit`: 2.9.2 → 2.9.3 (deprecated-version warning resolved; stayed on xunit v2 line for compatibility with existing test code/attributes)
  - `xunit.runner.visualstudio`: 2.8.2 → 4.0.2

## Decisions
- Single-target net10.0 (no dual-targeting) per plan rationale.
- All package versions resolved via `get_supported_package_version` tool (authoritative source for target-framework-compatible versions), not assumed from assessment table alone.

## Validation
- `dotnet restore`: succeeded, no NU1xxx conflicts.
- `dotnet build` (full solution): succeeded, no errors.
- Full warning review deferred to task 03 (fix-compilation-and-behavioral-issues) per plan, but no new build errors introduced by this retarget.
