# Deprecabile Version Control GUI

A lightweight, portable Git GUI client for Windows built with **WPF**, powered under the hood by the system **`git` CLI** (resolved from `PATH`), focused on fast everyday Git workflows.

> **Status:** Work in progress. The app currently opens the start screen, checks that a supported Git is available and lets you edit the settings: the other features follow the [roadmap](./doc/roadmap/indice_roadmap.md), and target specifications live in [`doc/to_be/`](./doc/to_be/README.md).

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

## Build from source

Requirements: Windows x64, PowerShell, the .NET SDK version pinned in [`global.json`](./global.json), and `git` 2.40 or later in `PATH` for the integration tests, which also need PowerShell 7 (`pwsh`).

From a clean checkout:

```powershell
dotnet build Deprecabile.GitGui.slnx -c Release   # build only
.\build_release.ps1 --testOnly                    # build everything and run the tests that do not need git
.\build_release.ps1 --gitTestOnly                 # run the tests against the git found in PATH
.\build_release.ps1                               # run both suites, then create and verify the portable package
```

The last command installs the verified package in `release\` and writes `artifacts\Deprecabile.GitGui-win-x64.zip`, printing its SHA-256. Packages are marked `DEV` unless `GITGUI_RELEASE_VERSION` is set to `X.Y.Z`. Both folders are ignored by Git. Run `.\build_release.ps1 --help` for all the options.

- `.\measure_release.ps1` measures startup time and memory of the package against the limits in the [architecture document](./doc/architettura.md).
- `.\check_checkout.ps1` fails if the checkout has local changes or a suspended Git operation.

## Documentation

- [Target specifications (`doc/to_be/`)](./doc/to_be/README.md)
- [Architecture (`doc/architettura.md`)](./doc/architettura.md)
- [Design patterns (`doc/design_patterns.md`)](./doc/design_patterns.md)
- [TDD methodology (`doc/metodologia_tdd.md`)](./doc/metodologia_tdd.md)

## License

This project is licensed under the **GNU General Public License v3.0** — see the [LICENSE](./LICENSE) file for details.
