# Test plan: Ground clearing

Written with the tests (tasks T001 to T004). Rule cases: `Tests/Rules/cases.md` (73). In-game tests: `Pickle/Features/`.

## 1. Coverage

`us1` means `us1-clearing.feature`, and so on; `loads` is `loads-cleanly.feature`. Text after the colon is the scenario, by the start of its name.

### Acceptance scenarios

| Spec | Rule cases | In game | Manual |
|---|---|---|---|
| US1-1 | | us1: US1-1; loads: both button pictures, texts; looks: zone tab | |
| US1-2 | | us1: US1-2, US1-4 | M1 |
| US1-3 | | us1: US1-3 | |
| US1-4 | | us1: US1-2, US1-4; looks: area states | M2 |
| US1-5 | R6 | us1: US1-5 | |
| US1-6 | R7 | us1: US1-6 | |
| US1-7 | R37-R40 | us1: US1-5, US1-7 | M7 |
| US1-8 | R53 | us1: US1-8 (Royalty) | M7 |
| US1-9 | | us1: US1-5, US1-7, US1-9 | |
| US1-10 | | us1: US1-10 | |
| US1-11 | | us1: US1-11 | |
| US2-1 | | us2: US2-1 | M4 |
| US2-2 | R63-R66 | us2: US2-1 | M8 |
| US2-3 | R53-R56 | us2: US2-1 | |
| US2-4 | R2, R13 | us2: US2-4 | |
| US2-5 | R58 | us2: US2-4 | |
| US2-6 | R3 | us2: US2-6 (Royalty) | |
| US2-7 | R4 | us2: US2-6 (Royalty) | |
| US2-8 | R57 | us2: US2-8 | M3 |
| US2-9 | R61 | us2: US2-8 | M4 |
| US3-1 | R15 | us3: US3-1 | |
| US3-2 | R15, R42 | us3: US3-2 | |
| US3-3 | | us3: US3-2, US3-3 | |
| US3-4 | R18 | us3: US3-1, US3-4 | |
| US3-5 | R17 | us3: US3-2 ... US3-5 | |
| US3-6 | | us3: US3-2 ... US3-6 (through a colonist's allowed area; the game's chunks can't be forbidden) | |
| US4-1 | R21 | us4: US4-1 | |
| US4-2 | R22 | us4: US4-2 (Odyssey) | M7 |
| US4-3 | | us4: both | M7 |
| US4-4 | | every file again with the base-game-only mod list (section 3) | M6 |
| US4-5 | | us4: US4-1 | |
| US5-1 | R71 | us5: US5-1; looks: options | M9 |
| US5-2 | R8-R12, R16, R27-R30 | us5: US5-2 (Odyssey) | |
| US5-3 | R41, R73 | us5: US5-2, US5-3 (Odyssey) | |
| US5-4 | R60, R72 | us5: US5-1, US5-4 | |
| US6-1 | R35 | us6: US6-1 | |
| US6-2 | R31-R34 | us6: US6-1 | |
| US6-3 | | us6: US6-1 | |
| US6-4 | | us6: US6-4 | |
| US6-5 | | us6: US6-1 (one colony; the setting is one for the whole game) | M5 |
| US6-6 | | us6: US6-1 | |

### Edge cases (spec order)

| Edge | Rule cases | In game | Manual |
|---|---|---|---|
| Keep clean over the home area | R36 | us6: US6-4, Edge | |
| Protected while walking or cutting | R13 | us2: US2-4 (walking, ticked); us2: Edge, FR-013 (cutting, Prevent Cutting) | |
| Hand order on a protected plant | | us2: US2-4 (FR-014) | |
| Tree marked for extraction | R14 | us1: Edges | |
| Can't be reached, or reserved | | us1: Edges | |
| No free ground within 10 tiles | R42-R48 | us3: Edge, FR-011 | |
| Area covers the whole map | R51 | not run in game | |
| Overlaps home, stockpile, allowed area | | us6: US6-4; us3: US3-1; us1: US1-10 | |
| Beliefs against cutting trees | | us1: Edge beliefs (Ideology) | |
| Marked before a building goes up | | us3: US3-2 (a wall already in the area; it is not built during the run) | M10 |
| Added to a colony in progress | | us1: US1-11 | M11 |
| Map abandoned or left, gravship | | none: one test map | M5 |
| Mechanoids | | us1: Edge mechanoid (Biotech; cutting only) | |
| Carrying a chunk when things change | | us3: Edge carried (area changed; not the switch) | |
| Assumption: boomshroom (R4) | | us1: Edge boomshroom (Odyssey) | |
| Assumption: stumps cleared / ticked stump | | us1: US1-6; us2: US2-6 | |
| Assumption: zone removed, plant is wild (Q9) | | us2: US2-6 | |

### Requirements

| FR | Rule cases | In game | Manual |
|---|---|---|---|
| FR-001 | | us1: US1-1 | M1 |
| FR-002 | | us1: US1-2; looks | M2 |
| FR-003 | | us1: US1-11 (saved; one map only) | M5 |
| FR-004 | R6, R7 | us1: US1-5, US1-6 | |
| FR-005 | R15, R42-R52 | us3: US3-1, US3-2 | |
| FR-006 | R18 | us3: US3-1, US3-3 | |
| FR-007 | R19-R26 | us4 | |
| FR-008 | R37-R40 | us1: US1-7; us4; us6: US6-6 | M7 |
| FR-009 | | loads: four work order checks; us1: US1-6, US1-10 | |
| FR-010 | R17 | us3: US3-2 | |
| FR-011 | R52 | us1: Edges; us3: Edge no free ground | |
| FR-012 | R1-R5, R13 | us2: US2-4, US2-6 | |
| FR-013 | | us2: US2-4, Edge FR-013 | |
| FR-014 | | us2: US2-4 | |
| FR-015 | R62-R70 | us2: US2-1 | M8, M9 |
| FR-016 | R53-R56 | us2: US2-1 | |
| FR-017 | R71 | us5: US5-1, US5-2 | |
| FR-018 | R60, R72 | us5: US5-1, US5-4 | |
| FR-019 | R41, R73 | us2: US2-4, US2-8; us5: US5-3; us6: US6-1 | M3 |
| FR-020 | R61 | us2: US2-8 | M4 |
| FR-021 | | loads; us1: US1-11; base-game run | M11 |
| FR-022 | | loads: texts (that every text on screen comes from them: code review) | |
| FR-023 | R31-R36 | us6 | |

SC-002 has no test with its own time limit. SC-004 and SC-005 are measurements (T030), not scenarios: a timing scenario would cost a full run every time and prove nothing a one-off measurement doesn't.

### Size

| File | Scenarios | Of which need a DLC |
|---|---|---|
| loads-cleanly | 9 (4 are `@wip` until their phase) | 0 |
| us1-clearing | 12 | 4 |
| us2-plant-list | 5 | 2 |
| us3-chunks | 4 | 0 |
| us4-snow-sand | 2 | 1 |
| us5-switches | 2 | 1 |
| us6-keep-clean | 2 | 0 |
| looks | 9 | 0 |

## 2. The test save

`gk-base`, built by the steps themselves, the same way as The Nose Knows builds `noses-base` (`TheNoseKnows/Pickle/Steps/MasterSave.cs`, `MasterBuild.cs`, `MasterMap.cs`, `CommonSteps.cs`, `Harness.cs`, `LogCapture.cs`). Nobody makes a save by hand. It is rebuilt when the definition, game version or mod list changes, and lands in `Pickle/Fixtures/` (the developer decides on `.gitignore` as in that mod).

- The game's quick test start with a fixed seed: 200 by 200, flat temperate forest, summer.
- Test area (70, 70) to (140, 130): bare soil, unroofed, unfogged, empty.
- No home area, and it doesn't grow by itself. No zones, no designations, no research.
- No incidents, no wild plant or animal spawning, clear weather held (rain washes filth away).
- Time of day: morning. Both colonists have "work" in every hour of their schedule, and their needs are kept full while a step runs the game.
- Two colonists, `Wren` at (80, 80) and `Tam` at (80, 90): adults, healthy, no incapabilities, Plants skill 20, no traits that change work or walking speed much. **All work types off.**
- An ideoligion with no rule about cutting trees.
- Every DLC on (all five are installed here), as in the studio's normal mod list.
- Nothing of Groundskeeper's behaviour is used while building it.

## 3. Running with and without DLCs

- Normal run: all DLCs. Scenarios tagged `@requires:<DLC>` run.
- **Without DLCs** (US4-4, FR-021, SC-006): make an isolated setup with a mod list of Core, Harmony, RimLogging, Pickle and Groundskeeper (`setup-repro.ps1`), and run with `-SaveDataFolder`. The `@requires:` scenarios should be skipped; check the report says so. The save is rebuilt for that mod list, and again on the next normal run. Worth doing once before the merge (T033).
- What this setup can't test: a plant from another author's mod (only DLC plants stand in), removing and re-adding a real mod, a second map, a gravship.

## 4. Custom steps

Every step does all game access on the main thread (`OnMain`). Add them phase by phase: a steps class that names a mod type can't be built before that type exists. Settings are swapped for fresh ones in `the mod's options are at their starting values` and put back after each scenario. "At (x, z)" means the thing of that kind on that cell. A `the game runs until ...` step checks **after every tick** (not every 60), keeps needs full, and fails with what it saw when the limit passes.

"Copy" names a studio step to start from; "new" has none.

### Save, load, time, log (phase 2)

| Step | Does | From |
|---|---|---|
| `the master test save {string} is up to date` | Builds or reuses `gk-base` | TheNoseKnows `CommonSteps.cs` |
| `the loaded map matches the master test map definition` | Checks section 2 | same |
| `the master test save {string} was not changed` | | same |
| `I save and reload the game` | | same |
| `the game runs for {int} ticks` | | same |
| `the texture {string} exists` | | same |
| `Groundskeeper has a translated text containing {string}` | Searches the mod's English Keyed texts | same (`The Nose Knows has a translated text containing`) |
| `no warnings involving Groundskeeper were logged while the game started` | | same, with `LogCapture.cs` |
| `the mod's options are at their starting values` | Fresh `GroundskeeperSettings`; the player's are restored after | TheNoseKnows `SniffSteps.cs` |

### Area (phase 4)

| Step | Does | From |
|---|---|---|
| `the ground from \({int}, {int}\) to \({int}, {int}\) is marked for ground clearing` | Uses the Expand designator on those cells, as a drag would | new |
| `the ground from \({int}, {int}\) to \({int}, {int}\) is taken out of ground clearing` | Same with the Clear designator | new |
| `the ground-clearing area is exactly the ground from \({int}, {int}\) to \({int}, {int}\)` | | new |
| `the ground-clearing area is empty` | | new |
| `I select the ground clearing button {string}` / `I deselect the ground clearing button` | Selects or deselects the designator by label | new |
| `the ground-clearing area is being drawn in lime-yellow` / `the ground-clearing area is not being drawn` | Over a few frames, watches whether the component's `CellBoolDrawer` is asked to draw (Harmony patch in the steps), and its color is RGB 210, 255, 40 | new |
| `the Zone tab lists the ground clearing buttons straight after the allowed area buttons` | Reads the Zone category's resolved designators: Expand then Clear, right after the game's Clear allowed area one | new |
| `the button {string} has the picture {string} and the description {string}` | | new |
| `I open the Architect tab {string}` | Opens it on screen | new |
| `the game is reloaded from a save without the ground-clearing data` | Saves, removes the `MapComponent_GroundClearing` element from the file, loads; no errors allowed | TheNoseKnows `CompatibilitySteps.cs` (`the game is reloaded from a save stripped of The Nose Knows`) |

### Colonists (phase 4)

| Step | Does | From |
|---|---|---|
| `the pawn {string} stands at \({int}, {int}\)` | | TheNoseKnows `TestPawns.cs` / `SniffSteps.cs` |
| `the pawn {string} is healthy` | | studio template `ReproSteps.cs` |
| `{string} does only {string} work` | Comma-separated work type Def names: priority 3 for these, off for the rest | TheNoseKnows `ExaminationSteps.cs` (`... switched off in the Work tab`) |
| `{string} is only allowed in the area from \({int}, {int}\) to \({int}, {int}\)` | | TheNoseKnows `OperationSteps.cs` |
| `the activity of {string} reads {string}` | The job report **contains** the text, capitals aside | TheNoseKnows `ExaminationSteps.cs` |
| `the game runs until {string} is doing the job {string}, for at most {int} ticks` | | new |
| `the game runs until {string} is doing the job {string} on \({int}, {int}\), for at most {int} ticks` | Job with that target cell | new |
| `{string} is not doing the job {string}` / `{string} is not doing the job {string} on \({int}, {int}\)` | | new |
| `the game runs until {string} is cutting, for at most {int} ticks` | Reached the plant, and work on it has started | new |
| `{string} holds a reservation on the thing at \({int}, {int}\)` | Drafts the colonist and reserves with that job, so it lasts | new |
| `the work {string} is offered to {string} at \({int}, {int}\)` / `... is not offered to ...` | Calls that work giver's `HasJobOnThing` on the things on the cell (or `HasJobOnCell`), not through its candidate list | new |
| `the colony's ideoligion forbids cutting trees` | Adds the precept `TreeCutting_Prohibited` | new |
| `a colony mechanoid {string} of kind {string} under the control of {string} stands at \({int}, {int}\)` | Gives the colonist a mechlink and makes them overseer; the mech awake and charged | TheNoseKnows `SniffSteps.cs` (`a colony mechanoid`) |

### Plants, things, ground (phase 4 and later)

| Step | Does | From |
|---|---|---|
| `a {string} grows at \({int}, {int}\)` | Spawns the plant full grown | new |
| `a {string} has just come up at \({int}, {int}\)` | Growth 0.05 | new |
| `a sown {string} grows at \({int}, {int}\)` | Full grown, `sown` true | new |
| `a {string} is planted in a plant pot at \({int}, {int}\)` | Builds a `PlantPot` and plants it | new |
| `there is a {string} at \({int}, {int}\)` / `there is no {string} at \({int}, {int}\)` | Any Def on the cell: plant, item, filth, building, corpse | studio template (`a {string} is on the map at`) |
| `the {string} at \({int}, {int}\) is unharmed` | There, with full hit points, same thing as was put there | new |
| `the game runs until there is no {string} at \({int}, {int}\), for at most {int} ticks` | | new |
| `the plant at \({int}, {int}\) is ordered cut by hand` | The game's Cut plants designator | new |
| `no plant on the map is marked for cutting` | No cut or harvest designation | ColonistNamePlates `MarkingSteps.cs` (`nothing is designated or ordered at`) |
| `the tree at \({int}, {int}\) is marked for extraction` | The game's extract designator | new |
| `Prevent Cutting is switched on for the plant at \({int}, {int}\)` | Through the plant's own comp toggle | new |
| `Prevent Cutting is switched off for the plant at \({int}, {int}\)` | The same toggle; fails if it was already off | new |
| `walls close in the cell \({int}, {int}\)` | Eight walls around it; the home area stays unchanged | studio template (`a {string} is built on the map at`) |
| `a {string} is built on the map at \({int}, {int}\)` | Natural rock, ore or wall; home area unchanged | studio template |
| `there is no fire on the map` | | new |
| `I note how much {string} is on the map as {string}` | | AnimalGachaMachine / ColonistNamePlates wood steps |
| `the {string} gained from {string} to {string} and from {string} to {string} differ by at most {int}` | | new |
| `a growing zone covers \({int}, {int}\) to \({int}, {int}\)` | | ColonistNamePlates `MarkingSteps.cs` |
| `a growing zone surrounds the ground from \({int}, {int}\) to \({int}, {int}\), {int} tiles wide` | Every cell within that distance, not the ground itself | same |
| `the growing zones are removed` | All of them | new |

### Chunks (phase 6)

| Step | Does | From |
|---|---|---|
| `a {string} lies at \({int}, {int}\)` | One item | ColonistNamePlates (`a stack of {string} lies at`) |
| `a corpse of a {string} lies at \({int}, {int}\)` | Fresh corpse | new |
| `a stockpile zone for rock chunks covers \({int}, {int}\) to \({int}, {int}\)` | Accepts stone chunks; all stockpiles same priority | ColonistNamePlates (`a stockpile zone covers`) |
| `I call the {string} at \({int}, {int}\) {string}` | Remembers that one thing | new |
| `{string} lies outside the ground-clearing area, at most {int} tiles from it` | Spawned, unmarked cell, diagonals counting as one | new |
| `the game runs until {string} lies outside the ground-clearing area, for at most {int} ticks` | Put down, not carried | new |
| `{string} lies on the ground from \({int}, {int}\) to \({int}, {int}\)` and `the game runs until {string} lies on the ground from ..., for at most {int} ticks` | | new |
| `I note where {string} lies` / `{string} lies where I noted it` | | new |
| `the game runs until {string} carries {string}, for at most {int} ticks` / `{string} carries nothing` | | new |
| `the game runs until {string} lies on the ground again, for at most {int} ticks` | | new |

### Snow, sand, filth (phases 7 and 8)

| Step | Does | From |
|---|---|---|
| `snow lies {float} deep from \({int}, {int}\) to \({int}, {int}\)` / `sand lies {float} deep from ...` | Sets the grid | new |
| `there is no snow from ...` / `snow still lies from ...` (and `sand`) | No snow: every cell under 0.2. Still lies: every cell 0.5 or more | new |
| `the game runs until there is no snow from ..., for at most {int} ticks` (and `sand`) | | new |
| `the game's snow-clearing area covers \({int}, {int}\) to \({int}, {int}\)` | `areaManager.SnowOrSandClear` | new |
| `filth {string} lies at \({int}, {int}\)` | One piece; home area unchanged | ColonistNamePlates (`dirt lies at`) |
| `the home area covers \({int}, {int}\) to \({int}, {int}\)` | Adds those cells | new |

### Options window (phase 5, switches phase 8)

| Step | Does | From |
|---|---|---|
| `I open the options of Groundskeeper` | Opens the mod's settings window and lets it draw | TheNoseKnows `WindowSteps.cs` |
| `I type {string} into the plant search`, `I pick the mod {string} in the plant filter` | What the box and the menu call | same |
| `I tick {string} in the options` / `I untick {string} in the options` | Def name; what a click on the row does | same (`I switch {string} {word}`) |
| `I switch {string} {word} in the options` | A switch by its label, or "Only show ticked" | same |
| `I press Return to Default in the options` | | same (`I go back to the starting list`) |
| `the options show the switch {string} as {word}` | What the window would draw | new |
| `the options list every plant in the game, each with its mod` | | same (`the options offer every condition`) |
| `the ticked plants are exactly the starting plants in this game` | The eight names, plus any `Super` tree, that exist | new |
| `the ticked count matches the ticked plants` | The number shown equals the ticked plants that are in the game | new |
| `the shown plants include {string}` / `... do not include {string}` / `the shown plants are exactly the ticked ones` | | same |
| `every shown plant has {string} in its name` / `every shown plant is from the mod {string}` | | same |
| `no plants are shown and the list says {string}` | | same |
| `the options list the missing plant {string} as ticked` | Adds a tick for a Def that doesn't exist | TheNoseKnows `OptionsSteps.cs` |
| `the options are written to disk and read back as at a game start` | | same |
| `the options still list the plant {string} as ticked` | | same |

Stock Pickle steps used: `mod {string} is loaded`, `mod {string} loads after {string}`, `def {string} of type {string} exists`, `def {string} field {string} is {string}`, `the save {string} is loaded`, `no errors were logged`, `no errors were logged while the game started`, `I close all dialogs`, `I move the camera to \({int}, {int}\)`, `I zoom the camera to {float} cells`, `I take a screenshot {string}`. If a camera or screenshot step fails off the main thread, write an `OnMain` version.

## 5. Look states

| State | Screenshot |
|---|---|
| Both buttons in the Zone tab | `zone-tab-buttons` |
| Area up close, Expand selected | `area-expand-close` |
| Area far out, two patches | `area-expand-far` |
| Area with Clear selected, a hole taken out | `area-clear-selected` |
| Area, no button selected | `area-not-shown` |
| Options as it opens | `options-open` |
| Options with "Only show ticked" on | `options-only-ticked` |
| Options while searching | `options-search` |
| Options with no match | `options-no-match` |

Left to manual: the drag outline and sounds (M1), button tooltips (M12).

## 6. Manual checks (RimWorld 1.7)

- **M1.** Open Architect, Zone. Choose "Expand ground clearing" and drag over some ground with the mouse, then do the same with "Clear ground clearing". Both should drag and sound just like the home area buttons.
- **M2.** With one of the two buttons chosen the marked ground is lime-yellow, as in the mockup. Choose something else: the color is gone.
- **M3.** Tick a plant in the mod's options, quit the game completely, start it again and open another colony. The tick is still there.
- **M4.** With another plant mod active, tick one of its plants. Remove the mod and load, then add it back. No errors either time, and the plant is still ticked.
- **M5.** With two maps, mark an area on each: each map keeps its own. With Odyssey, fly off by gravship: the area doesn't come along, and the "Keep the area clean" switch applies in both places.
- **M6.** Play a short while with no DLC active: mark an area, let colonists work, open the options. No errors.
- **M7.** Play through the seasons with an anima tree in a marked area (dev mode helps). The anima tree and its grass are still there; new plants, snow and sand keep being cleared.
- **M8.** With many plant mods, open the options and find one plant by name and tick it. It takes under 15 seconds and the list scrolls smoothly.
- **M9.** Compare the options page with the approved mockup: order from top to bottom, six tick boxes, the grey text, the count at the right, the mod names in grey, every other row shaded.
- **M10.** Mark ground, then place a building on it and let colonists build it. The finished building is left alone.
- **M11.** Add the mod to an existing colony: nothing is marked and nothing is cut. Then remove it from a colony with a marked area: the save still loads (one message about a missing class is expected).
- **M12.** Hover both buttons and read the descriptions: they fit and read well.

## 7. Questions and gaps found while writing the tests

1. **Prevent Cutting and the starting list.** In the game and its DLCs only the five special trees have Prevent Cutting, and all five are ticked from the start. So US2-6 only matters for a special tree the player has unticked (or another mod's plant). Unticking alone doesn't get a special tree cut; Prevent Cutting must also be switched off, and the tests that need the anima tree cut do both. Worth knowing before telling the customer what this protects.
2. **Thin layer next to a deep one.** The game clears snow and sand together when either is 0.2 deep or more. data-model.md said a thin layer doesn't count. **Settled:** as the game does (S8), among the switched-on layers. data-model.md, R25, R26 and R30 say so now.
3. **250 ticks.** data-model.md said both "older than" and "from". **Settled:** from 250 ticks (R39).
4. **600-tick wait after a failed drop search** is not in the rules table, so no rule case covers it. It only affects speed; the game test for "no free ground" allows for it.
5. **SC-002** ("within two in-game days") has no test. The scenarios only give a colonist a few thousand ticks for a handful of things.
6. **Sand in a temperate map:** not checked whether the game lets sand there fade by itself. If the sand scenarios fail on "sand still lies", look there first.
7. **Method shapes** for `LayersToClear`, `DropRing.Cells` and `PlantList` aren't fixed by the spec; the developer picks them so that every case can be written.
