# AI Workbench

A secure way to work with AI on local context: project folders with documents, code and data, plus local MCP
servers. AI Workbench is a Windows desktop app in the style of Claude Desktop on top of an exchangeable, hardened
agent core (a pinned fork of the OpenCode server, or the GitHub Copilot SDK).

You decide at any time what the model may read, what it may run, which data leaves your machine and which code gets
into the app:

- **Folder as boundary**: the model works only inside the approved project folder.
- **Approval for every effect**: writing, shell commands, web fetch and writing MCP tools need approval and are logged.
- **Data stays controlled**: content goes only to approved providers; with local models nothing leaves the machine.
- **Secrets stay hidden**: credentials live in the Windows Credential Manager and never reach the model.
- **No foreign code at runtime**: nothing is downloaded at runtime; every version is reviewed and signed.
- **Traceable and controllable**: project, chats and settings lie open in the folder; IT can set rules by policy.

> **Status:** early development (stage 0, foundation). There is no usable release yet.

## Build

Windows 10/11, .NET SDK as in `global.json`.

```
dotnet build AiWorkbench.slnx -c Release
dotnet test --solution AiWorkbench.slnx -c Release
```

The library and the tests also build on Linux; the WPF app is built on Windows.

## How it is developed

Spec-driven with [OpenSpec](https://github.com/Fission-AI/OpenSpec): see `openspec/project.md` for stack,
conventions and the stage plan, and `openspec/changes/` for the change in progress.

## Security

See [SECURITY.md](SECURITY.md). Releases are signed, carry an SBOM, `SHA256SUMS.txt` and build provenance:

```
gh attestation verify AiWorkbench-win-Setup.exe --repo trosinde/ai-workbench
```

## Licence

[MIT](LICENSE).
