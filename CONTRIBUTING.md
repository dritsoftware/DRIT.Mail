# Contributing to DRIT.Mail

Thank you for your interest in contributing to DRIT.Mail! This document covers the basics of getting started.

## Development Model

DRIT.Mail is developed internally in Azure DevOps. The public GitHub repository is a filtered mirror that is synced monthly. Contributions via pull requests on GitHub are welcome and will be reviewed for inclusion in the next monthly sync.

## How to Contribute

### Reporting Bugs

1. Check the [existing issues](../../issues) to avoid duplicates.
2. Open a new issue with a clear title and description.
3. Include a minimal reproduction (code snippet, input file, expected vs. actual behavior).
4. If applicable, attach the smallest `.msg` or `.pst` file that reproduces the issue.

### Suggesting Features

1. Open an issue with the `enhancement` label.
2. Describe the use case and the proposed API surface.
3. Reference the relevant RFC or Microsoft specification if applicable.

### Submitting Pull Requests

1. Fork the repository and create a feature branch from `main`.
2. Keep changes focused — one feature or fix per PR.
3. Follow the existing code style. The project uses StyleCop analyzers; warnings will fail the build.
4. Add or update unit tests in `DRIT.Mail.UnitTest/` to cover your changes.
5. Ensure all tests pass:
   ```bash
   dotnet test DRIT.Mail.slnx -c Release
   ```
6. Write a clear commit message following [Conventional Commits](https://www.conventionalcommits.org/):
   - `feat: add support for vCard 4.0 PHOTO data URIs`
   - `fix: handle bare CR line endings in MboxReader`
   - `docs: clarify ImapClient connection lifecycle`

## Code Style

- C# with `LangVersion` set to `latest`.
- XML documentation comments on all public types and members.
- No `var` for primitive types; prefer explicit types.
- 4-space indentation, no tabs.
- Braces on new lines (Allman style).

## Project Structure

| Directory | Purpose |
|---|---|
| `DRIT.Mail/` | Core library — MAPI model, MSG, PST, RFC layer, conversion, security. |
| `DRIT.Mail.UnitTest/` | Unit tests. |
| `DRIT.Mail.Examples.Mbox/` | Runnable example. |

## License

By contributing, you agree that your contributions will be licensed under the [MIT License](LICENSE).