# Progress: 01-global-json-and-sdk

## Changes
- `global.json`: updated `sdk.version` from `8.0.100` to `10.0.100`, kept `rollForward: latestFeature`.

## Validation
- `dotnet --version` resolved to `10.0.404` (highest installed 10.x SDK, consistent with `rollForward: latestFeature` and the team preference to avoid strict SDK pinning).
- Installed SDKs confirmed: 6.0.202, 8.0.421, 8.0.422, 8.0.423, 10.0.302 (plus 10.0.404 resolved by roll-forward).

## Notes
No code changes required for this task; purely global.json SDK baseline update.
