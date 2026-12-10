# Files that nothing uses are in the top folder

> A point to make better, found on 2026-12-10 at commit `193c4a0`.
> Nothing in the repository was changed. The master decides.

## What stands

"Named by" is the count of other files in the repository that hold the
name of the file.

| No. | File | In since | What it is | Named by |
| --- | --- | --- | --- | --- |
| 1 | `project_all_code.ps1` | 2026-08-08 | A script that puts all the code in one file | 0 |
| 2 | `project_to_zip.ps1` | 2026-08-08 | A script that makes one packed file of the project | 0 |
| 3 | `project_all_code.ps1.meta`, `project_to_zip.ps1.meta` | 2026-08-08 | The `.meta` files of rows 1 and 2 | 0 |
| 4 | `vs.code-workspace.meta` | 2026-08-08 | The Unity id of `vs.code-workspace`, a file that `.gitignore` keeps out of `git` | 0 |

This repository is a Unity package. Every file in its top folder goes
into each game that takes the package.

Not put in the table, as they are kept on purpose: the two files
`Tests~/ConventionTests/tools/*.cs.txt`. Their first lines say they are
for reading only.

## Why it is a problem

+ Rows 1 and 2 go into every game with the package, and do no work
  there.
+ Row 4 is an id for a file that is not in the package.

## A way to put it right

1. The master says if rows 1 and 2 are still in use on his PC. If they
   are, they can be kept outside the package folder, or in a folder
   that ends in `~`, which Unity does not read.
2. Take out row 4, and row 3 with rows 1 and 2.

A `.meta` file is a file of Unity. By the rule of the family the
master makes such a change on his PC, and not the agent.

## Near tasks

None is open for this.

## How it was measured

`git ls-files` for the top folder, `git grep -l -F <name>` for each
file, and `git log --diff-filter=A` for the date.
