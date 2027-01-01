# Deprecabile Version Control GUI

A lightweight, portable Git GUI client for Windows built with **WPF**, powered under the hood by the system **`git` CLI** (resolved from `PATH`), focused on fast everyday Git workflows.

> **Status:** Early design and specification phase. Implementation has not started yet; target specifications live in [`doc/to_be/`](./doc/to_be/README.md).

## Goals

- **Fast and lightweight**: quick startup and low memory footprint compared to running a full IDE just for Git operations.
- **Portable Windows release**: self-contained distribution with no installer required.
- **Git CLI powered**: delegates all Git operations to the `git` executable in `PATH`.
- **No credential handling**: the app never asks for or stores credentials. Authentication is left to the tools already configured on your system, such as Git Credential Manager and the SSH agent.
- **Streamlined Git UX**:
  - Branch switching, `fetch`, `pull`, `push`, and `merge`
  - Three-pane editor for resolving merge and rebase conflicts
  - Working tree view (modified, deleted, new, and untracked files), `git diff`, and commits
  - Git log with commit inspection (all affected files), quick commit hash copy, and squash of selected commits with an editable message
- **Repository browser**: dedicated view with a folder tree on the left, an editor for plain text files, and a read-only view of rendered Markdown files.

## Documentation

- [Target specifications (`doc/to_be/`)](./doc/to_be/README.md)
- [Architecture (`doc/architettura.md`)](./doc/architettura.md)
- [Design patterns (`doc/design_patterns.md`)](./doc/design_patterns.md)
- [TDD methodology (`doc/metodologia_tdd.md`)](./doc/metodologia_tdd.md)

## License

This project is licensed under the **GNU General Public License v3.0** — see the [LICENSE](./LICENSE) file for details.
