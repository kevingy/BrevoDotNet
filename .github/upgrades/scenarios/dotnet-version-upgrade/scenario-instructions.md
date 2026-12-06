# .NET Version Upgrade: net8.0 → net10.0

## Strategy
Single-pass upgrade of both projects (net8.0 → net10.0), single-target (no dual-targeting) — small 2-project solution with no blocking issues.

## Preferences
- **Flow Mode**: Automatic
- **Commit Strategy**: After Each Task
- **Target Framework**: net10.0 (LTS)

## Context
- This is "Step C" of a prior multi-step modernization plan. Steps A and B (transactional email endpoint/auth fixes, README updates, additive auth header support, contract-style regression tests) are already complete and committed.
- Team preference (recorded in `.github/copilot-instructions.md`): rely on unit tests and CI/CD quality gates rather than strict SDK pinning — prefer using the latest available .NET SDK within the supported major version. Apply this to `global.json` policy (update baseline to a 10.x SDK, keep `rollForward: latestFeature`).
- Out of scope: full OpenAPI regeneration. Only retarget/update existing generated and hand-written code as needed to compile cleanly on .NET 10.
- Expected test profile after migration: ~1138 tests, 1026 passed, 0 failed, rest skipped (pre-existing not-implemented placeholders).

## Source Control
- **Source Branch**: main
- **Working Branch**: dotnet-version-upgrade
- **Commit Strategy**: After Each Task
- **Branch Sync**: Auto (Merge)
