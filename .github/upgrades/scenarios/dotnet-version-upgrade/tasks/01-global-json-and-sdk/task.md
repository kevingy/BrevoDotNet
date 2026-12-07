# 01-global-json-and-sdk: global-json-and-sdk

Update `global.json` SDK version policy to a .NET 10 SDK baseline, keeping `rollForward: latestFeature` consistent with the team's preference (recorded in `.github/copilot-instructions.md`) to rely on tests/CI rather than strict SDK pinning. Validate the installed SDK (10.0.302 confirmed available) satisfies the new baseline.

**Done when**: `global.json` references a 10.x SDK version with `rollForward: latestFeature`, and `dotnet --version` resolves against it without error.
