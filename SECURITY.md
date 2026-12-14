# Security policy

Please report vulnerabilities confidentially through
[GitHub Security Advisories](https://github.com/trosinde/ai-workbench/security/advisories/new)
("Report a vulnerability"). Please do not open a public issue.

Do not copy real API keys, tokens, server URLs or customer data into the report; placeholders are enough.

You will get an answer as soon as the maintainer has reviewed the report.

## Release signing

Regular releases (tags without `-`) are signed with the code signing certificate of AI Workbench. Its public part
is committed as `build/signing/AiWorkbench.cer`.

- SHA-1 thumbprint: (added when the certificate is created)
- Valid until: (added when the certificate is created)

Every release also carries `SHA256SUMS.txt`, a CycloneDX SBOM and build provenance attestations
(`gh attestation verify <file> --repo trosinde/ai-workbench`).
