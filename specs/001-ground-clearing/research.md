# Research: Ground clearing

Facts about the game that the plan builds on. Read from RimWorld 1.7 (1.7.9846) code on 2026-12-31, before the customer's scenario answers; none of it depends on them. R6 to R9 and the decisions were added with the plan, after the customer approved the scenarios. All of it comes from reading, not from trying it in the game.

## Checked

### R1. Cleaning only works in the home area (C1, FR-023)

- The game's cleaning work (`WorkGiver_CleanFilth`) takes its targets from `listerFilthInHomeArea` and rejects anything outside the home area. The job itself (`JobDriver_CleanFilth`) also drops a target outside the home area, on the way and while cleaning.
- **So:** "Keep the area clean" needs its own work giver and its own job. Giving out the game's `Clean` job for filth outside the home area would do nothing.
- Filth is left for 600 ticks after it was last added to. Ours should do the same, so colonists don't clean up behind someone who is still bleeding.
- Filth inside both areas belongs to the game's own cleaning; ours skips home-area cells.

### R2. Snow and sand (FR-007)

- Sand has its own depth grid, `map.sandGrid`, which only exists with Odyssey (null otherwise). `cell.GetSandDepth(map)` is safe without it and returns 0.
- The game's work giver (`WorkGiver_ClearSnowOrSand`) only looks at its own snow-clearing area, but the job (`JobDefOf.ClearSnow`) doesn't check any area. It can be given out for our cells as it is.
- The game skips a cell when both snow and sand are below a depth of 0.2, so a thin dusting stays. That is what S8 ("the same as the game") means; tests for "gone" must start from deeper snow.
- **The job clears snow and sand on a cell together.** With only one of the two switches on, a cell that holds both would lose both. The plan has to choose: our own job that clears one of them, or accept it. US5 scenario 2 asks for the first.

### R3. Cutting plants (FR-004, FR-012, FR-013)

- The game's plant-cutting work only handles plants marked for cutting or harvesting. The undesignated job class (`JobDriver_PlantCut`) works on any plant, but doesn't check again whether the plant is protected. FR-013 needs that check while walking and while cutting, so we need our own job derived from it.
- **Stumps:** when a colonist fells a tree, the game itself marks the stump for cutting and adds it to the same job. That happens even if that kind of stump is ticked in the list, so a ticked stump needs handling (FR-012).
- **Blight:** cutting a blighted plant makes the game mark connected blighted plants for cutting, in and out of the area, crops included. Only planted plants get blight, so this can only come up with Q9 (planted, zone gone). Leaving blighted plants to the game avoids it.
- **Trees marked for extraction** carry their own mark (`PlantUtility.TreeMarkedForExtraction`). Without a check we would cut a tree the player wants to move.
- Colonists' beliefs about trees: `PlantUtility.PawnWillingToCutPlant_Job`, same check as the game's.
- `Plant.sown` stays true after a zone is removed, so it can't tell "planted, zone still there" from "planted, zone gone" by itself (Q9).

### R4. Cutting a boomshroom is safe

- It explodes (fire, radius 4.9) only when it is ripe and is *killed*, for example by damage. Cutting removes it without killing it, so the explosion code isn't reached. Read from the code, not tried in the game.

### R5. Moving chunks without a stockpile (FR-005)

- The game's `HaulAIUtility.HaulAsideJobFor` picks a spot close to the chunk and knows nothing about our area, so the spot can be inside it. We need our own search for a free cell outside the area within 10 tiles of its edge (S7); the haul job it creates (`HaulToCell`, non-storage) can be used.

### R6. The order of the game's own work (S2, S13)

`priorityInType`, highest first. Read from the game's Defs, DLCs included.

| Work type | The game's own work | Ours |
|---|---|---|
| PlantCutting | ExtractTree 110, pruning 25, PlantsCut 0 (no value given) | -10 |
| Hauling | ... HaulGeneral 15, deliver to frames 10, to blueprints 9, HaulMerge 5 | -10 |
| Cleaning | CleanClearSnow 10, CleanFilth 5, pollution (Biotech) 0 | snow and sand 9, filth -10 |

- `priorityInType` is a plain int used for sorting, and the game itself uses no negative values. `JobGiver_Work` starts from -999, so -10 works. Work givers with the **same** value compete on the last one found, so ours must not share a value with the game's.

### R7. Where the area can live

- `AreaManager` saves its areas in one list. An `Area` subclass of ours in that list would become an empty entry when the mod is removed, and the game's loading code doesn't check for that.
- `Map` removes empty map components on load (`components.RemoveAll(component == null)`), so a map component of ours can be removed safely. `BoolGrid` (saving) and `CellBoolDrawer` (drawing) are public and work outside `AreaManager`.
- Gravships carry a fixed set of the game's own areas (`MoveableAreas`). Ours isn't among them.

### R8. Felling without side effects

- The stump and blight side effects in R3 both depend on `PlantDestructionMode.Cut`. With `Chop`, which the game's own harvesting uses, `PlantCollected` leaves the same stump and gives the same yield, but marks neither the stump nor connected blighted plants.

### R9. Finding work

- For things, `JobGiver_Work` walks the list a work giver supplies, nearest first, and calls `HasJobOnThing` only for a candidate that is reachable and nearer than the best so far. Despawned entries are skipped. For cells it does the same when the list is an `IList<IntVec3>`.
- So the search costs about as much as the game's own search through the same number of plants marked for cutting, as long as we hand it a ready-made list.

## Decisions

| # | Decision | Why | Not chosen |
|---|---|---|---|
| D1 | The area is a `BoolGrid` in our own map component, drawn with the game's `CellBoolDrawer` | R7: safe to remove from a save | An `Area` in `AreaManager`: risks breaking saves when the mod is removed |
| D2 | No Harmony patches. Two buttons through an XML patch, four work givers, three jobs, one map component | R1, R3, R8: an extension point covers everything | Changing the game's cleaning and cutting work with patches |
| D3 | One list per kind of thing per map, rebuilt when a colonist looks for work and the list is older than 250 ticks, or the area or options changed. Each entry is checked again before it is given out | R9, SC-005: one pass over the area per 250 ticks at most, whatever the number of colonists. Nothing runs when there is no area. New plants are picked up within 250 ticks (S3) | Scanning per colonist; listening to every spawn with patches |
| D4 | Our cutting job derives from the game's undesignated one, with `Chop`, and stops when the plant is no longer wanted | R3, R8, FR-013. Ticked stumps are left alone and crops aren't marked | `JobDriver_PlantCut` as it is, then undoing its marks |
| D5 | Any plant standing in a growing zone or planter is left alone, planted or not | FR-012 and the assumption on growing zones in one check; also settles Q9, because without the zone it is wild | `Plant.sown`, which stays true after the zone is gone |
| D6 | Snow and sand get our own job that clears only the switched-on layers | R2, US5 scenario 2 | The game's job, which always clears both |
| D7 | Filth in the home area is left to the game; ours takes the rest, up to 15 pieces per trip in the same room, 600 ticks after it was last added to | R1, as the game does | One piece per trip |
| D8 | Chunks use the game's own haul jobs | Other hauling mods keep working. A chunk already on its way is still put away when the area changes | Our own haul job |
| D9 | Without a stockpile, chunks go to the nearest suitable cell in the "ring": cells outside the area within 10 tiles of it, diagonals counting as one. The ring is worked out once per change of the area. A colonist who finds no spot doesn't look again for 600 ticks | S7, FR-011. Nearest to the chunk, and never inside the area | The game's `HaulAsideJobFor`, which can pick a spot in the area (R5) |
| D10 | "Rock chunks" are items in the game's stone chunk category; slag chunks are left alone | PRD: rock chunks only | The game's `Chunk` group, which includes slag |
| D11 | The plant list saves only what the player changed, by Def name, on top of the starting list | A plant whose mod is gone stays ticked (FR-020); a DLC added later brings its special trees ticked; Return to Default is emptying the changes | Saving every ticked plant |
| D12 | The normal danger limit for all four kinds of work | Nobody ordered this work, so nobody walks into fire or deadly cold for it | `Danger.Deadly`, as for plants the player marked |

## Speed measurements (T030, 2027-01-01)

One-off probe, not kept. Test map, marked area 100 by 100, 20 colonists, 6 pairs of 1,500 ticks.

**SC-005: met.** Same colonists, same plants (4,275), area against the game's own Cut Plants orders on those plants:

| | ms per tick | Colonists on cutting jobs | Plants cut per round |
|---|---|---|---|
| Our area | 0.372 | 18.5 of 20 | 355 |
| Cut Plants orders | 0.376 | 18.8 of 20 | 353 |

Difference -1.1% (pairs from -9.4% to +9.6%), within the limit of 5%.

- Read "without the area" as "the same work without the area". Against idle colonists the area run costs 0.541 against 0.239 ms per tick, which is the cost of 20 colonists working, not of the mod.
- The mod's own code: 0.014 ms per tick (3.4 ms per 250 ticks). One full list rebuild: 2.7 ms median on a full area, 3.8 ms at most.
- Rock chunks and cleaning are not in the like-for-like comparison.

**SC-004: met.** With the list padded to 500 plants: one search 0.02 ms (6 ms at most), building the rows about 12 ms once, drawing the window under 0.6 ms while still, scrolling or typing. Nothing here comes near the 15 seconds.

No change to `MapComponent_GroundClearing.cs` is needed.

**Rock chunks with no stockpile (code review, 2027-01-01).** Second one-off probe: 100 by 100 area, 20 haulers. The first measurement showed the search for a drop spot adding 250% to 380% to the tick time. Fixed in `ChunkWork.cs` (one full search per job, edge cells asked nearest first). Measured against idle colonists, so the percentages are strict:

| Case | Search, ms per tick | Added to the tick time |
|---|---|---|
| 500 chunks, open ground | 0.044 | 3.2% |
| 2,000 chunks, open ground | 0.081 | 8.4% |
| 500 chunks, nowhere to put them | 0.078 | 24.6% |
| 2,000 chunks, nowhere to put them | 0.033 | 14.5% |

Accepted by the Lead Developer (SC-005 is the dev side's own target): the cases over 5% are extreme ones and cost under 0.1 ms of a tick that has about 16 ms. With nowhere to put them, single ticks reach 29 ms now and then.
