# repo-pipeline Specification

## Purpose
Keep the repository and the build pipeline of AI Workbench under control, so that nothing reaches `main` or a
release without a pull request, green checks and the owner's approval: repository settings as code, pinned
actions and dependencies, security scans, signed releases with SBOM and provenance, and a per-user installer.

## Requirements

### Requirement: Repository state is defined as code

The repository SHALL contain `build/RepositoryState.ps1` with the desired state of the GitHub repository
`trosinde/ai-workbench`, `build/Setup-Repository.ps1` that applies it with `gh`, and `build/Test-RepositorySetup.ps1`
that reports every difference. The values SHALL equal those of `trosinde/AzDO-mcp` except where this spec says
otherwise.

#### Scenario: Setup is idempotent

- **WHEN** the owner runs `./build/Setup-Repository.ps1` twice
- **THEN** `./build/Test-RepositorySetup.ps1` reports no difference
- **AND** exactly one ruleset named `main protection` exists

#### Scenario: Drift is reported

- **WHEN** a repository setting is changed by hand, e.g. merge commits allowed
- **THEN** `./build/Test-RepositorySetup.ps1` exits with a non-zero code and names the setting

### Requirement: Default branch accepts only checked pull requests

The ruleset `main protection` SHALL forbid deletion and force pushes on the default branch, allow only squash-merged
pull requests with resolved review threads and an up-to-date branch, and require the checks
`Build and test (Windows)`, `OpenSpec validate`, `CodeQL (C#)` and `SCA (dependencies)`.

#### Scenario: Direct push is rejected

- **WHEN** someone pushes a commit directly to `main`
- **THEN** GitHub rejects the push

#### Scenario: Red check blocks the merge

- **WHEN** a pull request has a failing `SCA (dependencies)` check
- **THEN** the pull request cannot be merged

### Requirement: Third-party actions are pinned by commit SHA

The repository SHALL require SHA pinning for actions (`sha_pinning_required: true`), and every `uses:` reference in
every workflow SHALL name a full 40-character commit SHA.

#### Scenario: Tag reference fails CI

- **WHEN** a workflow references an action by tag, e.g. `actions/checkout@v7`
- **THEN** the CI step "Actions pinned by SHA" fails and names the file and line

### Requirement: Workflows run with least privilege

The default workflow token SHALL be read-only, workflows SHALL NOT approve pull requests, and write permissions SHALL
be granted only in the release job.

#### Scenario: CI cannot write

- **WHEN** a CI job tries to push or create a release with `GITHUB_TOKEN`
- **THEN** GitHub denies it

### Requirement: Builds are strict and dependencies pinned

All projects SHALL build with nullable enabled, warnings as errors and analyzers `latest-recommended`. NuGet versions
SHALL be pinned centrally in `Directory.Packages.props`. No dependency SHALL carry a GPL or AGPL licence.

#### Scenario: GPL dependency is rejected

- **WHEN** a pull request adds a package with a GPL or AGPL licence
- **THEN** `build/check-licenses.py` fails the job `Core tests (Linux) and licences`

#### Scenario: Coverage gate

- **WHEN** line coverage of `AiWorkbench.Core` falls below 80 %
- **THEN** the job `Build and test (Windows)` fails

### Requirement: Security scans run on every change and weekly

The workflow `security.yml` SHALL run `CodeQL (C#)` and `SCA (dependencies)` on push to `main`, on pull requests, weekly
and on demand. `SCA (dependencies)` SHALL produce a CycloneDX SBOM of the shipped projects and fail on vulnerabilities
of severity high or critical.

#### Scenario: Vulnerable package fails the scan

- **WHEN** a shipped project references a package with a known critical vulnerability
- **THEN** `SCA (dependencies)` fails

### Requirement: Releases are signed, scanned and attested

Releases SHALL be built only from tags `v*.*.*`, in the protected environment `release` that requires the owner's
approval. Every shipped executable and the setup SHALL be signed with the AI Workbench certificate, which is deleted
from the runner after the build. The SBOM scan SHALL be the last gate before the release is created. The release SHALL
carry the SBOM, `SHA256SUMS.txt` and build provenance attestations.

#### Scenario: Release waits for approval

- **WHEN** a tag `v1.2.3` is pushed
- **THEN** the release job waits for the owner's approval before any signing secret is available

#### Scenario: Unsigned file stops the release

- **WHEN** the package contains an executable that is unsigned or signed with another certificate
- **THEN** `build/Test-ReleaseSignatures.ps1` fails and no release is created

#### Scenario: Provenance can be verified

- **WHEN** a user runs `gh attestation verify <setup> --repo trosinde/ai-workbench`
- **THEN** the verification succeeds for every release asset that is attested

### Requirement: Release scripts are tamper-tested

Changes to the release scripts SHALL trigger `signing-test.yml`, which builds a signed package with a throw-away
certificate and checks that unsigned or foreign-signed files stop the build.

#### Scenario: Release script change is tested

- **WHEN** a pull request changes `build/Build-Release.ps1`
- **THEN** `signing-test.yml` runs and passes only if the signature check rejects a tampered file

### Requirement: Application skeleton installs per user

The repository SHALL contain a WPF application `AiWorkbench.App` with the AW icon, packaged with Velopack as a
per-user setup that needs no admin rights.

#### Scenario: Install without UAC

- **WHEN** a standard user runs the setup of a release
- **THEN** AI Workbench installs under the user profile without a UAC prompt and opens a window titled "AI Workbench"
