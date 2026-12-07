# 05-update-documentation: update-documentation

Update `src/BrevoDotNet/README.md`: change the `targetFramework` value documented in the openapi-generator-cli regeneration command/properties section from `net8.0` to `net10.0`, and add a short compatibility/migration note (supported target framework, required SDK version) consistent with the README's existing structure.

**Done when**: README reflects net10.0 as the target framework and documents the SDK requirement; no stale net8.0 references remain in the regeneration instructions.
