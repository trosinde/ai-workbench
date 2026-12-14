# Proposal

## Why

AI Workbench starts with an empty repository. Before any core or UI code exists, the repository and the pipeline must
already enforce what the concept promises about the supply chain: nothing reaches `main` without a pull request and
green checks, every release is signed, carries an SBOM and passes a vulnerability scan, and every third-party action is
pinned. Stage 1 (hardening the OpenCode fork) must never land in a repository that is not yet protected.

The concept says to take the repository and pipeline hardening one-to-one from `trosinde/AzDO-mcp`, keep its job and
check names, and add a few points because AI Workbench ships a core with an npm/Bun chain and a Python environment.

## What Changes

Taken from `trosinde/AzDO-mcp`, adapted to AI Workbench names:

- **Repository state as code**: `build/RepositoryState.ps1` (desired state), `build/Setup-Repository.ps1` (applies it
  with `gh`), `build/Test-RepositorySetup.ps1` (compares). Run only locally by the owner with admin rights.
- **Ruleset "main protection"**: no deletion, no force push, pull requests only, squash only, review threads resolved,
  branch up to date, admin bypass only in `pull_request` mode, 0 required approvals (as in AzDO-mcp since 2026-12-11).
- **Repository security**: Dependabot security updates (`.github/dependabot.yml` for GitHub Actions and NuGet), secret
  scanning with push protection, private vulnerability reporting, approval for first-time contributors.
- **Workflow permissions**: default token read-only, workflows cannot approve pull requests, write access only in the
  release job.
- **Build quality**: `global.json` (SDK 10.0.403), `Directory.Build.props` (nullable, warnings as errors,
  `latest-recommended`, deterministic), `Directory.Packages.props` (central pinning), `.editorconfig`,
  `.gitattributes`, `.gitignore`, `dotnet-tools.json` (`vpk` pinned).
- **CI** `ci.yml`: jobs `Build and test (Windows)` (build, tests, coverage gate 80 % for `AiWorkbench.Core`),
  `Core tests (Linux) and licences` (Linux tests, `build/check-licenses.py` rejects GPL/AGPL), `OpenSpec validate`
  (pinned OpenSpec version, `--all --strict`). The manual build is deferred until there is a manual.
- **Security scans** `security.yml`: `CodeQL (C#)` and `SCA (dependencies)` (CycloneDX SBOM, Grype fails on high or
  critical), on push, pull request, weekly and on demand.
- **Signing**: own code-signing certificate for AI Workbench, public part in `build/signing/AiWorkbench.cer`,
  thumbprint in `SECURITY.md`. The certificate is deleted from the runner after the build.
- **Release** `release.yml`: only from tags `v*.*.*`, tag checked, build, sign, `vpk pack` (per-user setup, no admin),
  SBOM scan as the last gate, SBOM and `SHA256SUMS.txt` as release assets.
- **Tamper test** `signing-test.yml` with `build/Test-ReleaseSignatures.ps1`: on changes to the release scripts, a
  signed build with a throw-away certificate; unsigned or foreign-signed files must stop the build.
- **Reporting**: `SECURITY.md` with GitHub Security Advisories.
- **Velopack skeleton**: minimal WPF app `AiWorkbench.App` (window with title "AI Workbench" and the AW icon, nothing
  else), library `AiWorkbench.Core`, test project `AiWorkbench.Tests`, so build, tests, signing and packaging have
  something real to work on.

Additions for AI Workbench (concept section "Zusätzlich für AI Workbench"):

- **Actions pinned by SHA**: `sha_pinning_required: true`; every `uses:` in every workflow names a full commit SHA with
  the version as a comment. Dependabot keeps them current.
- **More required checks**: `CodeQL (C#)` and `SCA (dependencies)` become required in the ruleset next to
  `Build and test (Windows)` and `OpenSpec validate`. The regression test of the core locks becomes required in
  stage 1, when it exists.
- **Provenance**: GitHub build attestation (`actions/attest-build-provenance`) for the setup, the Velopack packages
  and, from stage 1 on, the core binary.
- **Approval before signing**: a protected environment `release` that requires the owner's approval; the release job
  runs in it, so the signing secrets are only available after approval.
- **SBOM over everything**: the SBOM job is built so that later stages add `bun.lock` of the core, the Python lock file,
  the Copilot SDK and WebView2 to the same SBOM. In this change it covers NuGet only.

Out of scope (later changes): core fork and core build (`harden-opencode-fork`), update pipeline and AI review
(`core-update-pipeline`, `security-review-task`), WebView2, Python, any UI beyond the empty window, the manual, the
update source setting.

## Capabilities

### New Capabilities

- `repo-pipeline`: repository state as code, ruleset, CI, security scans, signing, release with SBOM gate and
  provenance, tamper test, Velopack skeleton.

### Modified Capabilities

None.

## Impact

- New files only; the repository is empty apart from `CLAUDE.md`, `assets/icon/` and `openspec/`.
- Owner action (needs admin rights on the repository): after the merge run `./build/Setup-Repository.ps1`. As in
  AzDO-mcp it applies all settings, creates the environment `release`, creates the self-signed code-signing
  certificate and stores `SIGNING_PFX_BASE64` and `SIGNING_PFX_PASSWORD` as secrets of that environment. The owner
  then commits `build/signing/AiWorkbench.cer` and adds the thumbprint to `SECURITY.md`.
- NuGet packages (all already used in AzDO-mcp, versions as there): `Velopack`, `xunit.v3`,
  `Microsoft.Testing.Extensions.CodeCoverage`. Tool: `vpk`. No other packages.
- Third-party actions: `actions/*`, `github/codeql-action`, `anchore/scan-action`, `actions/attest-build-provenance`,
  all pinned by SHA.
