# Briko

> **A Tool That Builds a Level Out of Blocks, for Germio**
>
> An LLM makes a Unity level, going both ways between a Scene and JSON.

[![Unity](https://img.shields.io/badge/Unity-6%20LTS-black?logo=unity)](https://unity.com/)
![Package](https://img.shields.io/badge/package-0.1.0-orange)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

---

## In half a minute

1. **What it is.** A Unity Editor add-on that turns a 3D level scene into
   clean JSON, and builds the same scene back from that JSON.
2. **Why.** An LLM cannot put 3D shapes in space, but it can write JSON. So
   Briko turns space into JSON.
3. **How it keeps the LLM honest.** The choices are cut down to a small,
   fixed set: ready-made shapes, a 0.25 m grid, four turns.
4. **What is true today.** The numbers are in "Where it stands today". Each
   one was measured by running the tests in this repository.

---

## What is Briko?

**Briko** (the Esperanto word for *brick*) turns a 3D level scene into
well-formed JSON, and can build that same scene back again from the JSON. The
JSON is made so that a **Large Language Model can read it and write it**. An
LLM can be handed a real level, and asked to make new forms of it, sequels, or
whole new stages.

Briko is the **set-design half** of a pair of tools. Its sibling,
[Germio](https://github.com/hiroxpepe/germio), handles the scenario's own
logic: state, rules, moves from one state to the next. Together, they let a
game be built with an LLM's help, with no loss of creative control.

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef claude fill:#FFE0C2,stroke:#F7893B,color:#343A4A
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A

    SCENE1["Unity Scene: Level 1"]:::normal
    JSON1["level_layout.json"]:::normal
    LLM["LLM: makes a new form"]:::claude
    JSON2["level_layout_v2.json"]:::normal
    SCENE2["Unity Scene: Level 2"]:::normal

    SCENE1 -->|Briko Export| JSON1
    JSON1 --> LLM --> JSON2
    JSON2 -->|Briko Import| SCENE2
```

---

## Where it stands today

Measured on 2026-12-21, on the master branch.

| No. | What | Result |
| --- | --- | --- |
| 1 | `Tests~/IntegrationTests`, run with `dotnet test` | 99 passed, 0 failed |
| 2 | `Tests~/ConventionTests` | 99 passed, 0 failed |
| 3 | C# files in `Editor/` | 11 |
| 4 | Lines of the sample `level_layout.json` (Level 1) | 221 |

The phases, from `ROADMAP.md`:

| No. | Phase | State |
| --- | --- | --- |
| 1 | PHASE-01: build a Scene-to-JSON round trip for a level | in progress; the test set runs |
| 2 | PHASE-02: check the round trip on a real level, by hand | in progress; it needs the master's hand in a real Unity |
| 3 | PHASE-XX: work that does not fit the two above | in progress |

Not yet done: the round trip has **not** been checked by hand in a real
Unity. No sandbox can check it on its own. The `Exporter`, the `Importer` and
the menus need the Unity API, so they have no test in this repository.

---

## Why Briko?

> **"An LLM cannot put 3D shapes in space in any real, working way."**

This was the starting fact that led to Briko. Ask Claude or GPT to "design a
level like Mario's" and back comes 60 points in space that do not fit
together at all, with platforms floating in the air and jumps no one could
ever make. When an LLM has to reason about space with no real limit, it makes
up facts that are not true, badly and often.

Briko gets around this by **making the LLM's own choices smaller**:

| No. | An open-ended problem | Briko's own, narrow answer |
| --- | --- | --- |
| 1 | "Put a block somewhere that makes sense" | Pick from a fixed list of ready-made shapes |
| 2 | "Pick X, Y, Z points" | Snap to a 0.25 m grid |
| 3 | "Set the turn" | Pick from `{0, 90, 180, 270}` degrees |
| 4 | "See a whole 3D scene in your mind" | Edit a JSON list, a thing an LLM is very good at |

By cutting the space of choice down to **a small, fixed set of words the LLM
can really reason about**, Briko turns level design from a problem with no
clean answer into **a problem the LLM can finish on its own, one small step at
a time**.

---

## Briko against Germio: a script against a set

The simplest way to see it: **Germio writes the script; Briko builds the
stage.** The two never overlap.

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A

    G["Germio = the script (logic)<br/>State · Rule · Command · Next"]:::normal
    B["Briko = the set (space)<br/>Block · Floor · Grid"]:::normal

    G -->|the only tie: a zone_id string| B
```

The **only tie** between the two is a `zone_id` string. When the player steps
into a Briko zone, Germio's own runtime sees a `zone_id` event, and decides
what happens next. Neither side knows anything else about the other. This
split is not open for debate: joining the two would break both.

Which way things may depend, as a strict rule:

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    classDef yes fill:#CFF0D6,stroke:#343A4A,color:#343A4A
    classDef no fill:#FBD0D5,stroke:#DD4656,color:#343A4A

    BRIKO["Briko"]:::normal
    GERMIO["Germio"]:::yes
    GAME["code made for one game alone"]:::no

    BRIKO -->|may point to, one way only| GERMIO
    GERMIO -. never points to .-> BRIKO
    BRIKO -. never points to .-> GAME
```

+ **Briko to Germio**: a one-way tie is allowed (it is not used yet).
+ **Germio to Briko**: not allowed at all. It would make a circle of
  dependence.
+ **Briko to code made for one game alone**: not allowed at all. Briko is a
  general tool.

---

## How it works

### Going both ways

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
sequenceDiagram
    participant Person as Person
    participant Unity as Unity Editor
    participant Json as level_layout.json
    participant Llm as LLM

    Person->>Unity: builds a scene by hand
    Unity->>Json: Export
    Json->>Llm: the level as JSON
    Llm-->>Json: a new form of the level
    Json->>Unity: Import, a new scene
    Person->>Unity: small changes by hand
    Unity->>Json: Export again, an updated JSON
```

Most level-making tools only go **one way**: a tool puts out a level, and the
moment a person changes it by hand in Unity, the JSON and the real scene fall
out of step, and no one can say which one is true. Briko fixes this by
treating **Scene to JSON** as a first-class act, not a thing added on later.
This is what lets a person and an LLM take turns, while the JSON stays the one,
true record.

Since each choice is a fixed, whole-number one, the change from Scene to JSON
and back is made to lose nothing:

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    classDef yes fill:#CFF0D6,stroke:#343A4A,color:#343A4A

    A["Scene"]:::normal
    B["JSON"]:::normal
    C["Scene, built again"]:::yes

    A -->|Export| B
    B -->|Import| C
```

The tests check this round trip on the data model (`RoundTripTests`). The
round trip through a real Unity scene is the open work of PHASE-02.

---

## Quick start

### What you need first

+ **Unity 6 LTS**, or **Unity 2022.3 and up**
+ **the .NET SDK**, only to run the tests

### Putting it in (as a UPM `file:` reference)

In your own Unity project's `Packages/manifest.json`:

```jsonc
{
  "dependencies": {
    "com.meowtoon.briko": "file:../../briko",
    "com.unity.nuget.newtonsoft-json": "3.2.1"
  }
}
```

Change the path to match where you put this repository.

### How to use it

Once it is in, four items show up under `Tools > Briko` in the Unity Editor:

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A

    MENU["Tools > Briko"]:::normal
    EXPORT["Export Active Scene to JSON..."]:::normal
    IMPORT["Import JSON to New Scene..."]:::normal
    SORT["Sort Hierarchy by Floor"]:::normal
    VIEW["Object Visibility"]:::normal

    MENU --> EXPORT
    MENU --> IMPORT
    MENU --> SORT
    MENU --> VIEW
```

| No. | Item | What it does |
| --- | --- | --- |
| 1 | **Export Active Scene to JSON...** | writes out the open scene's own `Platform` and `Entity` trees into one JSON file |
| 2 | **Import JSON to New Scene...** | reads a JSON file and builds a new scene, with each shape put in place and every zone marked |
| 3 | **Sort Hierarchy by Floor** | puts the scene hierarchy in order by floor, without moving any prefab in world space (`docs/hierarchy_sorter_spec.md`) |
| 4 | **Object Visibility** | a window to show or hide objects by type, with a count for each type (`docs/object_visibility_spec.md`) |

---

## The JSON form

Briko's own JSON can be read by a person, and is easy for an LLM to work
with. Here is its smallest form:

```json
{
  "layout_id": "tropika_stage_01",
  "grid_unit": 0.25,
  "target_duration_second": 180,
  "background_music_track": "track_01_tropika_morning.mp3",
  "platforms": [
    {
      "floor": "1f",
      "grounds": [
        {
          "prefab": "Ground_10.0x0.5x10.0_Green",
          "variant": 1,
          "position": [0, 0, 0]
        }
      ],
      "blocks": [
        {
          "prefab": "Block_1.0x1.0x1.0_Plain_Green",
          "variant": 3,
          "position": [2, 0.5, 3]
        }
      ],
      "zones": [
        {
          "zone_id": "vol_boss_start",
          "position": [20, 0.5, 15]
        }
      ]
    }
  ]
}
```

A real level, with 221 lines, is in `level_layout.json` (Level 1).

### The data model

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
classDiagram
    class Root {
        +string layout_id
        +float grid_unit
        +int target_duration_second
        +string background_music_track
        +List~Platform~ platforms
    }
    class Platform {
        +string floor
        +List~Item~ grounds
        +List~Item~ blocks
        +List~Zone~ zones
    }
    class Item {
        +string prefab
        +int variant
        +float[] position
        +int rotation_y
    }
    class Zone {
        +string zone_id
        +float[] position
    }

    Root --> Platform
    Platform --> Item : grounds and blocks
    Platform --> Zone
```

### The rules behind the design

| No. | Rule | Why |
| --- | --- | --- |
| 1 | **Only whole-number steps of grid_unit** | this removes any slow drift in float values; an LLM can never put something "almost on the grid" |
| 2 | **rotation_y is one of {0, 90, 180, 270}** | a fixed, small set of choices makes intent plain and clear |
| 3 | **The shape's name and its variant are kept apart** | the LLM picks from a fixed, finite list; how it looks stays apart from where it sits |
| 4 | **No materials, no scale changes** | these are already baked into each ready-made shape, so the LLM has nothing left to make up facts about |

---

## The code, in its places

```text
briko/
├── Editor/                       (all code here runs in the Editor alone)
│   ├── Exporter.cs               (Scene to Root)
│   ├── ExportMenu.cs             (the Tools/Briko/Export menu)
│   ├── Importer.cs               (Root to Scene)
│   ├── ImportMenu.cs             (the Tools/Briko/Import menu)
│   ├── HierarchySorter.cs        (Sort Hierarchy by Floor)
│   ├── ObjectVisibilityPanel.cs  (the Object Visibility window)
│   ├── BrikoLog.cs               (the log)
│   ├── Internal/
│   │   ├── PrefabNameParser.cs   (reads the naming rule)
│   │   ├── GridSnapper.cs        (snaps to the 0.25 m grid)
│   │   └── FloorDetector.cs      (finds the floor of an object)
│   └── Model/
│       └── Layout.cs             (Root, Platform, Item, Zone)
├── Tests~/                       (hidden from Unity, seen by dotnet)
│   ├── IntegrationTests/
│   └── ConventionTests/
├── docs/                         (the design, the roadmap, the two Editor designs)
├── level_layout.json             (the real Level 1)
└── package.json
```

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A

    EDITOR["Briko.Editor<br/>Exporter · Importer · ExportMenu · ImportMenu<br/>HierarchySorter · ObjectVisibilityPanel"]:::normal
    INTERNAL["Briko.Editor.Internal<br/>PrefabNameParser · GridSnapper · FloorDetector"]:::normal
    MODEL["Briko.Editor.Model<br/>Root · Platform · Item · Zone"]:::normal
    TESTS["Briko.Tests<br/>plain C#, no Unity"]:::normal

    EDITOR --> INTERNAL
    EDITOR --> MODEL
    TESTS --> INTERNAL
    TESTS --> MODEL
```

### The line of a Sort

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A

    SCAN["Scan the scene for prefabs"]:::normal
    FLOOR["FloorDetector: find the floor of each one"]:::normal
    ASSIGN["Assign each block, landing and corridor to a floor"]:::normal
    RENUMBER["Renumber the variants"]:::normal
    OUT["Put the objects under the floors, with no move in world space"]:::normal

    SCAN --> FLOOR --> ASSIGN --> RENUMBER --> OUT
```

The steps follow the section names of `docs/hierarchy_sorter_spec.md`.
That design is a draft, so the code may differ from it.

---

## Naming rules

Briko follows the rules of [Stemic](https://github.com/hiroxpepe/stemic) (the
parent game project) with care. The key rules:

| No. | Part | Rule | Example |
| --- | --- | --- | --- |
| 1 | A class's own name | one word, with no prefix for this project | `Exporter`, not `BrikoExporter` |
| 2 | A public property (on a data class) | `snake_case`, to match the JSON's own keys | `layout_id`, `grid_unit` |
| 3 | A public property (any other kind) | `camelCase` | `home`, `beat`, `mode` |
| 4 | A private field | `_snake_case` | `_do_update`, `_jump_power` |
| 5 | A local variable or argument | `snake_case` | `base_path`, `grid_unit` |
| 6 | A constant | `ALL_CAPS` | `GRID_UNIT`, `MENU_ROOT` |
| 7 | A method call made for this project | **always give each argument its own name** | `Snap(raw: pos, grid_unit: 0.25f)` |

Turning data into JSON uses no `[JsonProperty]` tags at all: each property's
own name is used, straight, as the JSON's own key. `Tests~/ConventionTests`
holds these rules as tests.

---

## Running the tests

```sh
dotnet test Tests~/IntegrationTests/IntegrationTests.csproj
dotnet test Tests~/ConventionTests/Briko.Tests.Convention.csproj
```

One test group alone:

```sh
dotnet test Tests~/IntegrationTests/IntegrationTests.csproj --filter "FullyQualifiedName~LayoutTests"
```

The test project shares its own build with `Editor/Model/Layout.cs` and the
tools under `Internal/`, so plain C# logic can be checked with no need to
start Unity at all.

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    classDef yes fill:#CFF0D6,stroke:#343A4A,color:#343A4A
    classDef no fill:#FBD0D5,stroke:#DD4656,color:#343A4A

    NEEDS{"Does the class need the Unity API?"}:::normal
    TESTED["no: it has an NUnit test<br/>Layout · PrefabNameParser · GridSnapper · the round trip"]:::yes
    OPEN["yes: no test here<br/>Exporter · Importer · the menus<br/>checked by hand in a real Unity"]:::no

    NEEDS -->|no| TESTED
    NEEDS -->|yes| OPEN
```

---

## Where to read next

+ [`docs/briko_spec.md`](docs/briko_spec.md): the design itself, the why
+ [`docs/briko_roadmap.md`](docs/briko_roadmap.md): the plan, with the steps of the check by hand
+ [`docs/hierarchy_sorter_spec.md`](docs/hierarchy_sorter_spec.md): the Sort Hierarchy by Floor mode
+ [`docs/level_parts.md`](docs/level_parts.md): the fixed parts of a level, and their sizes
+ [`docs/object_visibility_spec.md`](docs/object_visibility_spec.md): the Object Visibility window
+ [`ROADMAP.md`](ROADMAP.md) and [`TASKLIST.md`](TASKLIST.md): the phases and the open work
+ [`HANDOFF.md`](HANDOFF.md): where things stand now

---

## License

MIT. See [LICENSE](LICENSE).

---

## Where this came from

Briko is the second tool in a path that has run four years. After
[Germio](https://github.com/hiroxpepe/germio) settled into its own, LLM-first
scenario framework, over more than 20 rounds of change, Briko was thought up
to take on the spatial half, the part Germio, on purpose, never took on for
itself.

The question that drove it:

> **"Can one person, working with an LLM, put out a whole 3D game of climbing
> and jumping, at the same real scale a 1990s studio once made?"**

The answer turns on **whether building a level can be done by machine, with no
false, made-up facts about space.** Briko is the bet placed on that answer.

> *"An LLM cannot put 3D shapes in space, but it can write JSON. So, we turn
> space into JSON."*

**STUDIO MeowToon**, 2026
