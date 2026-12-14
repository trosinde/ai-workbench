# Tasks

## 1. Repository basics

- [x] 1.1 `global.json`, `Directory.Build.props`, `Directory.Packages.props`, `.editorconfig`, `.gitattributes`,
      `.gitignore`, `dotnet-tools.json` from AzDO-mcp, renamed. Verify: `dotnet build` on Linux succeeds.
- [x] 1.2 `AiWorkbench.slnx` with `AiWorkbench.Core`, `AiWorkbench.App` (WPF, window "AI Workbench", AW icon,
      Velopack bootstrap) and `AiWorkbench.Tests`. Verify: `dotnet test` green on Linux (Core), app builds on Windows CI.
- [x] 1.3 `README.md`, `LICENSE` (MIT), `SECURITY.md`, `CONTRIBUTING.md`. Verify: review in the pull request.

## 2. Repository state as code

- [x] 2.1 `build/RepositoryState.ps1` from AzDO-mcp with: `sha_pinning_required: true`; required checks
      `Build and test (Windows)`, `OpenSpec validate`, `CodeQL (C#)`, `SCA (dependencies)`; environment `release` with
      the owner as required reviewer. Verify: `pwsh -c '. ./build/RepositoryState.ps1'` loads without error.
- [ ] 2.2 `build/Setup-Repository.ps1` and `build/Test-RepositorySetup.ps1`, extended for the environment.
      Verify: owner runs both after the merge; the test reports no difference.

## 3. CI

- [x] 3.1 `.github/workflows/ci.yml` with jobs `Build and test (Windows)`, `Core tests (Linux) and licences`,
      `OpenSpec validate` (pinned OpenSpec version). Verify: all three green on this pull request.
- [x] 3.2 `build/coverage-gate.ps1` (80 % for `AiWorkbench.Core`) and `build/check-licenses.py`. Verify: CI log
      shows coverage and licence check.
- [x] 3.3 CI step "Actions pinned by SHA" (`build/check-action-pins.py`) rejects any `uses:` without a 40-character
      SHA. Verify: the script fails on a workflow with `actions/checkout@v7` and `actions/cache@main` (run locally
      against a scratch folder) and passes on `.github/workflows`.
- [ ] 3.4 `.github/dependabot.yml` for `github-actions` and `nuget`. Verify: Dependabot tab lists both after merge.

## 4. Security scans

- [x] 4.1 `.github/workflows/security.yml` with `CodeQL (C#)` and `SCA (dependencies)` (`build/sbom.slnf`, CycloneDX,
      Grype `severity-cutoff: high`). Verify: both green on this pull request, SBOM artifact lists only shipped
      packages.

## 5. Signing and release

- [x] 5.1 `build/Build-Release.ps1` and `build/signing/` from AzDO-mcp, manual steps removed. Verify: signing test
      job (5.3) builds a signed package.
- [ ] 5.2 `.github/workflows/release.yml`: tags `v*.*.*`, `environment: release`, sign, `vpk pack`, SBOM scan as last
      gate, `actions/attest-build-provenance`, SBOM and `SHA256SUMS.txt` as assets. Verify: dry run with a test tag
      after the owner set the secrets.
- [x] 5.3 `.github/workflows/signing-test.yml` and `build/Test-ReleaseSignatures.ps1`. Verify: green on this pull
      request with a throw-away certificate; an unsigned file stops the build (negative scenario).
- [ ] 5.4 Owner: `./build/Setup-Repository.ps1` creates the certificate and the secrets in environment `release`;
      commit `build/signing/AiWorkbench.cer` and add the thumbprint to `SECURITY.md`. Verify:
      `gh secret list --env release` lists both secrets.

## 6. Close

- [x] 6.1 `openspec validate setup-repo-and-pipeline --strict`. Verify: no errors.
- [ ] 6.2 Owner runs `./build/Setup-Repository.ps1`, then `./build/Test-RepositorySetup.ps1`. Verify: no difference.
- [ ] 6.3 First release `v0.0.1` of the empty app. Verify: setup installs per user without UAC, assets include SBOM,
      `SHA256SUMS.txt` and provenance; `gh attestation verify` succeeds.
