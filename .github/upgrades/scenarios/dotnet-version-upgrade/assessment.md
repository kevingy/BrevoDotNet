# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
  - [Binding Redirect Configuration](#binding-redirect-configuration)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [src\BrevoDotNet.Test\BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj)
  - [src\BrevoDotNet\BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 2 | All require upgrade |
| Total NuGet Packages | 53 | 5 need upgrade |
| Total Code Files | 402 |  |
| Total Code Files with Incidents | 25 |  |
| Total Lines of Code | 113100 |  |
| Total Number of Issues | 1517 |  |
| Estimated LOC to modify | 1510+ | at least 1.3% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [src\BrevoDotNet.Test\BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | net8.0 | 🟢 Low | 1 | 69 | 0 | 69+ | DotNetCoreApp, Sdk Style = True |
| [src\BrevoDotNet\BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj) | net8.0 | 🟢 Low | 4 | 1441 | 0 | 1441+ | ClassLibrary, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 48 | 90.6% |
| ⚠️ Incompatible | 1 | 1.9% |
| 🔄 Upgrade Recommended | 4 | 7.5% |
| ***Total NuGet Packages*** | ***53*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 3 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 1507 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 79567 |  |
| ***Total APIs Analyzed*** | ***81077*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| Microsoft.Build.Tasks.Git | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj) | ✅Compatible |
| Microsoft.CodeCoverage | 17.12.0 |  | [BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.Abstractions | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.Binder | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.CommandLine | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.EnvironmentVariables | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.FileExtensions | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.Json | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.UserSecrets | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.DependencyInjection | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.DependencyInjection.Abstractions | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Diagnostics | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Diagnostics.Abstractions | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.FileProviders.Abstractions | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.FileProviders.Physical | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.FileSystemGlobbing | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Hosting | 8.0.0 | 10.0.15 | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Hosting.Abstractions | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Http | 8.0.0 | 10.0.15 | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Http.Polly | 8.0.8 | 10.0.15 | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | NuGet package upgrade is recommended |
| Microsoft.Extensions.Logging | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Abstractions | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Configuration | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Console | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Debug | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.EventLog | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.EventSource | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Options | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Options.ConfigurationExtensions | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Extensions.Primitives | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.Net.Http.Headers | 8.0.8 | 10.0.15 | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | NuGet package upgrade is recommended |
| Microsoft.NET.Test.Sdk | 17.12.0 |  | [BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.SourceLink.Common | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj) | ✅Compatible |
| Microsoft.SourceLink.GitHub | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj) | ✅Compatible |
| Microsoft.TestPlatform.ObjectModel | 17.12.0 |  | [BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Microsoft.TestPlatform.TestHost | 17.12.0 |  | [BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Newtonsoft.Json | 13.0.1 |  | [BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Polly | 7.2.4 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| Polly.Extensions.Http | 3.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| System.Diagnostics.DiagnosticSource | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| System.Diagnostics.EventLog | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| System.Reflection.Metadata | 1.6.0 |  | [BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| System.Text.Encodings.Web | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| System.Text.Json | 8.0.0 |  | [BrevoDotNet.csproj](#srcbrevodotnetbrevodotnetcsproj)<br/>[BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| xunit | 2.9.2 |  | [BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ⚠️NuGet package is deprecated |
| xunit.abstractions | 2.0.3 |  | [BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| xunit.analyzers | 1.16.0 |  | [BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| xunit.assert | 2.9.2 |  | [BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| xunit.core | 2.9.2 |  | [BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| xunit.extensibility.core | 2.9.2 |  | [BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| xunit.extensibility.execution | 2.9.2 |  | [BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |
| xunit.runner.visualstudio | 2.8.2 |  | [BrevoDotNet.Test.csproj](#srcbrevodotnettestbrevodotnettestcsproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Uri | 934 | 61.9% | Behavioral Change |
| T:System.Net.Http.HttpContent | 342 | 22.6% | Behavioral Change |
| P:System.Uri.AbsolutePath | 224 | 14.8% | Behavioral Change |
| M:System.Uri.#ctor(System.String) | 5 | 0.3% | Behavioral Change |
| M:System.TimeSpan.FromMilliseconds(System.Double) | 2 | 0.1% | Source Incompatible |
| M:Microsoft.Extensions.DependencyInjection.HttpClientFactoryServiceCollectionExtensions.AddHttpClient(Microsoft.Extensions.DependencyInjection.IServiceCollection) | 2 | 0.1% | Behavioral Change |
| M:System.TimeSpan.FromSeconds(System.Double) | 1 | 0.1% | Source Incompatible |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;BrevoDotNet.csproj</b><br/><small>net8.0</small>"]
    P2["<b>📦&nbsp;BrevoDotNet.Test.csproj</b><br/><small>net8.0</small>"]
    P2 --> P1
    click P1 "#srcbrevodotnetbrevodotnetcsproj"
    click P2 "#srcbrevodotnettestbrevodotnettestcsproj"

```

## Project Details

<a id="srcbrevodotnettestbrevodotnettestcsproj"></a>
### src\BrevoDotNet.Test\BrevoDotNet.Test.csproj

#### Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 193
- **Number of Files with Incidents**: 5
- **Lines of Code**: 20033
- **Estimated LOC to modify**: 69+ (at least 0.3% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["BrevoDotNet.Test.csproj"]
        MAIN["<b>📦&nbsp;BrevoDotNet.Test.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#srcbrevodotnettestbrevodotnettestcsproj"
    end
    subgraph downstream["Dependencies (1"]
        P1["<b>📦&nbsp;BrevoDotNet.csproj</b><br/><small>net8.0</small>"]
        click P1 "#srcbrevodotnetbrevodotnetcsproj"
    end
    MAIN --> P1

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 1 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 68 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 5991 |  |
| ***Total APIs Analyzed*** | ***6060*** |  |

<a id="srcbrevodotnetbrevodotnetcsproj"></a>
### src\BrevoDotNet\BrevoDotNet.csproj

#### Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 1
- **Number of Files**: 211
- **Number of Files with Incidents**: 20
- **Lines of Code**: 93067
- **Estimated LOC to modify**: 1441+ (at least 1.5% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P2["<b>📦&nbsp;BrevoDotNet.Test.csproj</b><br/><small>net8.0</small>"]
        click P2 "#srcbrevodotnettestbrevodotnettestcsproj"
    end
    subgraph current["BrevoDotNet.csproj"]
        MAIN["<b>📦&nbsp;BrevoDotNet.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#srcbrevodotnetbrevodotnetcsproj"
    end
    P2 --> MAIN

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 2 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 1439 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 73576 |  |
| ***Total APIs Analyzed*** | ***75017*** |  |

