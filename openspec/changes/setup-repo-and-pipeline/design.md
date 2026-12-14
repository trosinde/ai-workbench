# Design

## Context

The concept fixes the target: the hardening of `trosinde/AzDO-mcp`, one-to-one, plus the additions in
"Repo- und Pipeline-Absicherung". This design only records where AI Workbench deviates from a plain copy and the
order in which the protection is switched on.

## Decisions

### Copy, then rename

Every file is copied from `trosinde/AzDO-mcp` at its current `main` and only adapted where names differ
(`AzdoMcp` → `AiWorkbench`, `AzDO MCP Manager` → `AI Workbench`, repository name). Job names and check names stay
identical, so the MCP family and AI Workbench can be compared file by file. AzDO-specific parts (MCP server project,
manual build, screenshots workflow) are left out.

### Project layout

```
AiWorkbench.slnx
src/AiWorkbench.Core/        net10.0, testable on Linux (empty apart from version info in this change)
src/AiWorkbench.App/         net10.0-windows, WPF, Velopack bootstrap, window "AI Workbench" with the AW icon
tests/AiWorkbench.Tests/     xunit.v3, Microsoft.Testing.Platform
assets/icon/                 AW icon (ICO, SVG, PNG)
build/                       repository state, release, signing, licence and coverage scripts
```

The coverage gate (80 % line coverage) applies to `AiWorkbench.Core`, as in AzDO-mcp for its core library.

### Bootstrapping order

The ruleset needs the check names to exist, and a pull request needs a `main` branch. So:

1. The first commit on `main` holds only `CLAUDE.md`, `assets/icon/`, `.gitignore` and `openspec/` (concept, no code).
2. This change is implemented on a branch and merged by pull request while `main` is still unprotected.
3. The owner then runs `./build/Setup-Repository.ps1` locally; from then on every change goes through the ruleset.
4. `./build/Test-RepositorySetup.ps1` must report no difference.

### SHA pinning

`sha_pinning_required: true` is set in the desired state. All `uses:` lines carry `@<40-char SHA> # vX.Y.Z`.
Dependabot (`github-actions` ecosystem, weekly, grouped) proposes updates as pull requests; nothing is updated
without a merge.

### Release environment

The release job declares `environment: release`. The environment has the owner as required reviewer and holds the
signing secrets. Repository-level signing secrets are not used. `Setup-Repository.ps1` creates the environment and its
protection rule (owner as reviewer, deployment policy for tags `v*.*.*` only) and, as in AzDO-mcp, creates the
certificate and sets the signing secrets in the environment through stdin of `gh secret set --env release`.

### Provenance

`actions/attest-build-provenance` attests the setup, the full and delta Velopack packages and the portable zip after
signing. This needs `id-token: write` and `attestations: write`, granted only in the release job.

### Signing certificate

AI Workbench gets its own certificate (concept: "Eigenes Code-Signing-Zertifikat"); the AzDO-mcp certificate is not
reused, so a leak of one does not compromise the other. The core binary will be signed with the same AI Workbench
certificate from stage 1 on.

## Risks

- **SHA pinning blocks unpinned actions**: a copied workflow with a tag reference fails immediately. Mitigation: a
  check in `Test-RepositorySetup.ps1` and a CI step that rejects `uses:` without a SHA.
- **Required CodeQL/SCA checks on the first pull request**: the ruleset is applied after the merge, so the first pull
  request is not blocked by missing check names.
- **Release environment without secrets**: a tag pushed before the owner set the secrets fails in the signing step;
  that is the intended behaviour.

### Manual release runs

Because the environment accepts tag refs only, a manual release run must be started on the tag:
`gh workflow run release.yml --ref v1.2.3 -f tag=v1.2.3`.
