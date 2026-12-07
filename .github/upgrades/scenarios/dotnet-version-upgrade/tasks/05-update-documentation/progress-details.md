# Progress: 05-update-documentation

## Changes
- `src/BrevoDotNet/README.md`:
  - `targetFramework=net8.0` → `targetFramework=net10.0` in the openapi-generator-cli regeneration PowerShell command.
  - `targetFramework: net8.0` → `targetFramework: net10.0` in the generator config properties dump.
  - Added a new "Target framework / SDK compatibility" note under the spec-sync section documenting the net10.0 target, the .NET 10 SDK requirement, and guidance to update both `.csproj` files if the generator's `targetFramework` value changes again.

## Validation
- Searched README for remaining `net8.0` references — none found.
