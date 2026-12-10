# A paper says the work on the coding rules is not done, and it is done

> A point to make better, found on 2026-12-10 at commit `193c4a0`.
> Nothing in the repository was changed. The master decides.

## What stands

`docs/HANDOFF_coding_standard_rollout.md` (in since 2026-08-08) opens
with: "STATUS: IN PROGRESS ... the source fixes are NOT finished and
NOTHING has been committed yet. Do not commit until the whole test
suite is green."

| No. | Fact | Today |
| --- | --- | --- |
| 1 | The convention tests | 99 tests, all pass (one run on 2026-12-10) |
| 2 | The other tests | 99 tests, all pass |
| 3 | Words of the paper that do not pass the word check | 16 |
| 4 | The open task for the paper | `TASK-005`: "Put the notes on the coding rules into Basic English" |

So the paper tells the reader not to commit, in a repository where
the work it is about is in and green.

## Why it is a problem

+ An agent that reads `docs/` takes "Do not commit" as a rule of
  today.
+ `TASK-005` is set to write the paper again in simple words. That is
  work on a paper that no longer says what is true.

## A way to put it right

The master says which:

1. The paper is over: take it out (it stays in `git`), and close
   `TASK-005` as dropped.
2. Some of it still holds: keep those lines only, with the first lines
   put right, and then do `TASK-005` on what is left.

## Near tasks

`TASK-005`. It is about the words of the paper, and not about what the
paper says.

## How it was measured

A reading of the paper, one run of the two test projects, and the word
check of the hook on the paper.
