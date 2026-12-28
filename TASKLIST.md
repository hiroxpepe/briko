# TASKLIST

Work items still open for this repository. Any person may put in a new
item; the person who does the work marks it done (`+ [x]`) and puts the
change in as a commit.

<!-- format: v1 | fields: status, id, title, phase -->

+ [x] TASK-001 [PHASE-XX]: Put the main design paper into Basic English
+ [x] TASK-002 [PHASE-XX]: Put the guide for the code helper into Basic English
+ [x] TASK-003 [PHASE-XX]: Put the paper on the order of the scene into Basic English
+ [x] TASK-004 [PHASE-XX]: Put the paper on what is seen into Basic English
+ [x] TASK-005 [PHASE-XX]: Put the notes on the coding rules into Basic English
+ [x] TASK-006 [PHASE-XX]: Put the long roadmap into Basic English
+ [x] TASK-007 [PHASE-XX]: Point two lines of the first page at the right roadmap file
+ [ ] TASK-008 [PHASE-XX]: Move the technical words out of the draft list, on the word of the master
+ [ ] TASK-009 [PHASE-XX]: Give each thing in a level a `uuid`

## Detail

### TASK-001

`docs/briko_spec.md` passes the Basic English check, and its two lines on the old roadmap file name `docs/briko_roadmap.md`. Done on 2026-12-23, with no new word in `draft_words.md`.

### TASK-002

`.github/copilot-instructions.md` passes the Basic English check, and its line on the old roadmap file names `docs/briko_roadmap.md`. Done on 2026-12-23, with no new word in `draft_words.md`.

### TASK-003

`docs/hierarchy_sorter_spec.md` passes the Basic English check. Done on 2026-12-23, with no new word in `draft_words.md`.

### TASK-004

`docs/object_visibility_spec.md` passes the Basic English check. Done on 2026-12-23, with no new word in `draft_words.md`.

### TASK-005

`docs/HANDOFF_coding_standard_rollout.md` passes the Basic English check. It said that the work was not done, and it was: the note now keeps only what still holds. Done on 2026-12-23, with no new word in `draft_words.md`.

### TASK-006

`docs/briko_roadmap.md` passes the Basic English check. Done on 2026-12-23, with no new word in `draft_words.md`.

### TASK-007

`README.md` names `docs/briko_roadmap.md` in its two places. This was so before 2026-12-23; the task was still open.

### TASK-008

Cut out of the old TASK-001 on 2026-11-14, one file to a task, so that each one is 8 hours or less. Some words were put into `draft_words.md` in a hurry, to get `coding_standard.md` and `tech_terms.md` to pass. Some of these are real technical words that should go to `tech_terms.md`, each with its own short sense. This move needs the GO of the master first, word by word. **Done, once**: each word the master names is in `tech_terms.md` with its sense, and no longer in `draft_words.md`.

### TASK-009

Put in on 2026-12-28, on the word of the master, for later. The design is not settled.

What is there now, read from the code and from the 24 levels of `tropika`:

1. A part in the file of a level has the name of its prefab and a number (`variant`). The number is only its place in the row of the same parts, so it is another one when a part is put in or taken out before it.
2. `Importer` does not read `variant`. All parts of one prefab have the same name in the scene.
3. The things that do something are in a file of their own in `tropika`, and are known by their name.

Three sorts of things, from the talk of the same day. The question that parts them: does the way or how hard it is change when the thing is taken out?

| No. | Sort | What is in it | Its `uuid` |
| --- | --- | --- | --- |
| 1 | The frame | Floors, walls, posts, blocks, and all that a body stands on or runs against | Yes |
| 2 | What does something | `levers`, blocks that are pushed or go away, water, hot rock, doors, pieces, enemies | Yes. A `lever` names its door by it |
| 3 | The look | Grass, flowers, fires and flags. No body runs against them | Yes |

The name `Item` is not free for one of them: it is a part that was put in a level here, and a piece that is taken in `germio`. In `tropika` the look is in the zones now, with names that do not begin with `vol_`.

If a level is good is not looked at here. That is `TASK-158` of `modio`. Here it is only looked at if the file is right (`docs/briko_spec.md`, 14.3).
