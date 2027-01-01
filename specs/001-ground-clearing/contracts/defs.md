# Contract: Defs, names and text

Def names and saved field names don't change after the first public release (Constitution VII).

## WorkGiverDefs

| Def name | Work type | `priorityInType` | Scans | Class |
|---|---|---|---|---|
| `GK_CutPlantsInArea` | PlantCutting | -10 | things | `WorkGiver_CutInArea` |
| `GK_HaulChunksFromArea` | Hauling | -10 | things | `WorkGiver_ChunksFromArea` |
| `GK_ClearSnowInArea` | Cleaning | 9 | cells only | `WorkGiver_ClearSnowInArea` |
| `GK_CleanFilthInArea` | Cleaning | -10 | things | `WorkGiver_CleanInArea` |

- All need Manipulation. `canBeDoneByMechs` stays at the game's default (yes).
- The order values come from research R6. They must not equal a value the game uses in the same work type.
- `ShouldSkip` is true when the map has no marked cells, the switch is off or the list is empty.

## JobDefs

| Def name | Class | Report text |
|---|---|---|
| `GK_CutInArea` | `JobDriver_CutInArea`, from `JobDriver_PlantCut` | cutting TargetA. |
| `GK_ClearSnowInArea` | `JobDriver_ClearSnowInArea` | clearing snow. / clearing sand. |
| `GK_CleanInArea` | `JobDriver_CleanInArea` | cleaning TargetA. |

`allowOpportunisticPrefix` is true for all three, as for the game's own.

## XML patch: the two buttons

In the DesignationCategoryDef `Zone`, `specialDesignatorClasses`: insert `Groundskeeper.Designator_GroundClearingExpand` and `Groundskeeper.Designator_GroundClearingClear`, in that order, straight after `Designator_AreaAllowedClear` (mockup round 1). If that entry isn't there, add them at the end of the list.

| Button | Label | Picture |
|---|---|---|
| Expand | Expand ground clearing | `UI/Designators/GroundClearingOn` |
| Clear | Clear ground clearing | `UI/Designators/GroundClearingOff` |

- They drag and sound like the home area buttons. No hotkey: the game's are taken, and none was asked for.
- Pictures: 128 by 128, transparent, redrawn at that size from the drawing in mockup round 1. Ours, drawn by script.

## Area color

Lime-yellow, RGB 210, 255, 40, at the game's usual see-through level for areas (the mockup used 30%).

## Text

All in `Languages/English/Keyed/Groundskeeper.xml` with the prefix `GK_`, except Def labels. American spelling, as in the game. Button descriptions:

- **Expand ground clearing:** "Mark ground that colonists keep clear. They cut plants and trees, carry off rock chunks, and clear away sand and snow. Choose what to leave alone in the mod's options."
- **Clear ground clearing:** "Take ground out of the area that colonists keep clear. Nothing that was removed comes back."
