# Deprecabile Version Control GUI

A lightweight, portable Git GUI client for Windows built with **WPF**, powered under the hood by the system **`git` CLI** (resolved from `PATH`), focused on fast everyday Git workflows.

> **Status:** Early design and specification phase. Implementation has not started yet; target specifications live in [`doc/to_be/`](./doc/to_be/README.md).

## Goals

- **Fast and lightweight**: quick startup and low memory footprint compared to running a full IDE just for Git operations.
- **Portable Windows release**: self-contained distribution with no installer required.
- **Git CLI powered**: delegates all Git operations to the `git` executable in `PATH`.
- **No credential handling**: the app never asks for or stores credentials. Authentication is left to the tools already configured on your system, such as Git Credential Manager. SSH remotes are not supported in the first release.
- **Streamlined Git UX**:
  - Start screen with recent repositories, open, and a lightweight clone wizard
  - Branch switching, `fetch`, `pull`, `push`, and `merge`
  - Three-pane editor for resolving merge, rebase, cherry-pick, and revert conflicts
  - Working tree view (modified, deleted, new, and untracked files), `git diff`, and commits
  - Filterable Git log with commit graph and inspection (all affected files), plus commit actions: copy hash or message, squash, edit message, cherry-pick, revert, reset, new branch or tag, partial push, and compare with local
- **Repository browser**: dedicated view with a folder tree on the left, an editor for plain text files, a read-only view of rendered Markdown files, and search across all files.

## Documentation

- [Target specifications (`doc/to_be/`)](./doc/to_be/README.md)
- [Architecture (`doc/architettura.md`)](./doc/architettura.md)
- [Design patterns (`doc/design_patterns.md`)](./doc/design_patterns.md)
- [TDD methodology (`doc/metodologia_tdd.md`)](./doc/metodologia_tdd.md)

## License

This project is licensed under the **GNU General Public License v3.0** — see the [LICENSE](./LICENSE) file for details.
