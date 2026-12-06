# 04-validate-tests: validate-tests

Run the full `BrevoDotNet.Test` suite (~1138 tests) and confirm no regressions versus the pre-migration baseline (1026 passed, 0 failed, remainder skipped as pre-existing not-implemented placeholders). Investigate and fix any newly failing tests caused by the target framework or package changes.

**Done when**: Test run shows 0 failed, pass/skip counts match (or improve on) the pre-migration baseline.
