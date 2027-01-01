# Rule cases: Groundskeeper

The rules that can be checked by calling the built mod, without opening RimWorld. Written from the spec, before the code. Each row has one test in `RuleTests.cs`, with the same ID; the runner fails when a row has no test. Where a row lists several inputs, its one test checks all of them.

Each rule is tested here once. Pickle has at most one scenario per rule, only to show that the game uses it.

"Cell (x, z)" is a map cell. Snow and sand depths are the game's own 0 to 1 values, as floats (`0.2f`).

## `Rules.PlantIsLeftAlone` (kind ticked, Prevent Cutting on, in a growing zone or planter)

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R1 | Nothing protects it | not ticked, Prevent Cutting off, not in a zone or planter | not left alone | FR-012 |
| R2 | Ticked | ticked only | left alone | FR-012 |
| R3 | Prevent Cutting | Prevent Cutting only | left alone | FR-012, US2-6 |
| R4 | Growing zone or planter | in a zone or planter only | left alone | FR-012, US2-7 |
| R5 | All at once | all three | left alone | FR-012 |

## `Rules.PlantIsWanted` (is a tree, plants switch, trees switch, left alone, marked for extraction)

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R6 | Ordinary plant | not a tree; both switches on; not left alone; not marked | cut | FR-004 |
| R7 | Ordinary tree | tree; both switches on; not left alone; not marked | cut | FR-004 |
| R8 | Plants switched off | not a tree; plants off, trees on | not cut | FR-017 |
| R9 | Plants switch doesn't stop trees | tree; plants off, trees on | cut | FR-017 |
| R10 | Trees switched off | tree; plants on, trees off | not cut | FR-017 |
| R11 | Trees switch doesn't stop plants | not a tree; plants on, trees off | cut | FR-017 |
| R12 | Both off | a plant and a tree; both switches off | neither is cut | FR-017 |
| R13 | Left alone | a plant and a tree; both switches on; left alone | neither is cut | FR-012 |
| R14 | Tree to be moved | tree; both switches on; not left alone; marked for extraction | not cut | Edge: extraction |

## `Rules.ChunkIsWanted` (rocks switch, is a rock chunk, already in storage that accepts it)

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R15 | Loose rock chunk | switch on, rock chunk, not in accepting storage | carry it off | FR-005 |
| R16 | Rocks switched off | switch off, rock chunk, not stored | leave it | FR-017 |
| R17 | Not a rock chunk | switch on, not a rock chunk (a slag chunk, say), not stored | leave it | FR-010, D10 |
| R18 | Already stored | switch on, rock chunk, in storage that accepts it | leave it | FR-006 |

## `Rules.LayersToClear` (snow depth, sand depth, snow switch, sand switch)

Only switched-on layers count. When one of them is 0.2 deep or more, every switched-on layer that lies there goes, a thin one too, as in the game (S8).

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R19 | Bare ground | snow 0, sand 0, both on | none | FR-007 |
| R20 | Thin dusting | snow 0.19, sand 0.19, both on | none | S8 |
| R21 | Snow at the threshold | snow 0.2, sand 0, both on | snow | S8 |
| R22 | Sand at the threshold | snow 0, sand 0.2, both on | sand | S8 |
| R23 | Both deep | snow 1.0, sand 1.0, both on | both | FR-007 |
| R24 | Both at the threshold | snow 0.2, sand 0.2, both on | both | S8 |
| R25 | Deep snow, thin sand | snow 1.0, sand 0.19, both on | both | S8 |
| R26 | Thin snow, deep sand | snow 0.19, sand 1.0, both on | both | S8 |
| R27 | Snow switched off | snow 1.0, sand 1.0, snow off, sand on | sand | FR-017, US5-2 |
| R28 | Sand switched off | snow 1.0, sand 1.0, snow on, sand off | snow | FR-017, US5-2 |
| R29 | Both switched off | snow 1.0, sand 1.0, both off | none | FR-017 |
| R30 | Only the switched-off layer is deep | (snow 1.0, sand 0, snow off, sand on), (snow 0, sand 1.0, snow on, sand off) and (snow 0.19, sand 1.0, snow on, sand off) | none, each time | FR-017 |

## `Rules.FilthIsWanted` (clean switch, in the home area, ticks since it was last added to)

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R31 | Old enough | switch on, outside home, 600 ticks | clean it | FR-023, D7 |
| R32 | Just too fresh | switch on, outside home, 599 ticks | leave it | D7 |
| R33 | Just landed | switch on, outside home, 0 ticks | leave it | D7 |
| R34 | Very old | switch on, outside home, 600,000 ticks | clean it | FR-023 |
| R35 | Switch off | switch off, outside home, 600 and 600,000 ticks | leave it | US6-1 |
| R36 | Home area | switch on, in home area, 600 and 600,000 ticks | leave it (the game's own cleaning) | Edge: home area |

## `Rules.ListsAreStale` (ticks now, ticks at last rebuild, something changed)

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R37 | Just rebuilt | now 1000, last 1000, nothing changed | no rebuild | D3 |
| R38 | Just under | now 1249, last 1000, nothing changed | no rebuild | D3 |
| R39 | At the limit | now 1250, last 1000, nothing changed | rebuild | D3 |
| R40 | Long past | now 61,000, last 1000, nothing changed | rebuild | D3 |
| R41 | Something changed | now 1000, last 1000, changed | rebuild | FR-019 |

## `DropRing.Cells` (marked cells, map width and height, reach 10)

Every row also expects: no cell twice, no marked cell, no cell off the map.

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R42 | One cell in the middle | marked (100, 100), map 250 by 250 | 440 cells; has (110, 100), (100, 90) and (110, 110); has neither (111, 100) nor (111, 110) | FR-005, S7 |
| R43 | Map corners | marked (0, 0), then marked (249, 249), map 250 by 250 | 120 cells each | S7 |
| R44 | Map edge | marked (0, 50), map 250 by 250 | 230 cells | S7 |
| R45 | Narrow map | marked (2, 25), map 5 wide and 50 high | 104 cells | S7 |
| R46 | Two cells side by side | marked (100, 100) and (101, 100), map 250 | 460 cells | S7 |
| R47 | A 3 by 3 block | marked (100..102, 100..102), map 250 | 520 cells | S7 |
| R48 | A hole in the area | marked the 8 cells around (101, 101), map 250 | 521 cells, (101, 101) among them | S7 |
| R49 | Two patches far apart | marked (50, 50) and (150, 150), map 250 | 880 cells | S11 |
| R50 | Small map | marked (2, 2), map 5 by 5 | 24 cells | S7 |
| R51 | Whole map marked | every cell of a 20 by 20 map marked | no cells | Edge: whole map |
| R52 | Nothing marked | no marked cells, map 250 | no cells | FR-011 |

## `PlantList.IsStartingPlant` (Def name, special tree)

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R53 | The eight by name | `Plant_TreeAnima`, `Plant_GrassAnima`, `Plant_TreeGauranlen`, `Plant_MossGauranlen`, `Plant_PodGauranlen`, `Plant_TreePolux`, `Plant_TreeHarbinger`, `Plant_TreeArchean`, each with special tree false | all ticked at the start | FR-016, S9 |
| R54 | Another mod's special tree | `GK_Test_OtherTree`, special tree true | ticked | Starting list |
| R55 | Everything else | `Plant_Grass`, `Plant_TreeOak`, `ChoppedStump`, each with special tree false | not ticked | FR-016 |

## `PlantList.IsTicked` / `Set` / `Reset` (Def name, starting value, the player's changes)

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R56 | No change | no changes; starting value true, then false | true, then false | FR-016 |
| R57 | Tick | starting false, set true | ticked; one change kept | FR-019 |
| R58 | Untick a starting plant | starting true, set false | not ticked; one change kept | US2-5 |
| R59 | Back to the start | (starting false: set true, then false) and (starting true: set false, then true) | starting value; no change kept | D11 |
| R60 | Return to Default | one extra tick and one untick of a starting plant, then reset | both back to the starting value; no changes left | FR-018 |
| R61 | Plant that isn't in the game | set `GK_Test_GonePlant` true, then tick and untick other plants | `GK_Test_GonePlant` is still ticked and still kept | FR-020, US2-9 |

## `PlantList.Matches` (name, search text, mod, chosen mod, ticked, only ticked)

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R62 | Nothing narrows | "anima tree", empty search, All mods, not ticked, only ticked off | shown | FR-015 |
| R63 | Part of the name | search "ima tr" on "anima tree" | shown | US2-2 |
| R64 | Capitals | search "ANIMA" on "anima tree"; search "anima" on "Anima Tree" | shown, shown | US2-2 |
| R65 | No match | search "oak" on "anima tree" | not shown | US2-2 |
| R66 | Search is by name only | "anima tree" from mod "Royalty", search "royal" | not shown | FR-015 |
| R67 | Chosen mod | plant from "Royalty": chosen "Royalty", then chosen "Core" | shown, then not shown | FR-015 |
| R68 | Only show ticked | only ticked on: a ticked plant, then an unticked one | shown, then not shown | FR-015 |
| R69 | All three together | "anima tree", "Royalty", ticked, search "anima", chosen "Royalty", only ticked on | shown | FR-015 |
| R70 | One of three fails | R69 with search "oak"; with chosen "Core"; with ticked false | not shown, each time | FR-015 |

## Options values (`GroundskeeperSettings`)

| ID | Rule | Given | Expected | Spec |
|---|---|---|---|---|
| R71 | As they come | new settings | plants, trees, rocks, sand and snow on; Keep the area clean off; no plant changes | FR-017, US5-1 |
| R72 | Return to Default | every switch flipped and two plant changes, then Return to Default | the same as R71 | FR-018, US5-4 |
| R73 | A change is noticed | note `Version`; change a switch; tick a plant; Return to Default | `Version` is higher after each | FR-019 |
