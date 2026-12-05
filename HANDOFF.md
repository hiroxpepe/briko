# HANDOFF

> New chat starts here. Read this file first, before anything else.

## Read this first, in every new chat

**Read `CLAUDE.md`, in this repository, before any other work.** It
holds the one command that must be run once, for each clone
(`git config core.hooksPath .githooks`), and every rule the agent
holds to, here. **Every other repository in this family holds its own
`CLAUDE.md` too — read that one, in that repository, before any work
begins there.**

## Where things stand

State on 2026-11-07, checked against the code.

| # | Part | State |
| --- | --- | --- |
| 1 | The tool | `Editor/` holds the Scene-to-JSON round trip: `Layout.cs`, `Exporter.cs`, `Importer.cs`, `HierarchySorter.cs`, `ObjectVisibilityPanel.cs`, and the tools of `Internal/` |
| 2 | The tests that run | 99 in `Tests~/ConventionTests`, all pass |
| 3 | The tests that do not run | None is known. `Tests~/IntegrationTests/IntegrationTests.csproj` is in the repository since 2026-11-15. Its 99 tests (7 files) ran again on 2026-11-28, and all passed |
| 4 | Tests behind the code | Done 2026-11-15: the names in `LayoutTests` and `FloorDetectorTests` now match the code. `target_duration_second` is the name of record (the design document, the level data and the test data were changed to it). The 30 tests ran and passed in a temporary project outside the repository. `HierarchySorterTests` (34 tests) and `ObjectVisibilityPanelTests` (21 tests) were not tried: the classes they test use Unity |
| 5 | Phases | `PHASE-01` is in progress (the test set runs since 2026-11-15: `IntegrationTests` 99 and `ConventionTests` 99 pass); `PHASE-02` (the check by hand, in a real Unity) is in progress and needs the master |
| 6 | Open work | `TASK-001` to `TASK-006` (the docs into Basic English, one file to a task), `TASK-007` (two lines of `README.md`), `TASK-008` (the draft words, on the word of the master) |

## Next move

`PHASE-02` needs the master's own hand in a real Unity (see `docs/briko_roadmap.md` §6). `TASK-001` and `TASK-002`: the Basic English part is done
(2026-11-15); three lines still point at the old file name `docs/development_plan_v1_detail_JP.md` (`docs/briko_spec.md` lines 1025 and 1555,
`.github/copilot-instructions.md` line 299).

## Giving a change to the master (the ask file)

This place cannot push to GitHub. A change goes to the master as an
ask file, and Webio pushes it from the PC of the master.

1. Make the change in a copy here, and run the checks of this
   repository.
2. Give the master one commit message, with its length, and wait for
   an OK.
3. Make the ask with `webio make-push <folder> "<message>" --out
   <folder>` (the program is in `app/src/CLI` of opinio). It runs the
   hooks, and makes `webio-ask-<id>.zip` only if they pass.
4. Give the file in the chat. The master clicks it in Webio, reads
   each file on the GO screen, and says Yes. Webio pushes, and the
   answer comes back in the same chat:
   `pushed <commit id> into refs/heads/master`.
5. When this place cannot get the newest head from GitHub, give that
   id with `--parent <commit id>`, and keep a copy with the same files
   as that commit.
6. For a change to more than one repository at once, make one group
   ask with
   `webio make-group "<message>" --out <folder> <folder> <folder> ...`.
   The master says Yes one time, and the answer is a list, one for each
   repository.

The rules of the ask file are in `docs/webio_bridge.md` of opinio.
