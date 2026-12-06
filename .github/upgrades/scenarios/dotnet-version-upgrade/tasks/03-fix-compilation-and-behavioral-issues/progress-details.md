# Progress: 03-fix-compilation-and-behavioral-issues

## Investigation
- Reviewed assessment-flagged source-incompatible API usages:
  - `TimeSpan.FromMilliseconds` — 1 usage (`RateLimitProvider\`1.cs:35`), compiles cleanly on net10.0 (overload resolution unaffected in this call pattern).
  - `AddHttpClient` — 15 usages (`ServiceCollectionExtensions.cs`, `HostConfiguration.cs`), all compile cleanly; no ambiguity triggered at these call sites on net10.0.
  - `System.Uri` / `HttpContent` ~1500 flagged occurrences are classified by the assessment as **behavioral change**, not source-incompatible — these require runtime test verification, not code changes, and are covered by task 04 (validate-tests).
- Full solution build initially produced 1 warning: CS0612 (obsolete `ISMTPApi.SendTemplateAsync` call) in `SMTPApiTests.cs` — a skipped (`Skip = "not implemented"`) test exercising a pre-existing generated API member marked `[Obsolete]` (deprecated Brevo endpoint, unrelated to the net10.0 retarget).

## Changes
- `src/BrevoDotNet.Test/Api/SMTPApiTests.cs`: wrapped the `SendTemplateAsyncTest` method body in `#pragma warning disable/restore CS0612` with an inline comment explaining the obsolete call is deliberate (test is skipped, API itself is deprecated upstream, not an artifact of the .NET upgrade).

## Validation
- `dotnet build` (full solution): **0 Warning(s), 0 Error(s)**.
- No code changes were required for the `TimeSpan`/`AddHttpClient` source-incompatible findings — they did not manifest as actual compile errors in this codebase under net10.0.
