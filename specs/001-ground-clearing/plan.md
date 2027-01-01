# Implementation Plan: Ground clearing

**Branch**: `001-ground-clearing` | **Date**: 2026-12-31 | **Spec**: [spec.md](./spec.md)

## Summary

The player marks an area with two new buttons. Colonists cut the plants and trees in it, carry off rock chunks, clear snow and sand and, if switched on, clean up filth, as part of the work they already do. Plants on the player's list, plants with Prevent Cutting on and anything in a growing zone or planter are left alone.

It is built from the game's own extension points: a map component that holds the area and short lists of what needs clearing, four work givers, three jobs and a settings window. No Harmony patches. The decisions behind this (D1 to D12) are in [research.md](./research.md).

## Technical Context

**Language/Version**: C#, `net10.0`, RimWorld 1.7

**Primary Dependencies**: `Krafs.Rimworld.Ref` 1.7.4984-unstable (compile time). The Harmony mod stays a hard dependency as the PRD says, but no patch is planned (see "Harmony" below)

**Storage**: the area in the save (map component); list and switches in the mod's settings file

**Testing**: `Tests/Rules` for numbers and decisions, Pickle for what a player sees and does; each rule once

**Target Platform**: RimWorld 1.7, with and without the DLCs

**Project Type**: RimWorld mod, one assembly

**Performance Goals**: SC-005: no more than 5% slower with a 100 by 100 area and 20 colonists. SC-004: 500 plants in the list stay quick to search

**Constraints**: safe to add to and remove from a running colony; no errors without the DLCs

**Scale/Scope**: 6 user stories, 23 requirements, 13 source files

## Constitution Check

| Principle | How this plan meets it |
|---|---|
| I. 1.7 only | One assembly in `Assemblies/`, no version folders |
| II. Never cut a protected plant | `Rules.PlantIsLeftAlone` is asked when the work is given out and every time the cutting job ticks. Any plant in a growing zone or planter is left alone (D5) |
| III. Only what was agreed, where marked | Each work giver takes candidates from the marked cells only. Stone chunks only (D10). Our cutting job marks nothing by itself (D4) |
| IV. Ordinary work, no loops | Existing work types, after the colony's own work (R6). No drop spot: no new search for 600 ticks (D9) |
| V. Cheap on a big map | At most one pass over the area per 250 ticks per map, and only while somebody looks for work (D3). See "Cost" |
| VI. Smallest patch | No Harmony patches (D2). One XML patch, for the buttons |
| VII. Safe in saves | The area sits in a map component, which the game drops when the mod is gone; it logs the missing class once and goes on (D1). The list is saved by name (D11) |
| VIII. Tested before code | Every decision is a method in `Rules.cs`, `PlantList.cs` or `DropRing.cs` that takes plain values |

Checked again after the design: no violations.

### Cost

- **One pass over the area:** 10,000 cells for 100 by 100, at most every 250 ticks, shared by all colonists.
- **Each colonist looking for work:** one walk through a ready list, as for plants marked by hand. It is only reached when the colonist has no ordinary work of that type left.
- **Chunks without a stockpile:** one walk over the ring (about 4,400 cells for 100 by 100) per chunk considered, and none for 600 ticks after a search that found nothing.
- **If measuring shows more than SC-005 allows:** spread the pass over several ticks. That changes only the map component.

### Harmony

The PRD and the constitution name Harmony as a hard dependency, but this design doesn't need it. It stays for now, because leaving it out changes the PRD. Whether to drop it is the owner's choice before the release; nothing in the build waits for it. If a patch turns out to be needed after all, the plan is updated first (Principle VI).

## Project Structure

### Documentation (this feature)

```text
specs/001-ground-clearing/
├── spec.md
├── plan.md
├── research.md          # Facts from the game (R1-R9) and decisions (D1-D12)
├── data-model.md        # Saved data, lists, rules
├── contracts/
│   ├── defs.md          # Def names, order values, XML patch, text keys
│   └── options-window.md
├── quickstart.md        # How to check that it works
└── tasks.md
```

### Source Code (repository root)

```text
Source/
├── Groundskeeper.csproj
├── GroundskeeperMod.cs            # Mod entry, holds the settings
├── GroundskeeperSettings.cs       # Six switches and the plant list, saving
├── OptionsWindow.cs               # Draws the options page
├── Rules.cs                       # Decisions on plain values
├── PlantList.cs                   # Starting list plus the player's changes
├── DropRing.cs                    # Cells just outside the area
├── MapComponent_GroundClearing.cs # Area, drawing, lists of what needs clearing
├── Designators.cs                 # The two buttons
├── PlantWork.cs                   # Work giver and job: plants and trees
├── ChunkWork.cs                   # Work giver: rock chunks
├── SnowWork.cs                    # Work giver and job: snow and sand
└── CleaningWork.cs                # Work giver and job: filth
Defs/
├── JobDefs/Groundskeeper_Jobs.xml
└── WorkGiverDefs/Groundskeeper_WorkGivers.xml
Patches/Groundskeeper_Buttons.xml
Languages/English/Keyed/Groundskeeper.xml
Textures/UI/Designators/           # GroundClearingOn.png, GroundClearingOff.png
Tests/Rules/                       # cases.md (QA Analyst), RuleTests.cs (developer)
Pickle/
├── Features/                      # One file per user story, loads-cleanly, looks
└── Steps/                         # Custom steps
```

**Structure Decision**: one project with flat files, one per part of the game it touches. Each kind of clearing can be built and tested by itself.

## Complexity Tracking

Nothing to justify.
