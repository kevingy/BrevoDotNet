# .NET Version Upgrade: net8.0 → net10.0 — Report

**Scenario:** Migrate BrevoDotNet solution from .NET 8 to .NET 10 (Step C of modernization plan)
**Outcome:** ✅ Fully completed
**Projects affected:** 2 (BrevoDotNet class library, BrevoDotNet.Test xUnit project)
**Tasks:** 5/5 completed

---

## Summary

The BrevoDotNet solution was upgraded from net8.0 to net10.0 (LTS) using a single-pass, single-target strategy (no dual-targeting). This included bumping the `global.json` SDK baseline, retargeting both projects, updating 7 outdated/deprecated NuGet packages, resolving the one new build warning, validating the full test suite, and updating README documentation. The upgrade introduced zero regressions: the full solution builds with 0 errors/0 warnings, and the 1138-test suite passes with the same profile as pre-migration (1026 passed, 0 failed, 112 pre-existing skipped placeholders).

---

## What Changed

### Packages

| Project | Package | Change | From → To |
|---------|---------|--------|-----------|
| BrevoDotNet | Microsoft.Extensions.Http | Updated | 8.0.0 → 11.0.0 |
| BrevoDotNet | Microsoft.Extensions.Hosting | Updated | 8.0.0 → 11.0.0 |
| BrevoDotNet | Microsoft.Extensions.Http.Polly | Updated | 8.0.8 → 11.0.0 |
| BrevoDotNet | Microsoft.Net.Http.Headers | Updated | 8.0.8 → 10.0.15 |
| BrevoDotNet | Microsoft.SourceLink.GitHub | Updated | 8.0.0 → 11.0.100 |
| BrevoDotNet.Test | Microsoft.NET.Test.Sdk | Updated | 17.12.0 → 18.12.0 |
| BrevoDotNet.Test | xunit | Updated (deprecated version) | 2.9.2 → 2.9.3 |
| BrevoDotNet.Test | xunit.runner.visualstudio | Updated | 2.8.2 → 4.0.2 |

All versions resolved via the `get_supported_package_version` tool to guarantee net10.0 compatibility, rather than relying on assessment table values alone.

### Code Modifications

- **Project file changes** — `TargetFramework` changed from `net8.0` to `net10.0` in both `BrevoDotNet.csproj` and `BrevoDotNet.Test.csproj`. Single-target chosen over dual-targeting (net8.0;net10.0) to keep a clean move to the new LTS without added test-matrix maintenance.
- **Build/tooling** — `global.json` SDK baseline bumped from `8.0.100` to `10.0.100`, keeping `rollForward: latestFeature` per the team's recorded preference (rely on tests/CI rather than strict SDK pinning). Verified `dotnet --version` resolves to the newest installed 10.x SDK (10.0.404).
- **Warning suppression** — `src/BrevoDotNet.Test/Api/SMTPApiTests.cs`: added `#pragma warning disable/restore CS0612` around the skipped `SendTemplateAsyncTest` method, which deliberately calls the pre-existing `[Obsolete]`-marked `ISMTPApi.SendTemplateAsync` (a deprecated Brevo API endpoint, unrelated to the .NET upgrade itself).
- **Documentation** — `src/BrevoDotNet/README.md`: updated `targetFramework=net8.0` → `net10.0` in both the openapi-generator-cli regeneration command and the generator config properties dump; added a new "Target framework / SDK compatibility" note.

### Git Commits

| SHA | Message |
|-----|---------|
| `4c699ff` | upgrade(01-global-json-and-sdk): bump global.json SDK baseline to 10.0.100 |
| `438d059` | upgrade(02-retarget-projects-and-packages): retarget to net10.0, update packages |
| `6e00edc` | upgrade(03-fix-compilation-and-behavioral-issues): suppress pre-existing obsolete-API warning in skipped test |
| `adb6c49` | upgrade(04-validate-tests): confirm full test suite passes on net10.0 (1138 total, 1026 passed, 0 failed) |
| `ca18449` | upgrade(05-update-documentation): update README for net10.0 target framework |

---

## Task Breakdown

| Task | Description | Outcome | Content | Details |
|------|-------------|---------|---------|---------|
| `01-global-json-and-sdk` | Update global.json SDK baseline | ✅ Updated to 10.0.100, rollForward latestFeature retained | [task.md](tasks/01-global-json-and-sdk/task.md) | [progress-details.md](tasks/01-global-json-and-sdk/progress-details.md) |
| `02-retarget-projects-and-packages` | Retarget both projects to net10.0, update flagged packages | ✅ Retargeted, 7 packages updated, restore/build clean | [task.md](tasks/02-retarget-projects-and-packages/task.md) | [progress-details.md](tasks/02-retarget-projects-and-packages/progress-details.md) |
| `03-fix-compilation-and-behavioral-issues` | Fix compilation errors/warnings from retarget | ✅ 1 pre-existing obsolete-API warning suppressed; solution builds 0 warnings/0 errors | [task.md](tasks/03-fix-compilation-and-behavioral-issues/task.md) | [progress-details.md](tasks/03-fix-compilation-and-behavioral-issues/progress-details.md) |
| `04-validate-tests` | Run full test suite, confirm no regressions | ✅ 1138 total, 1026 passed, 0 failed, 112 skipped — matches baseline exactly | [task.md](tasks/04-validate-tests/task.md) | [progress-details.md](tasks/04-validate-tests/progress-details.md) |
| `05-update-documentation` | Update README for net10.0 | ✅ README references updated, no stale net8.0 mentions remain | [task.md](tasks/05-update-documentation/task.md) | [progress-details.md](tasks/05-update-documentation/progress-details.md) |

---

## Decisions Made

- **Single-target net10.0 (no dual-targeting)** — net8.0 remains LTS-supported until Nov 2026, but the modernization goal was a clean move to the new LTS; dual-targeting would add ongoing test-matrix overhead not requested by the plan.
- **global.json baseline set to 10.0.100 (not pinned to exact installed patch)** — consistent with the team's recorded preference (`.github/copilot-instructions.md`) to rely on unit tests/CI as quality gates rather than strict SDK pinning; `rollForward: latestFeature` retained.
- **Stayed on xunit v2 line (2.9.3) rather than migrating to xunit v3** — resolves the "deprecated package" flag from the assessment while avoiding a breaking major-version migration not requested in scope.
- **Out of scope: full OpenAPI regeneration** — only the existing generated and hand-written code was retargeted/updated for net10.0 compatibility, per explicit instruction.

---

## Build & Test Results

| Project | Build | Tests | Warnings |
|---------|-------|-------|----------|
| BrevoDotNet | ✅ | — (library) | 0 |
| BrevoDotNet.Test | ✅ | ✅ 1026 passed, 0 failed, 112 skipped (1138 total) | 0 |

---

## Known Gaps & Follow-up Items

No known gaps. All tasks completed successfully, matching the expected post-migration test profile exactly.
