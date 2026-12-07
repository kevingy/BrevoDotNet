# .NET Version Upgrade Plan

## Overview

**Target**: Upgrade BrevoDotNet solution from net8.0 to net10.0 (LTS)
**Scope**: 2 projects (class library + xUnit test project), ~113k LOC total, low difficulty per assessment

## Tasks

### 01-global-json-and-sdk

Update `global.json` SDK version policy to a .NET 10 SDK baseline, keeping `rollForward: latestFeature` consistent with the team's preference (recorded in `.github/copilot-instructions.md`) to rely on tests/CI rather than strict SDK pinning. Validate the installed SDK (10.0.302 confirmed available) satisfies the new baseline.

**Done when**: `global.json` references a 10.x SDK version with `rollForward: latestFeature`, and `dotnet --version` resolves against it without error.

---

### 02-retarget-projects-and-packages

Retarget `src/BrevoDotNet/BrevoDotNet.csproj` and `src/BrevoDotNet.Test/BrevoDotNet.Test.csproj` from `net8.0` to `net10.0`. Upgrade the 5 flagged packages to .NET 10-compatible versions: `Microsoft.Extensions.Hosting`, `Microsoft.Extensions.Http`, `Microsoft.Extensions.Http.Polly`, `Microsoft.Net.Http.Headers` (→10.0.15 per assessment), and replace the deprecated `xunit` 2.9.2 package (and its test-runner siblings) with a current supported version. Also bump `Microsoft.SourceLink.GitHub` if a newer compatible version exists.

A single-target (net10.0) approach is used rather than dual-targeting net8.0;net10.0, since net8.0 remains LTS-supported until Nov 2026 but the modernization goal is a clean move to the new LTS; dual-targeting would add ongoing maintenance/test matrix overhead not requested by the plan. (Revisit if the user wants broader runtime consumption support.)

**Done when**: Both `.csproj` files target `net10.0`, flagged packages are updated to compatible versions, and `dotnet restore` succeeds with no conflicts.

---

### 03-fix-compilation-and-behavioral-issues

Address the API compatibility issues surfaced by the assessment: 3 source-incompatible usages (`TimeSpan.FromMilliseconds`/`FromSeconds` overload resolution, `AddHttpClient` extension ambiguity) and review behavioral-change hotspots (`System.Uri`, `HttpContent` handling — ~1500 flagged occurrences, mostly test assertions and client code) for correctness under net10.0. Build the full solution and resolve all compilation errors and warnings introduced by the retarget.

**Done when**: `dotnet build` on the full solution succeeds with 0 errors and 0 new warnings.

---

### 04-validate-tests

Run the full `BrevoDotNet.Test` suite (~1138 tests) and confirm no regressions versus the pre-migration baseline (1026 passed, 0 failed, remainder skipped as pre-existing not-implemented placeholders). Investigate and fix any newly failing tests caused by the target framework or package changes.

**Done when**: Test run shows 0 failed, pass/skip counts match (or improve on) the pre-migration baseline.

---

### 05-update-documentation

Update `src/BrevoDotNet/README.md`: change the `targetFramework` value documented in the openapi-generator-cli regeneration command/properties section from `net8.0` to `net10.0`, and add a short compatibility/migration note (supported target framework, required SDK version) consistent with the README's existing structure.

**Done when**: README reflects net10.0 as the target framework and documents the SDK requirement; no stale net8.0 references remain in the regeneration instructions.
