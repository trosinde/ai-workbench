#!/usr/bin/env python3
"""Fails when a workflow references an action by tag or branch instead of a full commit SHA.

Every `uses:` must name `owner/repo[/path]@<40 hex chars>`; local actions (`./...`) and Docker images
(`docker://...@sha256:...`) are allowed. Usage: python3 build/check-action-pins.py .github/workflows
"""
import pathlib, re, sys

root = pathlib.Path(sys.argv[1] if len(sys.argv) > 1 else ".github/workflows")
uses = re.compile(r"^\s*(?:-\s*)?uses:\s*['\"]?([^'\"\s#]+)")
pinned = re.compile(r"^[\w.-]+/[\w./-]+@[0-9a-f]{40}$")

bad, checked = [], 0
for path in sorted(list(root.glob("*.yml")) + list(root.glob("*.yaml"))):
    for number, line in enumerate(path.read_text(encoding="utf-8").splitlines(), 1):
        m = uses.match(line)
        if not m:
            continue
        ref = m.group(1)
        checked += 1
        if ref.startswith("./") or re.match(r"^docker://.+@sha256:[0-9a-f]{64}$", ref):
            continue
        if not pinned.match(ref):
            bad.append(f"{path}:{number}: {ref}")

if bad:
    print("Actions must be pinned by full commit SHA:\n  " + "\n  ".join(bad))
    sys.exit(1)
print(f"{checked} action references checked, all pinned by SHA.")
