# Research: Ground clearing

Facts about the game that the plan builds on. Read from RimWorld 1.7 (1.7.9846) code on 2026-12-31, before the customer's scenario answers; none of it depends on them. The plan adds its decisions here.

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

## Still to check when planning

- The order of the game's own work within Plant cut, Haul and Clean (`priorityInType` in its WorkGiverDefs), to place ours after it (S2, S13).
- SC-005: an area of 100 by 100 is 10,000 cells. Checking them all for every colonist looking for work is the likely cost. Consider per-map lists of what needs clearing, kept up to date, instead of scanning cells.
