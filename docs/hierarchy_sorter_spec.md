# Hierarchy Sorter: The Design

> **Briko Editor Extension — Hierarchy Alignment Mode**
>
> Puts the Unity scene hierarchy in order by floor, by itself, and moves no prefab in world space.

---

**Document Version**: 1.0
**Last Updated**: 2026-05-05
**Status**: Draft

---

## Table of Contents

| Section | Topic                           |
| ------- | ------------------------------- |
| 1       | What It Is                      |
| 2       | Floor Detection                 |
| 3       | The Floor of a Block            |
| 4       | The Floor of a Landing or Way   |
| 5       | New Numbers for the Variants    |
| 6       | Output Hierarchy                |
| 7       | What the Exporter Has to Read   |
| 8       | Algorithm Flow                  |
| 9       | Failure Modes                   |

---

## 1. What It Is

The Hierarchy Sorter is a Unity Editor tool that puts the GameObjects of a scene into a hierarchy made of floors. It works **on the scene hierarchy only**: the world position of a prefab is never changed.

```mermaid
graph LR
    Before["Before\nPlatform\n├── grounds_1f\n├── grounds_2f\n├── blocks_plain\n└── blocks_basic"]
    After["After\nPlatform\n├── 2F\n│   ├── grounds\n│   └── blocks\n├── 1F\n│   ├── grounds\n│   └── blocks\n└── B1F\n    ├── grounds\n    └── blocks"]

    Before -->|"Sort"| After

    style Before fill:#fff9c4
    style After fill:#c8e6c9
```

### 1.1 What It Does

+ Puts each Ground and Block prefab under a floor container (`2F`, `1F`, `B1F`, ...)
+ Gives the variants of each floor new numbers at the end of the name (`_1`, `_2`, `_3`, ...)
+ Does not change any world position, rotation, or scale

### 1.2 What It Does Not Do

+ Move any prefab in 3D space
+ Change any prefab asset
+ Change the game logic, or what a zone does

### 1.3 Menu Entry

```text
Tools > Briko > Sort Hierarchy by Floor
```

---

## 2. Floor Detection

### 2.1 Floor Reference Grounds

Only a Ground prefab with **X ≥ 5.0m and Z ≥ 5.0m** is used as a floor anchor.

```mermaid
flowchart TB
    Input["All Ground prefabs in scene"]
    Input --> Parse["Parse dimensions from prefab name\ne.g. Ground_10.0x0.5x10.0_Green_1\n→ X=10.0, Y=0.5, Z=10.0"]
    Parse --> Check{"X ≥ 5.0m\nAND Z ≥ 5.0m?"}
    Check -->|yes| Floor["Floor anchor\nused for floor detection"]
    Check -->|no| Landing["Landing / corridor\nassigned later"]

    style Floor fill:#c8e6c9
    style Landing fill:#fff9c4
```

| Prefab dimensions   | Role               |
| ------------------- | ------------------ |
| `10.0 × 0.5 × 10.0` | Floor anchor       |
| `5.0 × 0.5 × 5.0`   | Floor anchor       |
| `2.5 × 0.5 × 2.5`   | Landing or way     |

### 2.2 Surface Y Calculation

The **surface Y** of a Ground prefab is its top face in world space:

```text
surface_Y = prefab_position_Y + (prefab_height / 2)
           = prefab_position_Y + 0.25
```

### 2.3 Floor Numbering

Every floor anchor is put in order by surface Y, from the top down. The floor whose surface Y has **Y = 0m** in it is **1F**. The floors over it are **2F, 3F, ...** and the floors under it are **B1F, B2F, ...**

```mermaid
graph TB
    subgraph "Level_2 example"
        F2["2F  — surface Y = +1.25m"]
        F1["1F  — surface Y = -0.25m  ← contains Y=0"]
        B1["B1F — surface Y = -2.75m"]
        B2["B2F — surface Y = -5.25m"]
    end

    F2 --- F1
    F1 --- B1
    B1 --- B2

    style F1 fill:#c8e6c9
    style F2 fill:#bbdefb
    style B1 fill:#fff9c4
    style B2 fill:#ffccbc
```

### 2.4 Travel Direction Detection

The floor of a landing is based on the travel direction of the level. The tool reads that direction from the positions of the zones.

```mermaid
flowchart LR
    Spawn["vol_spawn\nposition Y"]
    Exit["vol_exit\nposition Y"]
    Compare{"spawn_Y > exit_Y?"}
    Descend["Descend\nlandings → lower floor"]
    Ascend["Ascend\nlandigns → upper floor"]

    Spawn --> Compare
    Exit --> Compare
    Compare -->|yes| Descend
    Compare -->|no| Ascend

    style Descend fill:#bbdefb
    style Ascend fill:#c8e6c9
```

---

## 3. The Floor of a Block

Each Block prefab goes to the floor whose surface Y is **not more than 1.4m under the position Y of the block**.

The limit of 1.4m comes from the height of the character (about 1.4m): any block the character can get to from the surface of a floor is part of that floor.

```mermaid
flowchart TB
    Block["Block world position Y"]
    Floors["All floor surface Y values\n(sorted descending)"]
    Find["Find floor where:\nfloor_surface_Y ≤ block_Y\nAND block_Y - floor_surface_Y ≤ 1.4m"]
    Assign["Assign block to that floor"]
    NoFloor["No matching floor\nAssign to nearest floor below"]

    Block --> Find
    Floors --> Find
    Find -->|found| Assign
    Find -->|not found| NoFloor

    style Assign fill:#c8e6c9
    style NoFloor fill:#fff9c4
```

---

## 4. The Floor of a Landing or Way

A Ground prefab with X < 5.0m or Z < 5.0m is a landing, or a narrow way between two places. Its floor is based on the travel direction.

```mermaid
flowchart TB
    Landing["Landing prefab\nsurface Y known"]
    Direction{"Travel direction?"}

    Descend["Descend mode\nAssign to nearest floor BELOW\n(surface_Y of landing ≥ floor_surface_Y)"]
    Ascend["Ascend mode\nAssign to nearest floor ABOVE\n(surface_Y of landing ≤ floor_surface_Y)"]

    Landing --> Direction
    Direction -->|descend| Descend
    Direction -->|ascend| Ascend

    style Descend fill:#bbdefb
    style Ascend fill:#c8e6c9
```

---

## 5. New Numbers for the Variants

After the sort, each prefab in a floor container gets a new number, **for each prefab `base_name`**, in **group order**. A group is kept in one run: every prefab of one type comes first, then every prefab of the next type, and so on.

```mermaid
flowchart LR
    Collect["Collect all prefabs\nin floor container"]
    GlobalSort["Sort ALL items globally\nby Z ascending then X ascending\n(determines group order)"]
    CollectGroups["Collect unique base_names\nin first-appearance order"]
    OutputGroups["For each group in order:\n  output items Z/X sorted\n  numbered _1, _2, ..."]

    Collect --> GlobalSort --> CollectGroups --> OutputGroups

    style OutputGroups fill:#c8e6c9
    style CollectGroups fill:#bbdefb
```

### 5.1 Group Order Rule

The **order of the groups** is the order in which each `base_name` is first seen in the full list, sorted by Z and then by X.

```text
Example — 1F blocks (global Z order):
  Plain(z=2.5) ← FIRST Plain → Plain group is 1st
  0.5  (z=3.25) ← FIRST 0.5 → 0.5 group is 2nd
  Green(z=4.0)  ← FIRST Green → Green group is 3rd
  Plain(z=6.75)
  Plain(z=15.75)
  Green(z=16.25)
  Plain(z=25.75)
  Green(z=25.5)
  Green(z=30.75)

Output (grouped):
  Block_1.0x1.0x1.0_Plain_Green_1  (z=2.5)   ← Plain group all together
  Block_1.0x1.0x1.0_Plain_Green_2  (z=6.75)
  Block_1.0x1.0x1.0_Plain_Green_3  (z=15.75)
  Block_1.0x1.0x1.0_Plain_Green_4  (z=25.75)
  Block_0.5x0.5x0.5_Green_1        (z=3.25)  ← 0.5 group
  Block_1.0x1.0x1.0_Green_1        (z=4.0)   ← Green group all together
  Block_1.0x1.0x1.0_Green_2        (z=16.25)
  Block_1.0x1.0x1.0_Green_3        (z=25.5)
  Block_1.0x1.0x1.0_Green_4        (z=30.75)
```

### 5.2 The Reasons

+ Each prefab type (`base_name`) has its own numbers, starting from `_1`
+ Every prefab of the same type is in one run in the Hierarchy
+ The group order is the same every time: it comes from the smallest Z of each type
+ The designer sees all of `Ground_10`, all of `Ground_5`, and all of `Ground_2.5` as separate groups

### 5.3 Name Format

```text
{prefab_base_name}_{variant_number}

Groups are output in first-appearance Z order. Within each group: Z asc → X asc.
```

### 5.3 The Game Logic Is Safe

Ground and Block objects have no game logic in them. Only the `vol_*` zone GameObjects under `Entity` take care of events and triggers. So a new number on a Ground or Block variant never breaks the game logic.

---

## 6. Output Hierarchy

```mermaid
graph TB
    Platform["Platform"]

    Platform --> F2["2F"]
    Platform --> F1["1F"]
    Platform --> B1["B1F"]
    Platform --> B2["B2F"]

    F2 --> F2g["grounds"]
    F2 --> F2b["blocks"]
    F1 --> F1g["grounds"]
    F1 --> F1b["blocks"]
    B1 --> B1g["grounds"]
    B1 --> B1b["blocks"]
    B2 --> B2g["grounds"]
    B2 --> B2b["blocks"]

    F2g --> G1["Ground_5.0x0.5x5.0_Blue_1"]
    F2g --> G2["Ground_5.0x0.5x5.0_Blue_2"]
    F1g --> G3["Ground_10.0x0.5x10.0_Blue_1"]
    F1g --> G4["Ground_2.5x0.5x2.5_Blue_2"]
    F1b --> B["Block_1.0x1.0x1.0_Blue_1"]

    style F1 fill:#c8e6c9
    style F2 fill:#bbdefb
    style B1 fill:#fff9c4
    style B2 fill:#ffccbc
```

### 6.1 Container Naming Rules

| Container          | Name      | Example      |
| ------------------ | --------- | ------------ |
| Floor above ground | `{N}F`    | `2F`, `3F`   |
| Ground floor       | `1F`      | `1F`         |
| Floor below ground | `B{N}F`   | `B1F`, `B2F` |
| Ground container   | `grounds` | `grounds`    |
| Block container    | `blocks`  | `blocks`     |

---

## 7. What the Exporter Has to Read

The Exporter has to be changed so that it reads the new hierarchy structure.

### 7.1 Previous Structure (v1)

```text
Platform
├── grounds_1f     ← prefix-based detection
├── grounds_2f
├── blocks_plain   ← prefix-based detection
└── blocks_basic
```

### 7.2 New Structure (post-sort)

```text
Platform
├── 1F
│   ├── grounds    ← fixed name under floor container
│   └── blocks
└── B1F
    ├── grounds
    └── blocks
```

### 7.3 Exporter Update Logic

```mermaid
flowchart TB
    Walk["Walk Platform children"]
    Check{"Child name matches\nfloor pattern?\n1F / 2F / B1F ..."}
    Floor["Read floor label from container name"]
    GroundC["Find 'grounds' child\ncollect Ground items"]
    BlockC["Find 'blocks' child\ncollect Block items"]
    Legacy["Legacy fallback:\nname starts with 'grounds_' or 'blocks_'"]

    Walk --> Check
    Check -->|yes| Floor
    Check -->|no| Legacy
    Floor --> GroundC
    Floor --> BlockC

    style Floor fill:#c8e6c9
    style Legacy fill:#fff9c4
```

The Exporter still reads the old names too, so a scene that was never sorted goes out without error.

---

## 8. Algorithm Flow

```mermaid
flowchart TB
    Start(["Sort Hierarchy by Floor"])

    Start --> FindPlatform["Find 'Platform' root GameObject"]
    FindPlatform --> ParseGrounds["Collect all Ground prefabs\nparse dimensions from name"]
    ParseGrounds --> FilterFloor["Filter: X ≥ 5.0m AND Z ≥ 5.0m\n→ floor anchors"]
    FilterFloor --> CalcSurface["Calculate surface Y\n= prefab_Y + 0.25"]
    CalcSurface --> UniqueY["Collect unique surface Y values"]
    UniqueY --> AssignFloors["Assign floor labels\n1F at Y=0, 2F above, B1F below"]

    AssignFloors --> DetectDir["Detect travel direction\nvol_spawn Y vs vol_exit Y"]
    DetectDir --> AssignLandings["Assign landings to floors\nbased on direction"]
    AssignLandings --> AssignBlocks["Assign blocks to floors\nwithin 1.4m of surface Y"]

    AssignBlocks --> BuildHierarchy["Build new hierarchy\nPlatform > floor > grounds/blocks"]
    BuildHierarchy --> Reparent["Reparent GameObjects\n(positions unchanged)"]
    Reparent --> Renumber["Renumber variants\nZ asc → X asc within floor"]
    Renumber --> Done(["Sort complete"])

    style Start fill:#bbdefb
    style Done fill:#c8e6c9
```

---

## 9. Failure Modes

```mermaid
graph TB
    Root["Failure modes"]

    Root --> F1["No floor anchor found\n(all grounds < 5.0m)"]
    Root --> F2["vol_spawn or vol_exit missing\n(direction unknown)"]
    Root --> F3["Block not within 1.4m of any floor\n(floating block)"]
    Root --> F4["Platform root not found"]

    F1 --> S1["Log warning\nAbort sort"]
    F2 --> S2["Log warning\nDefault to descend mode"]
    F3 --> S3["Log warning\nAssign to nearest floor below"]
    F4 --> S4["Log error\nAbort sort"]

    style F1 fill:#ffcdd2
    style F2 fill:#ffcdd2
    style F3 fill:#ffcdd2
    style F4 fill:#ffcdd2
    style S1 fill:#c8e6c9
    style S2 fill:#c8e6c9
    style S3 fill:#c8e6c9
    style S4 fill:#c8e6c9
```

| Failure                          | Action                                     |
| -------------------------------- | ------------------------------------------ |
| No floor anchor found            | Log warning, stop                          |
| `vol_spawn` / `vol_exit` missing | Log warning, take the way down as the rule |
| Block that fits no floor         | Log warning, use the nearest floor below   |
| `Platform` root not found        | Log error, stop                            |

Briko never crashes on strange data. A result with some parts missing, and a warning in the log, is better than no result at all.

---

## 11. The Same Result Every Time (briko_5_4_3)

`Sort Hierarchy by Floor` has to give the same result when it is run again and again on the same scene.

### 11.1 A Second Run Is Safe

On a second run, `old_containers` holds the floor containers that are there (`1F`, `2F`, `B1F`, ...). The `childCount` of these is not zero, because the empty `grounds` and `blocks` containers are still in them. So the check before a container is taken out **must NOT use `childCount == 0`**: the old containers are always taken out.

```mermaid
flowchart TB
    Old["old_containers captured\n(before new containers built)"]
    Reparent["All prefab items reparented\nto new floor containers"]
    Destroy["DestroyImmediate unconditionally\n(no childCount check)"]

    Old --> Reparent --> Destroy

    style Destroy fill:#ffcdd2
```

The rule that says a container is part of the structure (so it is safe to take out) is:

```text
IsStructuralContainer(name) =
    IsFloorContainer(name)     // 1F, 2F, B1F, ...
    OR IsGroundsContainer(name)  // grounds, grounds_1f, ...
    OR IsBlocksContainer(name)   // blocks, blocks_plain, ...
```

### 11.2 Variant Sibling Order

After `RenumberContainerChildren`, the sibling order has to be set again, so that the Unity Hierarchy shows the children from the smallest Z to the largest, then from the smallest X to the largest. This is the same order as the variant numbers.

`SetSiblingIndex(i)` is called on each child after it gets its new name, so that:

+ The child with `_1` comes first
+ The child with `_2` comes second
+ And so on, to the last child

The check: `IsVariantOrderValid(items_in_sibling_order)` looks at each `base_name`, and says if its variants go up one by one from `_1`.

---

**End of the first part.**

---

## 10. Implementation Class Design (briko_5_4_1)

### 10.1 Class Responsibilities

```mermaid
classDiagram
    class FloorDetector {
        +ParseDimensions(name) (x,y,z)?
        +IsFloorAnchor(x, z) bool
        +CalcSurfaceY(prefab_y) float
        +AssignFloorLabels(surface_y_values_desc) List
        +AssignBlockToFloor(block_y, floors_desc) string
        +IsDescending(spawn_y, exit_y) bool
        +IsFloorContainer(name) bool
        +RenumberVariants(items) List~string~
    }

    class HierarchySorter {
        +SortHierarchyByFloor() void
    }

    HierarchySorter ..> FloorDetector : uses
```

`FloorDetector` (pure, `Briko.Editor.Internal`): all the logic that does not need Unity.  
`HierarchySorter` (Unity Editor, `Briko.Editor`): the work on the scene hierarchy only.

### 10.2 New FloorDetector Methods

#### IsFloorContainer(string name) → bool

Gives back `true` if `name` is the label of a floor container.

+ The ground floor, or over it: the pattern `^\d+F$` → `"1F"`, `"2F"`, `"3F"` ...
+ Under the ground floor: the pattern `^B\d+F$` → `"B1F"`, `"B2F"` ...
+ Only the upper case `F` fits; the lower case one does not.

`HierarchySorter` uses it to tell a floor container from `grounds`, `blocks` and `Platform` when it goes through the hierarchy after the sort. `Exporter` (Task C) uses it for the same reason.

#### RenumberVariants(`List<(string base_name, float x, float z)>` items) → `List<string>`

Sorts `items` from the smallest **Z** to the largest, then from the smallest **X** to the largest. Then it gives back the new names, with `_1`, `_2`, ... at the end, one after the other.

+ In: a list of `(prefab_base_name, world_x, world_z)` for all the items in one container
+ Out: the list of new names, group by group, each group in the sorted order
+ An empty list in → an empty list out (no crash)
+ When one container has more than one base name, the numbers of each base name start from `_1`, and the names of one base name are kept in one run (5.1)

### 10.3 HierarchySorter Menu Entry

```text
Tools > Briko > Sort Hierarchy by Floor
```

Made as `[MenuItem]` in `Editor/HierarchySorter.cs`, namespace `Briko.Editor`.

---

**End of this document.**
