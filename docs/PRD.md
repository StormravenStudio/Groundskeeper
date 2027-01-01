# Groundskeeper — Product Requirements Document

**Status:** Approved by the customer on 2026-12-30.

_Written 2026-12-30. Product level only: what the player experiences and why. Technical decisions belong in the specs._

## 1. Summary

Mark an area, and your colonists keep it clear: plants, trees, rock chunks, sand and snow all go, and they go again whenever they come back. The difference is the list of plants to leave alone, which you set in the options. Anima trees and anima grass are on it from the start, so you can have a tidy clearing around your anima tree without losing the tree. For RimWorld 1.7.

## 2. Goals

- An area you mark stays clear without you having to give orders again.
- A plant you want to keep is never cut because of a cleared area.
- One mod does the whole job, so you don't need another ground-clearing mod next to it.

## 3. Non-Goals (v1)

- No different plant lists for different areas. One list covers them all.
- No mining: natural rock walls, ore and mountains stay.
- No clearing of buildings, items other than rock chunks, or corpses. Filth, rubble included, is only cleaned up with "Keep the area clean" on (section 5).
- No replanting or gardening.

## 4. Target Platform & Dependencies

| Item | Decision |
|---|---|
| RimWorld version | 1.7 only (studio policy) |
| Hard dependency | Harmony |
| Soft dependency | None. Plants from other mods show up in the list by themselves |
| DLC dependency | None required. Plants, sand and other things from a DLC are handled when you have it |

## 5. Core Mechanic

### 5.1 Marking an area
- Two buttons sit with the other zone and area buttons:
  - **Expand ground clearing:** drag over the ground you want kept clear.
  - **Clear ground clearing:** drag over ground to take it out of the area again.
- They work like the home area buttons. The area shows as a color on the map while you're using them.
- Taking ground out of the area doesn't bring anything back. Colonists just stop clearing it.

### 5.2 What gets cleared
| What | What colonists do |
|---|---|
| Grass, bushes, wild flowers and other plants | Cut them |
| Trees | Cut them down; you get the wood as usual |
| Rock chunks | Carry them to a stockpile that accepts them, or just outside the area if there isn't one |
| Sand and snow lying on the ground | Clear it away |

- Whatever comes back is cleared again.
- Colonists do this by themselves as part of their normal work, following your work priorities.

### 5.3 What is always left alone
- Every plant on your list in the options.
- Every plant with **Prevent Cutting** turned on, even if it isn't on your list.
- Crops and flowers planted in a growing zone or a planter. Wild flowers aren't protected, unless you tick them.

### 5.4 The options menu
- **Plants to leave alone:** every plant in your game, including ones from other mods, with a search box. Tick a plant to keep it.
- **What to clear:** plants, trees, rocks, sand and snow can each be switched off. All are on from the start.
- **Keep the area clean:** one switch for all areas, off from the start. While it's on, colonists also clean up filth, blood and rubble in the marked areas, even outside the home area. (Added 2026-12-31, change request C1.)
- **Return to Default:** puts everything back as it was.

## 6. Starter Content (v1)

_Draft for review._

| Left alone from the start | Why |
|---|---|
| Anima tree and anima grass | The reason for this mod |
| The other special trees, such as Gauranlen | Losing one by accident hurts just as much |

Everything else is cleared until you tick it.

## 7. Compatibility

- It takes the place of Clear Ground. Running both isn't supported: Clear Ground wouldn't know about your list.
- Plants from other mods can be ticked like any other.

## 8. Success Criteria

- Loads cleanly with no errors in the dev console, with and without the DLCs.
- An anima tree and its grass inside a cleared area are still standing after several seasons, while everything around them is gone.
- A plant with Prevent Cutting on, inside a cleared area, is never cut.
- Grass, wild flowers, trees, rock chunks, sand and snow in the area are removed, and removed again when they return.
- Ticking a plant in the options works straight away in a running game.
- Crops in a growing zone that overlaps the area are not touched.
- A big cleared area doesn't noticeably slow the game down.

## 9. Open Questions

_Answered by the customer on 2026-12-30: the name is Groundskeeper, and rocks means rock chunks only._

- **Which work each job belongs to** (us): we assume the same work types the game already uses for cutting plants, hauling and clearing snow.
- **Pictures for the two buttons** (the customer): our own, not Clear Ground's.

## 10. Out of Scope / Future Considerations

- Different plant lists for different areas.
- 2026-12-30: The customer asked for plants, trees, rocks, sand and snow, not only plants, and for two buttons like the existing area buttons.
