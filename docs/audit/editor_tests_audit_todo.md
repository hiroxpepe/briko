# Most of the editor code has no test

> A point to make better, found on 2026-12-11 at commit `6143ced`.
> Nothing in the repository was changed. The master decides.

## What stands

`Tests~/IntegrationTests/IntegrationTests.csproj` builds 4 files of
`Editor/` into the test program: `Layout.cs`, `FloorDetector.cs`,
`GridSnapper.cs` and `PrefabNameParser.cs`. The other 7 files are in no
test project.

| No. | Part | Files | Lines of code | Lines a test runs |
| --- | --- | --- | --- | --- |
| 1 | In the test project | 4 | 215 | 162 of 163 (99.4 in every 100) |
| 2 | In no test project | 7 | 809 | none |

The 7 files, with their lines of code: `HierarchySorter.cs` 234,
`Exporter.cs` 191, `ObjectVisibilityPanel.cs` 149, `Importer.cs` 109,
`ImportMenu.cs` 54, `ExportMenu.cs` 45 and `BrikoLog.cs` 27. Each one
uses `UnityEngine` or `UnityEditor`.

A line of code is a line that is not blank and not a comment. A line a
test runs is a line that holds a step the program takes, and that the
tests did take.

## Why it is a problem

+ The export, the import and the sort of the hierarchy are the work of
  the tool. 809 lines of that work are never run by a test.
+ The 4 files that are tested show that this works: the tests run
  nearly every line of them.

## A way to put it right

The master says which:

1. Move the plain logic out of the Unity types, build it into the test
   project like the 4 files, and test it.
2. Leave it. The 7 files only join to Unity, and a run in Unity is the
   check.

Not checked: how much of the 809 lines is plain logic, and how much
needs Unity. Unity is not on this work place.

## Near tasks

None. No open task in `TASKLIST.md` names these 7 files.

## How it was measured

The tests of `IntegrationTests` were run once with a line counter
(`coverlet`) on a copy outside the repository. The counter was added to
the copy only. The 99 tests passed.
