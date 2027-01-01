# Data Model: Ground clearing

Numbers D1 to D12 and R1 to R9 refer to [research.md](./research.md).

## Saved with the game: `MapComponent_GroundClearing` (one per map)

| Field | Type | Saved as | Notes |
|---|---|---|---|
| `area` | `BoolGrid` | `area` (deep) | The marked cells. Missing in the save (mod just added): a new, empty grid |

Not saved, rebuilt when needed:

| Field | What | Rebuilt |
|---|---|---|
| `areaCells` | The marked cells as a list | When the area changed |
| `ring` | Cells outside the area within 10 tiles (D9) | When the area changed, the first time a chunk needs it |
| `plants`, `chunks`, `filth` | Things in the area that may need clearing | When somebody looks for work and the lists are 250 ticks old or more, or the area or the options changed (D3) |
| `snowCells` | Cells in the area with enough snow or sand | Same |
| `noDropSpotUntil` | Per colonist: don't search for a drop spot before this tick | Set to now + 600 after a search that found nothing |
| `dropSpots` | Per colonist: the drop spot found last. Asking whether there is a job for a chunk checks this one cell again, and searches only if it no longer does | After each search that found one; emptied when the area changed |

- The pass over the area fills a list only when its switch is on.
- Painting a cell only marks the lists and the ring as out of date. The rebuild happens once, later.
- An entry can be out of date by up to 250 ticks. Every work giver therefore checks the thing itself again (`HasJobOnThing` / `HasJobOnCell`).

## Saved with the player's options: `GroundskeeperSettings` (one for the whole game)

| Field | Type | Start | Spec |
|---|---|---|---|
| `clearPlants`, `clearTrees`, `clearChunks`, `clearSand`, `clearSnow` | bool | on | FR-017 |
| `keepClean` | bool | off | FR-017, FR-023 |
| `plantChanges` | Def name → bool | empty | The player's ticks (true) and unticks (false) that differ from the starting list (D11) |

- `Version` (not saved) goes up with every change, so the map lists are rebuilt straight away (FR-019).
- **Return to Default:** switches to their start values, `plantChanges` emptied. Doesn't touch any map (FR-018).
- A Def name that isn't in the game is kept and otherwise ignored (FR-020).
- Ticking a plant back to its starting value removes its entry.

## Starting list

A plant is ticked at the start when its tree category is `Super` **or** its Def name is one of the eight in the spec's "Starting list". The developer takes the exact Def names from the game's Defs. Names from a DLC that isn't there match nothing, which is fine.

## Rules on plain values

No map, no Defs, no `Find`. The game-facing classes look the values up and call these.

| Rule | Takes | Gives | Spec |
|---|---|---|---|
| `Rules.PlantIsLeftAlone` | kind ticked, Prevent Cutting on, in a growing zone or planter | left alone? | FR-012 |
| `Rules.PlantIsWanted` | is a tree, plants switch, trees switch, left alone, marked for extraction | cut it? | FR-004, FR-017 |
| `Rules.ChunkIsWanted` | rocks switch, is a rock chunk, already in storage that accepts it | carry it off? | FR-005, FR-006 |
| `Rules.LayersToClear` | snow depth, sand depth, snow switch, sand switch | none, snow, sand or both. Only switched-on layers count. None of them 0.2 deep or more: none. Otherwise every switched-on layer that lies there at all, a thin one too, as the game does | FR-007, S8 |
| `Rules.FilthIsWanted` | clean switch, in the home area, ticks since it was last added to | clean it? (not in the home area, from 600 ticks) | FR-023 |
| `Rules.ListsAreStale` | ticks now, ticks at last rebuild, something changed | rebuild? (from 250 ticks) | D3 |
| `DropRing.Cells` | marked cells, map width and height, reach 10 | the cells outside within reach, diagonals counting as one | FR-005, S7 |
| `PlantList.IsStartingPlant` | Def name, special tree | ticked at the start? | FR-016 |
| `PlantList.IsTicked` / `Set` / `Reset` | Def name, starting value, the player's changes | current tick | FR-018, FR-020 |
| `PlantList.Matches` | name, search text, mod, chosen mod, ticked, only ticked | show this row? Capitals don't matter | FR-015 |

## Work, from candidate to done

**Plant** (`GK_CutInArea`): in the area, `PlantIsWanted`, not hidden by fog, not burning, can be reserved, and the colonist is willing to cut it (`PlantUtility.PawnWillingToCutPlant_Job`) → walk → cut → yield as by hand → gone. The job ends at once when the plant leaves the area or stops being wanted. A stump left by a felled tree joins the same job if it is wanted itself.

**Chunk**: in the area, `ChunkIsWanted`, `HaulAIUtility.PawnCanAutomaticallyHaulFast` → a better storage exists: the game's storage job → otherwise the nearest ring cell that is allowed, reachable, reservable, standable, not a door, free, not burning, not a trap, not in a growing zone and not next to rock marked for mining → the game's `HaulToCell`, not as storage, ignoring marks → otherwise nothing, and `noDropSpotUntil` is set.

**Snow and sand** (`GK_ClearSnowInArea`): in the area, `LayersToClear` isn't none, not hidden by fog, can be reserved → walk → work of 50 per unit of depth of the layers being cleared → those layers to 0. The job ends when nothing is left to clear.

**Filth** (`GK_CleanInArea`): in the area, `FilthIsWanted`, not hidden by fog, can be reserved → up to 15 pieces nearby in the same room → each cleaned as in the game. A piece that is no longer wanted is skipped.

A direct order from the player (right click, "prioritize") follows the same checks, but ignores `noDropSpotUntil`.

All of these start from the lists. A thing that appeared after the last rebuild can be missing from them for up to 250 ticks, also for a right-click "prioritize".
