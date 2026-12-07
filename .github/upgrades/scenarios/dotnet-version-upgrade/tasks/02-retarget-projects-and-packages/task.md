# 02-retarget-projects-and-packages: retarget-projects-and-packages

Retarget `src/BrevoDotNet/BrevoDotNet.csproj` and `src/BrevoDotNet.Test/BrevoDotNet.Test.csproj` from `net8.0` to `net10.0`. Upgrade the 5 flagged packages to .NET 10-compatible versions: `Microsoft.Extensions.Hosting`, `Microsoft.Extensions.Http`, `Microsoft.Extensions.Http.Polly`, `Microsoft.Net.Http.Headers` (→10.0.15 per assessment), and replace the deprecated `xunit` 2.9.2 package (and its test-runner siblings) with a current supported version. Also bump `Microsoft.SourceLink.GitHub` if a newer compatible version exists.

A single-target (net10.0) approach is used rather than dual-targeting net8.0;net10.0, since net8.0 remains LTS-supported until Nov 2026 but the modernization goal is a clean move to the new LTS; dual-targeting would add ongoing maintenance/test matrix overhead not requested by the plan. (Revisit if the user wants broader runtime consumption support.)

**Done when**: Both `.csproj` files target `net10.0`, flagged packages are updated to compatible versions, and `dotnet restore` succeeds with no conflicts.
