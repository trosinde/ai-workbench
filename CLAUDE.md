# AI Workbench

Windows desktop app (WPF, .NET) in the style of Claude Desktop. It runs on an exchangeable agent core:
a pinned, hardened fork of the OpenCode server (default) or the GitHub Copilot SDK. Projects are plain
folders on disk. Goal: a secure way to work with AI on local file-system context.
The six promises in the concept section "Zielsetzung" are binding; supply-chain control is one of them.

Concept (master, German): https://claude.ai/artifact/5TfPR8a2zvaBzegBveXAYm
UI design (German reference for layout and behaviour): https://claude.ai/artifact/SnBaaEY6Hk2pkXV26VnYEn
Assets (icon ICO, SVG, PNG): https://claude.ai/artifact/UNnMSuuo1vgqYfiSUNHwqH
Repository: https://github.com/trosinde/ai-workbench.git

## How to start

1. Read the concept completely before creating anything.
2. Follow the section "Planung und Reihenfolge", starting with stage 0 (Fundament).
3. Run `openspec init` and write `openspec/project.md` from the section "Umsetzung mit OpenSpec".
4. Write the proposal for the change `setup-repo-and-pipeline`, then stop and wait for approval.
5. Implement a change only after its proposal is approved. Stop at every checkpoint ("Prüfpunkt") of the plan
   and show the result.

## Hard rules

- No npm dependencies in the UI. Nothing is downloaded or installed at runtime. The setting
  "Pakete zur Laufzeit nachladen" defaults to off; `pip install` and the core's npm service follow it.
- The core is used unchanged except for the hardening in the concept (runtime installs blocked,
  CORS exception `*.opencode.ai` and web UI removed). Every core version comes only from our own pipeline.
- The UI talks to the core only through `IAgentCore`. Never call OpenCode or the Copilot SDK directly from UI code.
- The project folder (`.projekt/`) is the source of truth; the core's database is a cache. On an import conflict,
  abort with an error and overwrite nothing.
- Secrets only in the Windows Credential Manager. Never in plain text on disk, in logs, in tool results, in
  `.projekt/`, in chat exports, in tests or in commits.
- No admin rights, no UAC. Install per user. Never write outside the user profile.
- No real tokens, server URLs, names or customer data in code, tests, docs or commits. Use placeholders.
- No new NuGet or Python packages without asking the owner. Versions pinned centrally
  (`Directory.Packages.props`, Python lock file with hashes). No GPL/AGPL (e.g. no PyMuPDF).
- The model works only inside the approved project folder; access outside needs explicit approval. Prove this
  technically, not only with permission rules (the OpenCode core has no sandbox).
- Every security lock gets a negative scenario in the spec and a regression test.
- If a rule here conflicts with a spec under `openspec/`: stop and ask.

## Repository and pipeline

Take the repository and pipeline hardening one-to-one from `trosinde/AzDO-mcp`
(`build/RepositoryState.ps1`, `Setup-Repository.ps1`, `Test-RepositorySetup.ps1`, `ci.yml`, `security.yml`,
`release.yml`, `signing-test.yml`, `dependabot.yml`, `SECURITY.md`) and keep the check names.
Additions for AI Workbench are in the concept section "Repo- und Pipeline-Absicherung".
Repository settings, rulesets and secrets are applied by the owner locally with `gh`; cloud sessions cannot.

## Conventions

- C#, nullable on, warnings are errors, .NET analyzers `latest-recommended`.
- Everything in English: UI texts, messages, manual, README, code and commits. No second language.
  The UI design is a German reference for layout and behaviour only; the English app texts are authoritative.
  The concept and decision documents stay German.
- Small thematic commits.
- Icon from the assets page, stored in `assets/icon/`.
