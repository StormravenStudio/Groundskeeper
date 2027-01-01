# Tasks: Ground clearing

**Input**: `specs/001-ground-clearing/` (spec.md, plan.md, research.md, data-model.md, contracts/, quickstart.md)

**Tests**: written by the QA Analyst before the code (Constitution VIII). Each rule is tested once: numbers and decisions in `Tests/Rules/`, what a player sees and does in `Pickle/`.

**Format**: `[ID] [P?] [Story?] Description`. [P] = can be done next to the others in its phase. Each phase is one developer call. No task waits for an answer from the customer.

---

## Phase 1: Tests first (QA Analyst)

- [X] T001 Write the rule cases in `Tests/Rules/cases.md`: one group per row of "Rules on plain values" in data-model.md, edges included (0.2 depth, 600 ticks, 250 ticks, 10 tiles)
- [X] T002 Write `Pickle/Features/loads-cleanly.feature` and one feature file per user story, `us1-clearing.feature` to `us6-keep-clean.feature`, without repeating a rule from T001
- [X] T003 Write `Pickle/Features/looks.feature` (`@looks`): both buttons in the Zone tab; the area with a button selected, far and close; the area with no button selected; the options page as it opens, with "Only show ticked" on, and while searching
- [X] T004 List the coverage (acceptance scenario → test), the custom steps and the save the tests need, and the manual checks, in the report to the Lead Developer

**Checkpoint**: every acceptance scenario has a rule case, a Pickle scenario or a manual check.

---

## Phase 2: Setup

- [X] T005 Create `Source/Groundskeeper.csproj` (net10.0, references and publish step as in the studio's other 1.7 mods) and `Source/GroundskeeperMod.cs` with an empty options page. `Rules` must be reachable from the rule tests (`InternalsVisibleTo("RuleTests")`)
- [X] T006 [P] Create `Languages/English/Keyed/Groundskeeper.xml` with the texts from contracts/defs.md and contracts/options-window.md
- [X] T007 [P] Make `Textures/UI/Designators/GroundClearingOn.png` and `GroundClearingOff.png` (artist), 128 by 128, from the drawing in mockup round 1 (contracts/defs.md)
- [X] T008 Create the Pickle steps project `Pickle/Steps/Groundskeeper.Steps.csproj` with the shared steps and the test save T004 asks for

**Checkpoint**: the mod builds and `loads-cleanly.feature` passes. Open the draft pull request.

---

## Phase 3: Foundation (blocks all user stories)

- [X] T009 [P] Write `Source/Rules.cs`: the `Rules.*` methods from data-model.md
- [X] T010 [P] Write `Source/PlantList.cs`: starting list, changes, reset and matching, per data-model.md "Starting list" and `GroundskeeperSettings.plantChanges`. Take the exact Def names from the game's Defs
- [X] T011 [P] Write `Source/DropRing.cs`: `DropRing.Cells` from data-model.md
- [X] T012 Write `Source/GroundskeeperSettings.cs`: all fields and `Version` from data-model.md `GroundskeeperSettings`, saving, Return to Default
- [X] T013 Write `Tests/Rules/RuleTests.cs`: one test per row in `cases.md`

**Checkpoint**: all rule tests pass, without opening the game.

---

## Phase 4: User Story 1 - A clearing that stays clear (P1) 🎯 MVP

**Goal**: mark an area; colonists cut what grows there and keep cutting it. The starting list already counts.

**Independent test**: `us1-clearing.feature`

- [X] T014 [US1] Write `Source/MapComponent_GroundClearing.cs`: `MapComponent_GroundClearing.area` per data-model.md, saving, drawing in lime-yellow, and the `plants` list with its rebuild (D3)
- [X] T015 [US1] Write `Source/Designators.cs` and `Patches/Groundskeeper_Buttons.xml`, per contracts/defs.md "XML patch"
- [X] T016 [US1] Write `Source/PlantWork.cs`: work giver and job, per data-model.md "Work, from candidate to done" (Plant) and D4. The job asks `Rules.PlantIsWanted` again on every tick of walking and cutting
- [X] T017 [US1] Add `GK_CutPlantsInArea` and `GK_CutInArea` to `Defs/WorkGiverDefs/Groundskeeper_WorkGivers.xml` and `Defs/JobDefs/Groundskeeper_Jobs.xml`

**Checkpoint**: `us1-clearing.feature` and `loads-cleanly.feature` pass.

---

## Phase 5: User Story 2 - Choosing which plants to leave alone (P1)

**Goal**: the plant list in the options, working straight away in a running game.

**Independent test**: `us2-plant-list.feature`

- [X] T018 [US2] Write the plant list part of `Source/OptionsWindow.cs`: points 5 to 7 and "Behavior" in contracts/options-window.md
- [X] T019 [US2] Connect `Source/OptionsWindow.cs` to `Source/GroundskeeperMod.cs`, and the settings' `Version` to the lists in `Source/MapComponent_GroundClearing.cs`, so a tick counts at once (FR-019)

**Checkpoint**: `us2-plant-list.feature` passes, a plant ticked during the cutting included.

---

## Phase 6: User Story 3 - Rock chunks are carried off (P2)

**Goal**: chunks go to a stockpile, or just outside the area.

**Independent test**: `us3-chunks.feature`

- [X] T020 [US3] Add the `chunks` list, the ring and `noDropSpotUntil` to `Source/MapComponent_GroundClearing.cs`, per data-model.md "Not saved, rebuilt when needed"
- [X] T021 [US3] Write `Source/ChunkWork.cs`, per data-model.md "Work, from candidate to done" (Chunk), D8, D9 and D10
- [X] T022 [US3] Add `GK_HaulChunksFromArea` to `Defs/WorkGiverDefs/Groundskeeper_WorkGivers.xml`

**Checkpoint**: `us3-chunks.feature` passes; a chunk put down outside isn't moved again.

---

## Phase 7: User Story 4 - Sand and snow are cleared away (P2)

**Goal**: snow and sand go, each by its own switch.

**Independent test**: `us4-snow-sand.feature`, with and without Odyssey

- [X] T023 [US4] Add the `snowCells` list to `Source/MapComponent_GroundClearing.cs`. No sand grid without Odyssey (R2)
- [X] T024 [US4] Write `Source/SnowWork.cs`: work giver and job, per data-model.md "Work, from candidate to done" (Snow and sand) and D6
- [X] T025 [US4] Add `GK_ClearSnowInArea` (work giver and job) to the two files in `Defs/`

**Checkpoint**: `us4-snow-sand.feature` passes.

---

## Phase 8: User Stories 5 and 6 - Switches, and keeping the area clean (P3)

**Goal**: all six switches on the options page, and the cleaning behind the sixth.

**Independent test**: `us5-switches.feature` and `us6-keep-clean.feature`

- [x] T026 [US5] Add the switches and Return to Default to `Source/OptionsWindow.cs`: points 1 to 4 and 8 in contracts/options-window.md
- [x] T027 [US6] Add the `filth` list to `Source/MapComponent_GroundClearing.cs`, filled only while `GroundskeeperSettings.keepClean` (data-model.md) is on
- [x] T028 [US6] Write `Source/CleaningWork.cs`: work giver and job, per data-model.md "Work, from candidate to done" (Filth) and D7
- [x] T029 [US6] Add `GK_CleanFilthInArea` and `GK_CleanInArea` to the two files in `Defs/`

**Checkpoint**: both feature files pass.

---

## Phase 9: Finish

- [X] T030 Measure the cost with a 100 by 100 area and 20 colonists (SC-005), and scrolling and searching 500 plants (SC-004); record the numbers in `specs/001-ground-clearing/research.md`. Over the limit: spread the pass over several ticks in `Source/MapComponent_GroundClearing.cs`
- [x] T031 [P] Fill in `CHANGELOG.md` ("Unreleased"), `README.md` and `docs/connected-mods.md`
- [X] T032 Code review and security review of the branch; fix what they find; reports on the pull request
- [X] T033 Full test run with every scenario, then merge
  - 2027-01-01: all DLCs 44 of 45, the one failure a far-out zoom past the step's limit of 50 (fixed; looks and loads-cleanly then 18 of 18). Base game only: 37 passed, 8 skipped (DLC scenarios), 0 failed.
- [X] T034 Look check on the merged build against mockup round 1 (`Pickle/Features/looks.feature`), result recorded here
  - Look check (2027-01-01): 9 states, all match the approved mockup (report 2027-01-01_011059). At 1280x720 the Zone tab wraps between the two buttons; that is the game's layout.
- [X] T035 Write the progress update in `docs/updates/`

---

## Dependencies

- Phase 1 → 2 → 3 → 4, in that order. Phases 5 to 8 need Phase 4 (area and map component).
- Phases 5 to 8 don't need each other, but all touch `MapComponent_GroundClearing.cs` or the Defs files, so they are built one after the other.
- Phase 9 comes last.

**Side by side**: T006 and T007 in Phase 2; T009, T010 and T011 in Phase 3; T031 in Phase 9.

## Strategy

Phase 4 alone is already useful: a clearing that stays clear around the anima tree. Each later phase adds one kind of clearing or control and leaves the earlier ones working. After each phase only its own feature file and `loads-cleanly.feature` are run; everything runs in T033.

## Coverage of the requirements

| Requirements | Tasks |
|---|---|
| FR-001, FR-002, FR-003 | T007, T014, T015 |
| FR-004, FR-008, FR-009, FR-010, FR-011 | T016, T017, T021, T022, T024, T025 |
| FR-005, FR-006 | T011, T020, T021 |
| FR-007 | T023, T024 |
| FR-012, FR-013, FR-014 | T009, T016 |
| FR-015, FR-016, FR-020 | T010, T018 |
| FR-017, FR-018, FR-019 | T012, T019, T026 |
| FR-021, FR-022 | T002, T006, T033 |
| FR-023 | T027, T028, T029 |
