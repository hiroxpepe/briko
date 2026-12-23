# HANDOFF: The coding standard in briko

> **STATUS: DONE. The convention tests and the changes to the source files
> are in the repository since 2026-08-08, and every test passes.**

This note keeps what still holds from the work that put the STUDIO MeowToon
coding standard into briko. The story of the work is in `git`.

## What is in place

briko is a Unity Editor tool (C# only) that makes levels. A test looks at the
names in its code, so a name that goes against the standard is seen by a test
and not by eye. The test has the same structure as the one in animo and opinio.

+ The test is in `Tests~/ConventionTests/`. The rules are in
  `ConventionRules.cs`, and the place of the source files is in
  `ConventionScan.cs` (`TARGET_DIRS`). For briko that place is `Editor`, and
  not `Scripts`.
+ The word lists are in `Tests~/ConventionTests/vocabulary/`. A name is made
  only from the words in these lists and in `docs/standard/tech_terms.md`.
+ The names that Unity gives to a method (`Awake`, `Start`, `OnEnable`, and so
  on) are in `unity_methods.md` of that folder. The test does not look at how
  they are written.
+ Every source file has the MIT license at the top, the same as the `LICENSE`
  file.
+ The classes of `Editor/Model/Layout.cs` are marked `[Serializable]`. Their
  properties are the keys of a JSON file, so the standard lets them be
  `snake_case`.

## How to run the test

```text
dotnet test Tests~/ConventionTests/Briko.Tests.Convention.csproj -p:UseSdkRoslyn=true
```

The part `-p:UseSdkRoslyn=true` is needed in a place that cannot get packages
from the network. A commit needs a green test and the GO of the master.

## How to say if a name is right

The standard says what is right in every case. Do not give the way of .NET,
Microsoft, or Unity as the reason.

1. A name is written the way it is in print: full words, and a letter word all
   in upper case (`JSON`).
2. A name takes its form from the one who reads it. A public method is read by
   other code (`PascalCase`). A JSON property is read by a JSON file
   (`snake_case`). A private method is read by a person only (`camelCase`).
3. A name that an outside library gives is not ours to change: an `override`,
   an `extern`, or a method of Unity.
4. When it is not clear, read the standard. If the standard says nothing about
   it, the standard needs a new line. Do not make a guess.
