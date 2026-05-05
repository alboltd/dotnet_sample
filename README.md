# vulnerable-dotnet-sample

> A sample ASP.NET Core Web API with a `.csproj` referencing **intentionally vulnerable** NuGet packages. Built as a test fixture for SBOM (Software Bill of Materials) and SCA (Software Composition Analysis) tools.

> ⚠️ **WARNING:** This project pins NuGet packages to versions with known CVEs. **Do not deploy.** **Do not run on a real network.** Use only inside an isolated VM, container, or sandbox.

---

## Purpose

This repository exists for one reason: to give your security scanner something to find. It contains roughly **20 popular NuGet packages** pinned to specific versions where each version has documented CVEs. Use it to:

- Validate that your SBOM generator correctly enumerates package names and versions
- Verify that your SCA / vulnerability scanner correctly maps those versions to CVEs
- Compare your tool's output against a known ground-truth baseline (e.g., `dotnet list package --vulnerable`)
- Test CI/CD security gates and pipeline failure behaviour

## Project structure

This follows the standard Microsoft "src + tests" layout used in most production .NET solutions:

```
vulnerable-dotnet-sample/
├── README.md
├── LICENSE
├── .gitignore
├── VulnerableApp.sln                # Solution file
├── src/
│   └── VulnerableApp.Web/
│       ├── VulnerableApp.Web.csproj # Vulnerable NuGet pins live here
│       ├── Program.cs               # Minimal ASP.NET Core host
│       ├── Controllers/
│       │   └── SampleController.cs  # Exercises the vulnerable libs
│       ├── Properties/
│       │   └── launchSettings.json
│       └── appsettings.json
├── tests/
│   └── VulnerableApp.Web.Tests/
│       ├── VulnerableApp.Web.Tests.csproj
│       └── SmokeTests.cs
└── .github/
    └── workflows/
        └── security-scan.yml         # CI runs dotnet list --vulnerable
```

The `SampleController.cs` exposes endpoints that actually call into the vulnerable libraries (Newtonsoft.Json, RestSharp, log4net), so SAST tools see real call sites — not just unused references.

## What's covered

| Category | Packages |
|---|---|
| Serialization | Newtonsoft.Json, System.Text.RegularExpressions |
| Logging | log4net, NLog |
| HTTP / Networking | RestSharp, System.Net.Http |
| Cryptography | BouncyCastle.Cryptography, System.Security.Cryptography.Xml |
| Auth / Identity | System.IdentityModel.Tokens.Jwt, Microsoft.IdentityModel.Tokens |
| Data / ORM | Dapper, MySql.Data, Npgsql, Microsoft.Data.SqlClient |
| Imaging | SixLabors.ImageSharp |
| Web / Templating | HtmlAgilityPack, DotNetZip |
| ASP.NET Core | Microsoft.AspNetCore.Authentication.JwtBearer |
| Misc | Microsoft.Extensions.Caching.Memory, YamlDotNet, ServiceStack.Text |

Every pinned version has at least one documented CVE. CVE identifiers are listed inline in `VulnerableApp.Web.csproj` for ground-truth comparison.

## Usage

### 1. Clone the repo

```bash
git clone https://github.com/<your-username>/vulnerable-dotnet-sample.git
cd vulnerable-dotnet-sample
```

### 2. Restore packages (in a sandbox)

```bash
dotnet restore
```

> Restoring will succeed but will pull vulnerable wheels into your local NuGet cache. Use a throwaway environment.

### 3. Run your scanner against the project

Point your SBOM / SCA tool at the solution or csproj:

```bash
your-tool scan ./VulnerableApp.sln
your-tool scan ./src/VulnerableApp.Web/VulnerableApp.Web.csproj
```

### 4. Cross-check with a baseline

Compare your tool's output against the official `dotnet` CLI — it queries the GitHub Advisory Database directly:

```bash
# Top-level packages only
dotnet list package --vulnerable

# Include transitive dependencies (this is what your tool should match)
dotnet list package --vulnerable --include-transitive
```

You can also use:

```bash
# OWASP Dependency-Check (cross-ecosystem)
dependency-check.sh --scan ./src --format JSON --out reports/

# Trivy (filesystem mode picks up .csproj)
trivy fs --scanners vuln ./src
```

### 5. Compare results

| Result type | What it means |
|---|---|
| Both your tool and `dotnet list --vulnerable` flag a package | ✅ True positive |
| `dotnet` CLI flags but your tool doesn't | ❌ False negative — investigate detection rules |
| Your tool flags but `dotnet` CLI doesn't | ⚠️ Possible false positive — verify against GHSA / NVD |
| Neither flags it | ✅ Likely clean (or both have the same blind spot) |

## CI integration

A GitHub Actions workflow (`.github/workflows/security-scan.yml`) is included. On every push it runs `dotnet list package --vulnerable --include-transitive` and uploads the output as an artifact. This gives you a recurring known-bad baseline in CI.

The workflow is configured **not to fail the build** on findings — that's intentional, because the whole point of this repo is for findings to exist. Flip `continue-on-error: false` if you want a hard fail.

## Important safety notes

- The csproj sets `<NuGetAudit>false</NuGetAudit>` so the build itself doesn't fail on the deliberate CVEs. Your *external* scanner should still flag everything.
- Do **not** publish or deploy `VulnerableApp.Web` to any reachable host.
- The `SampleController` endpoints (`/api/sample/deserialize`, `/api/sample/fetch`) are intentionally insecure — TypeNameHandling.All deserialization is a classic .NET RCE pattern.
- If you do `dotnet run` in a sandbox, bind only to `localhost` (the launchSettings already does this).



## Disclaimer

This repository is provided strictly for security tool testing and education. The author is not responsible for misuse. Do not use the listed package versions in any production, staging, or internet-reachable system.
