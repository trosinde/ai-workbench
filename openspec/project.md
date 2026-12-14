# Project: AI Workbench

## Purpose

AI Workbench is a secure way to work with AI on local file-system context: project folders with documents, code and
data, plus local MCP servers. The owner decides at any time what the model may read, what it may execute, which data
leaves the machine and which code gets into the app. The means is a Windows desktop UI in the style of Claude Desktop
on top of an exchangeable, hardened agent core (OpenCode or GitHub Copilot).

Concept (master, German): https://claude.ai/artifact/5TfPR8a2zvaBzegBveXAYm

### The six promises

Every promise is a requirement in the specs, with a negative scenario and a regression test.

1. **Folder as boundary**: the model works only inside the approved project folder. Access outside needs explicit
   approval.
2. **Approval for every effect**: writing, shell commands, web fetch and writing MCP tools go through approvals and
   are recorded in the audit log.
3. **Data stays controlled**: content goes only to approved providers. With local models (e.g. Ollama) everything
   stays on the machine.
4. **Secrets stay hidden**: credentials live in the Windows Credential Manager and never reach the model.
5. **No foreign code at runtime**: nothing is downloaded at runtime; every version of core, Python environment and UI
   is reviewed and signed.
6. **Traceable and controllable**: project, chats and settings lie open in the folder; IT can fix the rules by policy.

Not a goal: full parity with Claude Desktop (no artifacts, memory, connector catalogue, terminal, browser or
computer use).

## Tech stack

- **UI**: .NET (C#) with WPF, Windows 10/11 only. The chat transcript is HTML in WebView2 (Fixed Version runtime,
  shipped in the package); the rest of the UI is native XAML.
- **Building blocks**: Markdig (Markdown), DiffPlex (diffs), AvalonEdit (code views), highlight.js as a pinned local
  file (no npm, no CDN), Velopack (install and update).
- **Core, default**: a pinned, hardened fork of the OpenCode server 2.x (MIT, licence notice kept), started as a local
  `opencode serve` bound to 127.0.0.1 with a per-start password. The OpenCode adapter uses a client generated from the
  server's `/openapi.json` and the server's event stream.
- **Core, alternative**: the GitHub Copilot runtime through the pinned official .NET SDK (NuGet).
- **Core interface**: `IAgentCore` in .NET. The UI talks to a core only through it. Both cores are always installed;
  the user switches on the settings page "Core", a project may override.
- **Python**: a pinned standalone Python runtime in the package (numpy, pandas, plotly, matplotlib, python-docx,
  python-pptx, openpyxl, pypdf, pdfplumber, reportlab, pypdfium2, pillow), installed at build time from a lock file
  with hashes. No PyMuPDF (AGPL).
- **Pipeline**: GitHub Actions; repository and pipeline hardening taken from `trosinde/AzDO-mcp`.
- **Specs**: OpenSpec, schema `spec-driven`, `openspec validate --strict` in CI with a pinned version.

## Conventions

- Everything in English: UI texts, messages, manual, README, code and commits. No second language. The UI design is a
  German reference for layout and behaviour only; the English app texts are authoritative. Concept and decision
  documents stay German.
- C#, nullable on, warnings are errors, .NET analyzers `latest-recommended`. NuGet versions pinned centrally in
  `Directory.Packages.props`.
- No npm dependencies in the UI. Nothing is downloaded or installed at runtime; the setting "Pakete zur Laufzeit
  nachladen" (runtime package install) defaults to off, and `pip install` and the core's npm service follow it.
- No new NuGet or Python packages without asking the owner. No GPL/AGPL dependencies.
- Install per user. No admin rights, no UAC, no writes outside the user profile.
- Secrets only in the Windows Credential Manager. Never in plain text on disk, in logs, in tool results, in
  `.projekt/`, in chat exports, in tests or in commits.
- No real tokens, server URLs, names or customer data in code, tests, docs or commits. Use placeholders.
- The project folder (`.projekt/`) is the source of truth; the core's database is a cache. On an import conflict,
  abort with an error and overwrite nothing.
- One branch per change, merge only by pull request (squash). Small thematic commits.

## Specs and changes

- `openspec/specs/<capability>/spec.md`: one spec per capability; every requirement has scenarios (WHEN/THEN).
- `openspec/changes/<change>/`: `proposal.md` (why and what), `design.md` (how, larger changes only), `tasks.md` and
  the spec deltas.
- Flow per change: proposal approved by the owner, implementation from `tasks.md`, `openspec validate --strict` and
  tests in the pipeline, review and merge by pull request, archive the change.
- **Security requirements**: every lock gets a negative scenario, e.g. "WHEN runtime install is off and a plugin is
  configured, THEN there is no network access to npm". Every such scenario has a regression test that the update
  pipeline runs again for every new core version.
- Every task states how it is verified (test name, command or manual check).

### Capabilities

| Capability | Content | Stage |
|---|---|---|
| `repo-pipeline` | Repository state as code, ruleset, CI, security scans, signing, release, Velopack skeleton | 0 |
| `core-hardening` | Fork, pinning, runtime install off, CORS exception and web UI removed | 1 |
| `core-update-pipeline` | Update PR, rule check, AI review, regression tests of the locks | 1 |
| `agent-core` | `IAgentCore`, capabilities, event stream | 2 |
| `opencode-adapter` | Connection to `opencode serve`, start, password, binary check | 2 |
| `project-folders` | `.projekt/`, neutral chat format, import, abort on conflict | 2 |
| `chat-ui` | Main window, composer, tool cards, context indicator, quick entry | 2, 4 |
| `output-rendering` | Markdown, tables, images, highlighting, diffs, CSP | 2 |
| `permissions` | Rules, approval dialog, mode per chat | 3 |
| `mcp-management` | Server list, tool approvals, block on unpinned packages | 3 |
| `skills` | Sources, allowlist, install by click, approval per version, optimise | 3, 4 |
| `secrets` | Windows Credential Manager, hand-over to the core, output filter | 3 |
| `python-runtime` | Pinned Python environment, `python-runner` MCP server | 3 |
| `installer-updates` | Velopack package with both cores and WebView2, check at start, update source | 3 |
| `settings` | All settings pages | 4 |
| `audit-log` | Log of all tool calls, approvals and policy changes | 4 |
| `copilot-adapter` | Copilot SDK, BYOK, permission handler | 5 |
| `it-policies` | Registry policies, ADMX template, lock display | 6 |

## Plan

| Stage | Weeks | Changes | Checkpoint |
|---|---|---|---|
| 0 Foundation | 1–2 | `setup-repo-and-pipeline` | |
| 1 Harden the core | 2–5 | `harden-opencode-fork`, `core-update-pipeline`, `security-review-task` | Network test shows nothing goes out unasked |
| 2 Skeleton | 5–7 | `agent-core`, `opencode-adapter`, `chat-ui`, `output-rendering`, `project-folders` | First chat runs in its own project folder |
| 3 Tools and protection | 7–9 | `permissions`, `mcp-management`, `skills`, `secrets`, `python-runtime`, `installer-updates` | First usable version, daily own use |
| 4 Operation | 9–11 | `settings`, `audit-log`, `skills` (optimise), `chat-ui` (quick entry) | |
| 5 Copilot adapter (optional) | 11–13 | `copilot-adapter` | |
| 6 IT policies | 13–14 | `it-policies` | |

Stop at every checkpoint and show the result to the owner.
