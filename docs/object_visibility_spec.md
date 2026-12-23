# Object Visibility UI: The Design

> **Briko Editor Extension — Object Visibility Panel**
>
> A Unity Editor window that stays open. It shows or hides objects by type, and gives the count of each type, while a level is being made.

---

**Document Version**: 1.0
**Last Updated**: 2026-05-05
**Status**: Draft

---

## Table of Contents

| Section | Topic                              |
| ------- | ---------------------------------- |
| 1       | What It Is                         |
| 2       | UI Layout                          |
| 3       | How Show and Hide Work             |
| 4       | Count Display                      |
| 5       | Scene Scanning                     |
| 6       | No Need for the Hierarchy Sorter   |
| 7       | Algorithm Flow                     |
| 8       | Failure Modes                      |

---

## 1. What It Is

The Object Visibility Panel is an **EditorWindow** that stays open. The level designer uses it to show or hide each object type by itself, and to see the counts with one look.

```mermaid
graph LR
    Designer["Level Designer"]
    Panel["Visibility Panel\n(EditorWindow)"]
    Scene["Unity Scene\nGameObjects"]

    Designer -->|"toggle"| Panel
    Panel -->|"SetActive"| Scene
    Scene -->|"count update"| Panel

    style Panel fill:#bbdefb
    style Scene fill:#c8e6c9
```

### 1.1 Menu Entry

```text
Tools > Briko > Object Visibility
```

### 1.2 Window Behavior

+ Can be fixed to a side of the Editor, and stays open in play mode
+ Counts again by itself when the scene changes
+ Has no need for the Hierarchy Sorter: it works before the sort and after it

---

## 2. UI Layout

```mermaid
graph TB
    Window["Briko — Object Visibility"]

    Window --> Header["[ Refresh ]"]
    Window --> Ground["Ground  [10]  [ Show ] [ Hide ]"]
    Window --> Block["Block   [23]  [ Show ] [ Hide ]"]
    Window --> Zone["Zone     [3]  [ Show ] [ Hide ]"]
    Window --> Sep["──────────────────"]
    Window --> All["         [ Show All ] [ Hide All ]"]

    style Window fill:#e3f2fd
    style Ground fill:#c8e6c9
    style Block fill:#bbdefb
    style Zone fill:#ffccbc
```

### 2.1 Per-type Row

Each object type has one row:

| Element     | Description                                |
| ----------- | ------------------------------------------ |
| Type label  | `Ground` / `Block` / `Zone` / future types |
| Count       | Number of instances currently in scene     |
| Show button | Sets all containers of this type active    |
| Hide button | Sets all containers of this type not active|

### 2.2 Global Controls

| Button     | Action                           |
| ---------- | -------------------------------- |
| `Show All` | Shows all object types           |
| `Hide All` | Hides all object types           |
| `Refresh`  | Reads the scene and counts again |

---

## 3. How Show and Hide Work

Show and Hide act on the **container GameObjects**, and not on each prefab in them. So the work is O(1): it is the same however many of them are in a container.

```mermaid
flowchart LR
    Toggle["User clicks Hide Ground"]
    FindContainers["Find all 'grounds' containers\nunder Platform hierarchy"]
    SetActive["SetActive(false)\non each container"]
    Update["Update UI count display"]

    Toggle --> FindContainers --> SetActive --> Update

    style Toggle fill:#fff9c4
    style SetActive fill:#ffcdd2
```

### 3.1 Container Search Strategy

The panel looks for a container by its **name pattern**. The pattern takes the names from before the sort and the names from after it:

```mermaid
flowchart TB
    Scan["Scan Platform children recursively"]
    Check{"Container name?"}

    PreSort["Pre-sort names:\ngrounds_1f, grounds_2f\nblocks_plain, blocks_basic"]
    PostSort["Post-sort names:\n1F/grounds, B1F/grounds\n1F/blocks, B1F/blocks"]

    Collect["Collect matching containers"]

    Scan --> Check
    Check -->|"starts with 'grounds_'\nor equals 'grounds'"| PreSort
    Check -->|"same pattern"| PostSort
    PreSort --> Collect
    PostSort --> Collect

    style PreSort fill:#fff9c4
    style PostSort fill:#c8e6c9
```

### 3.2 Zone Visibility

The zone GameObjects (`vol_*`) are under `Entity`, and not under `Platform`. The panel looks for the `vol_*` pattern in the children of `Entity`, and shows or hides them one by one.

---

## 4. Count Display

A count is the **full number of prefab objects** of that type in the scene, shown or hidden.

```mermaid
graph LR
    Scan["Scan all containers"]
    CountG["Count Ground children\nrecursively"]
    CountB["Count Block children\nrecursively"]
    CountZ["Count Zone children\nunder Entity"]
    Display["Display in panel"]

    Scan --> CountG --> Display
    Scan --> CountB --> Display
    Scan --> CountZ --> Display

    style Display fill:#c8e6c9
```

### 4.1 Count Rules

+ The count has the **hidden** objects in it (to hide an object does not change the count)
+ The count is made again on `Refresh`, or when `EditorSceneManager.sceneChanged` fires
+ An object type of a later time (Enemy, Trap, and so on) is seen from the kind at the start of the prefab name

---

## 5. Scene Scanning

```mermaid
flowchart TB
    Trigger["Scene change detected\nOR Refresh clicked"]
    FindPlatform["Find 'Platform' root"]
    FindEntity["Find 'Entity' root"]
    WalkPlatform["Walk Platform hierarchy\ncollect Ground and Block containers"]
    WalkEntity["Walk Entity children\ncollect vol_* objects"]
    BuildTypeMap["Build type → containers map"]
    UpdateUI["Refresh count display"]

    Trigger --> FindPlatform
    Trigger --> FindEntity
    FindPlatform --> WalkPlatform
    FindEntity --> WalkEntity
    WalkPlatform --> BuildTypeMap
    WalkEntity --> BuildTypeMap
    BuildTypeMap --> UpdateUI

    style Trigger fill:#fff9c4
    style UpdateUI fill:#c8e6c9
```

### 5.1 Type Detection from Prefab Name

The object type comes from the **Kind** part of the prefab name (the first part, before the dimensions):

```text
Ground_10.0x0.5x10.0_Green_1  →  Kind = Ground
Block_1.0x1.0x1.0_Blue_2      →  Kind = Block
Enemy_1.0x2.0x1.0_Red_1       →  Kind = Enemy
```

A new kind is seen by the panel without help, and gets a new row with no change to the code.

---

## 6. No Need for the Hierarchy Sorter

The Visibility Panel works well with **the two** scene structures: the one before the sort and the one after it.

```mermaid
graph TB
    subgraph "Pre-sort structure"
        P1["Platform"]
        P1 --> G1["grounds_1f"]
        P1 --> G2["grounds_2f"]
        P1 --> B1["blocks_plain"]
        P1 --> B2["blocks_basic"]
    end

    subgraph "Post-sort structure"
        P2["Platform"]
        P2 --> F1["1F"]
        F1 --> G3["grounds"]
        F1 --> B3["blocks"]
        P2 --> B1F["B1F"]
        B1F --> G4["grounds"]
        B1F --> B4["blocks"]
    end

    Panel["Visibility Panel\nworks with both"]

    P1 -.-> Panel
    P2 -.-> Panel

    style Panel fill:#bbdefb
```

---

## 7. Algorithm Flow

```mermaid
flowchart TB
    Open(["Open Visibility Panel"])

    Open --> Scan["Scan scene\nbuild type map"]
    Scan --> Display["Display type rows\nwith counts"]

    Display --> Wait["Wait for user action"]

    Wait -->|"Hide Ground"| HideG["SetActive false\nall grounds containers"]
    Wait -->|"Show Ground"| ShowG["SetActive true\nall grounds containers"]
    Wait -->|"Hide All"| HideAll["SetActive false\nall containers"]
    Wait -->|"Show All"| ShowAll["SetActive true\nall containers"]
    Wait -->|"Refresh"| Scan

    HideG --> Wait
    ShowG --> Wait
    HideAll --> Wait
    ShowAll --> Wait

    style Open fill:#bbdefb
    style Display fill:#c8e6c9
```

---

## 8. Failure Modes

```mermaid
graph TB
    Root["Failure modes"]

    Root --> F1["Platform root not found"]
    Root --> F2["No Ground containers found"]
    Root --> F3["Scene change not detected"]

    F1 --> S1["Show warning in panel\nDisable toggle buttons"]
    F2 --> S2["Show count = 0\nButtons still available"]
    F3 --> S3["Manual Refresh button\nas fallback"]

    style F1 fill:#ffcdd2
    style F2 fill:#ffcdd2
    style F3 fill:#ffcdd2
    style S1 fill:#c8e6c9
    style S2 fill:#c8e6c9
    style S3 fill:#c8e6c9
```

| Failure                   | Action                              |
| ------------------------- | ----------------------------------- |
| `Platform` root not found | Show warning, turn the buttons off  |
| No containers found       | Show count = 0, buttons available   |
| Scene change not detected | Press the `Refresh` button by hand  |

---

**End of the first part.**

---

## 9. Implementation Class Design (briko_5_4_1)

### 9.1 Class Responsibilities

```mermaid
classDiagram
    class PrefabNameParser {
        +Parse(name) (prefab, variant)?
        +ParseKind(name) string?
    }

    class FloorDetector {
        +IsGroundsContainer(name) bool
        +IsBlocksContainer(name) bool
    }

    class ObjectVisibilityPanel {
        +OnGUI() void
        -ScanScene() void
        -ToggleContainers(kind, active) void
    }

    ObjectVisibilityPanel ..> PrefabNameParser : uses
    ObjectVisibilityPanel ..> FloorDetector : uses
```

`PrefabNameParser` and `FloorDetector` are pure (`Briko.Editor.Internal`).
`ObjectVisibilityPanel` is a Unity `EditorWindow` (`Briko.Editor`).

### 9.2 New Pure Methods

#### `PrefabNameParser.ParseKind(string name) → string?`

Takes the **Kind** from the start of a prefab name: the part before the dimensions.

```text
Ground_10.0x0.5x10.0_Green_1  →  "Ground"
Block_1.0x1.0x1.0_Plain_Green_3  →  "Block"
Enemy_1.0x2.0x1.0_Red_2  →  "Enemy"
```

The pattern: `^([^_]+)_[\d.]+x[\d.]+x[\d.]+`. It gives back `null` if the name has no dimensions.

#### `FloorDetector.IsGroundsContainer(string name) → bool`

Gives back `true` if the container name fits the pattern of the grounds (before the sort or after it):

+ `"grounds"` (the full name, after the sort)
+ `"grounds_*"` (the start of the name, before the sort, such as `"grounds_1f"` and `"grounds_2f"`)

#### `FloorDetector.IsBlocksContainer(string name) → bool`

Gives back `true` if the container name fits the pattern of the blocks:

+ `"blocks"` (the full name, after the sort)
+ `"blocks_*"` (the start of the name, before the sort, such as `"blocks_plain"` and `"blocks_basic"`)

### 9.3 TDD Test Cases

#### `PrefabNameParser.ParseKind` (7 tests)

| Test                                       | Input                                  | Expected      | Note                            |
| ------------------------------------------ | -------------------------------------- | ------------- | ------------------------------- |
| `ParseKind_GroundName_ReturnsGround`       | `"Ground_10.0x0.5x10.0_Green_1"`       | `"Ground"`    |                                 |
| `ParseKind_BlockName_ReturnsBlock`         | `"Block_1.0x1.0x1.0_Plain_Green_3"`    | `"Block"`     |                                 |
| `ParseKind_EnemyName_ReturnsEnemy`         | `"Enemy_1.0x2.0x1.0_Red_2"`            | `"Enemy"`     | future type                     |
| `ParseKind_BipyramidName_ReturnsBipyramid` | `"Bipyramid_0.5x1.0x0.5_Plain_Blue_1"` | `"Bipyramid"` |                                 |
| `ParseKind_InvalidName_ReturnsNull`        | `"Ground_invalid"`                     | `null`        | no dimensions in the name       |
| `ParseKind_ZoneName_ReturnsNull`           | `"vol_spawn"`                          | `null`        | a zone must NOT get a UI row    |
| `ParseKind_EmptyString_ReturnsNull`        | `""`                                   | `null`        | edge case                       |

#### `FloorDetector.IsGroundsContainer` (7 tests)

| Test                                          | Input          | Expected | Note                      |
| --------------------------------------------- | -------------- | -------- | ------------------------- |
| `IsGroundsContainer_Grounds_ReturnsTrue`      | `"grounds"`    | `true`   | after the sort            |
| `IsGroundsContainer_Grounds1f_ReturnsTrue`    | `"grounds_1f"` | `true`   | before the sort           |
| `IsGroundsContainer_Grounds2f_ReturnsTrue`    | `"grounds_2f"` | `true`   | before the sort           |
| `IsGroundsContainer_Blocks_ReturnsFalse`      | `"blocks"`     | `false`  |                           |
| `IsGroundsContainer_FloorLabel_ReturnsFalse`  | `"1F"`         | `false`  |                           |
| `IsGroundsContainer_UppercaseG_ReturnsFalse`  | `"Grounds"`    | `false`  | only the lower case fits  |
| `IsGroundsContainer_NoSeparator_ReturnsFalse` | `"groundsX"`   | `false`  | no `_` after the name     |

#### `FloorDetector.IsBlocksContainer` (7 tests)

| Test                                         | Input            | Expected | Note                      |
| -------------------------------------------- | ---------------- | -------- | ------------------------- |
| `IsBlocksContainer_Blocks_ReturnsTrue`       | `"blocks"`       | `true`   | after the sort            |
| `IsBlocksContainer_BlocksPlain_ReturnsTrue`  | `"blocks_plain"` | `true`   | before the sort           |
| `IsBlocksContainer_BlocksBasic_ReturnsTrue`  | `"blocks_basic"` | `true`   | before the sort           |
| `IsBlocksContainer_Grounds_ReturnsFalse`     | `"grounds"`      | `false`  |                           |
| `IsBlocksContainer_FloorLabel_ReturnsFalse`  | `"1F"`           | `false`  |                           |
| `IsBlocksContainer_UppercaseB_ReturnsFalse`  | `"Blocks"`       | `false`  | only the lower case fits  |
| `IsBlocksContainer_NoSeparator_ReturnsFalse` | `"blocksX"`      | `false`  | no `_` after the name     |

### 9.4 Files Added (briko_5_4_1)

| File                            | Path                                                                     | Role                                                     |
| ------------------------------- | ------------------------------------------------------------------------ | -------------------------------------------------------- |
| `ObjectVisibilityPanelTests.cs` | `Tests~/IntegrationTests/Scripts/Internal/ObjectVisibilityPanelTests.cs` | NUnit RED→GREEN tests                                    |
| `ObjectVisibilityPanel.cs`      | `Editor/ObjectVisibilityPanel.cs`                                        | Unity EditorWindow (`Tools > Briko > Object Visibility`) |

`IntegrationTests.csproj` has one new line:

```xml
<Compile Include="Scripts\Internal\ObjectVisibilityPanelTests.cs" />
```

---

**End of this document.**
