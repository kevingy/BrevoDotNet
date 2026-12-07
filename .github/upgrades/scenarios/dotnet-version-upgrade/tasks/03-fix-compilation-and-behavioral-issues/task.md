# 03-fix-compilation-and-behavioral-issues: fix-compilation-and-behavioral-issues

Address the API compatibility issues surfaced by the assessment: 3 source-incompatible usages (`TimeSpan.FromMilliseconds`/`FromSeconds` overload resolution, `AddHttpClient` extension ambiguity) and review behavioral-change hotspots (`System.Uri`, `HttpContent` handling — ~1500 flagged occurrences, mostly test assertions and client code) for correctness under net10.0. Build the full solution and resolve all compilation errors and warnings introduced by the retarget.

**Done when**: `dotnet build` on the full solution succeeds with 0 errors and 0 new warnings.
