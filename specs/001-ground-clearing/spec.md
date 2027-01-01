# Feature Specification: Ground clearing

**Feature Branch**: `001-ground-clearing`

**Created**: 2026-12-31

**Status**: Scenarios and look approved by the customer on 2026-12-31; ready to build

**Input**: `docs/PRD.md` (approved by the customer on 2026-12-30): mark an area and colonists keep it clear of plants, trees, rock chunks, sand and snow, except for the plants on a list the player sets in the options. Plus change request C1, approved by the owner on 2026-12-31: an extra switch, "Keep the area clean".

## User Scenarios & Testing *(mandatory)*

### User Story 1 - A clearing that stays clear, with the anima tree still in it (Priority: P1)

The player drags an area over overgrown ground around an anima tree. Colonists cut the grass, bushes, wild flowers and trees there as part of their normal work, and cut them again when they grow back. The anima tree and its grass stay.

**Why this priority**: This is the reason the mod exists. It is worth having even without chunks, sand or snow.

**Independent Test**: Mark ground holding ordinary plants, a tree, an anima tree and anima grass; let a colonist work; only the anima tree and grass are left. Spawn a new wild plant there; it goes too.

**Acceptance Scenarios**:

1. **Given** the Architect menu's Zone tab is open, **When** the player looks at the area buttons, **Then** "Expand ground clearing" and "Clear ground clearing" are there, each with its own picture and description.
2. **Given** "Expand ground clearing" is selected, **When** the player drags over ground, **Then** that ground joins the area and the area shows as a color on the map.
3. **Given** a marked area, **When** the player drags over part of it with "Clear ground clearing", **Then** that part leaves the area, colonists stop clearing it, and nothing already removed comes back.
4. **Given** neither button is selected, **When** the player looks at the map, **Then** the area's color isn't shown.
5. **Given** grass, a bush and wild flowers in the area and a colonist who can cut plants, **When** the colonist gets to that work, **Then** they cut all of them without an order from the player.
6. **Given** a grown tree in the area, **When** a colonist clears it, **Then** the player gets the same wood as from cutting it by hand.
7. **Given** a cleared area, **When** a new wild plant grows in it, **Then** a colonist cuts it too.
8. **Given** an anima tree and anima grass in the area and the options never opened, **When** everything else has been cleared, **Then** the tree and the grass are still standing and undamaged.
9. **Given** a plant just outside the area, **When** colonists clear the area, **Then** that plant is left alone.
10. **Given** a colonist whose plant cutting is switched off in the work priorities, or whose allowed area leaves out the marked ground, **When** there are plants to clear, **Then** that colonist doesn't clear them.
11. **Given** a marked area, **When** the game is saved and loaded, **Then** the area is the same and clearing goes on.

---

### User Story 2 - Choosing which plants to leave alone (Priority: P1)

The player opens the mod's options, searches for a plant, ticks it, and from that moment colonists leave it alone in every cleared area. Plants with the game's own Prevent Cutting on, and planted crops and flowers, are safe without being ticked.

**Why this priority**: The list is what this mod adds over the one it replaces, and a wrongly cut plant can't be undone.

**Independent Test**: Tick one ordinary plant while a game is running; it survives in a marked area while its unticked neighbors are cut.

**Acceptance Scenarios**:

1. **Given** the options are open, **When** the player looks at "Plants to leave alone", **Then** every plant in their game is listed, including plants from DLCs and other mods, each with a tick box.
2. **Given** the plant list, **When** the player types part of a plant's name in the search box, **Then** only the matching plants are shown, whether typed in capitals or not.
3. **Given** the mod is new to the game, **When** the player opens the list, **Then** the plants in the starting list (see Requirements) that are in their game are ticked and nothing else is.
4. **Given** a running game with a plant in the area, **When** the player ticks that kind of plant and closes the options, **Then** it isn't cut, even if a colonist was already on the way to it.
5. **Given** a ticked plant in the area, **When** the player unticks it, **Then** colonists clear it from then on, without a restart.
6. **Given** a plant with Prevent Cutting on that isn't ticked, **When** colonists clear the area around it, **Then** it is never cut.
7. **Given** the area overlaps a growing zone with crops, or a planter with flowers, **When** colonists clear the area, **Then** those crops and flowers aren't touched, and wild flowers beside them are cut.
8. **Given** the player has changed the list, **When** they restart the game, **Then** their choices are still there, in every colony.
9. **Given** a ticked plant from another mod, **When** that mod is removed and later added again, **Then** the game loads without errors both times and the plant is still ticked at the end.

---

### User Story 3 - Rock chunks are carried off (Priority: P2)

Colonists haul rock chunks out of the area: to a stockpile that accepts them, or just outside the area if there is none.

**Why this priority**: Chunks are the most visible thing left once the plants are gone.

**Independent Test**: Put chunks in a marked area, once with a stockpile for chunks and once without; each time the area ends up free of them and stays so.

**Acceptance Scenarios**:

1. **Given** a chunk in the area and a stockpile outside it that accepts chunks, **When** a colonist hauls it, **Then** it ends up in that stockpile.
2. **Given** a chunk in the area and no stockpile that accepts it, **When** a colonist hauls it, **Then** it is put down on free ground just outside the area.
3. **Given** a chunk that was put down just outside the area, **When** time passes, **Then** colonists don't keep moving it.
4. **Given** a stockpile inside the area that accepts chunks, **When** chunks are stored in it, **Then** they stay there.
5. **Given** rock walls, ore, buildings, corpses, rubble and other items in the area and "Keep the area clean" off, **When** colonists clear it, **Then** none of them are mined, taken down, moved or cleaned because of the area.
6. **Given** a chunk the player has forbidden, **When** colonists clear the area, **Then** it is left where it is.

---

### User Story 4 - Sand and snow are cleared away (Priority: P2)

Snow that falls and sand that settles in the area is cleared away, and again after the next fall.

**Why this priority**: Wanted in the first version, but seasonal or only there with a DLC.

**Independent Test**: Put snow on a marked area and let a colonist work; the snow is gone there and still lies outside. Same for sand.

**Acceptance Scenarios**:

1. **Given** snow lying in the area, **When** a colonist does their snow-clearing work, **Then** the snow is gone from the area and still lies outside it.
2. **Given** a game that has sand lying on the ground, **When** sand settles in the area, **Then** colonists clear it in the same way.
3. **Given** a cleared area, **When** snow or sand builds up again, **Then** it is cleared again.
4. **Given** a game without the DLC that adds sand, **When** the mod is used, **Then** everything else works and there are no errors.
5. **Given** the game's own snow-clearing area on other ground, **When** both areas are in use, **Then** the game's own area works as it does without the mod.

---

### User Story 5 - Switching off what shouldn't be cleared (Priority: P3)

In the options the player switches off, say, trees and rocks, and colonists clear only the rest. Return to Default puts everything back.

**Why this priority**: The mod is useful with everything on; this is for fine-tuning.

**Independent Test**: Switch off one of the five kinds of clearing, mark an area that holds all five, and see that only that one stays.

**Acceptance Scenarios**:

1. **Given** the mod is new to the game, **When** the player opens the options, **Then** plants, trees, rocks, sand and snow each have a switch and all five are on, and the switch "Keep the area clean" is there and off.
2. **Given** one switch is off, **When** colonists clear an area holding all five, **Then** they leave that one and clear the others.
3. **Given** a running game, **When** the player turns a switch on or off, **Then** it works straight away.
4. **Given** the player has changed switches and ticks, **When** they press Return to Default, **Then** the five switches are on, "Keep the area clean" is off, the list is as it was at the start, and marked areas on the map are unchanged.

### User Story 6 - Keeping the area clean too (Priority: P3)

The player turns on "Keep the area clean" in the options, and colonists also clean up filth, blood and rubble in the marked areas, even far from the base. It is off until the player turns it on.

**Why this priority**: Asked for after the PRD was approved (C1). The rest works without it.

**Independent Test**: Put dirt, blood and rubble in a marked area outside the home area. With the switch off they stay; with it on they are cleaned up, and the same things just outside the area stay.

**Acceptance Scenarios**:

1. **Given** the switch is off, **When** there is filth, blood or rubble in an area outside the home area, **Then** nobody cleans it up because of the area.
2. **Given** the switch is on, **When** there is filth, blood or rubble in the area, outside the home area, **Then** a colonist who does cleaning work cleans it up.
3. **Given** the switch is on, **When** there is filth outside both the area and the home area, **Then** it is left alone.
4. **Given** the switch is on and there is filth both in the home area and in a marked area outside it, **When** a colonist goes cleaning, **Then** they do the home area first.
5. **Given** a running game, **When** the player turns the switch on or off, **Then** it works straight away, in all areas and colonies.
6. **Given** the switch is on, **When** new filth lands in a cleaned area, **Then** it is cleaned up again.

### Edge Cases

- "Keep the area clean" is on and the area overlaps the home area: the filth there is cleaned once, as home-area cleaning.

- A plant becomes protected (ticked, or Prevent Cutting turned on) while a colonist is walking to it or cutting it: the work stops and the plant stays.
- The player orders a protected plant cut by hand: the order is carried out as usual. The list only stops cutting caused by the area.
- The player has marked a tree in the area for extraction, to move it: it isn't cut because of the area.
- Nobody can reach the thing to be cleared, or it is reserved by someone else: it is skipped, with no repeated attempts and no errors.
- There is no free ground within 10 tiles of the edge of the area for a chunk: it stays where it is until there is.
- The area covers the whole map, so there is no "outside": chunks with no stockpile stay where they are.
- The area overlaps the home area, a stockpile or an allowed area: each works as it does without the mod.
- Colonists whose beliefs forbid or dislike cutting trees: the game's own rules for them apply.
- The area is marked before a building goes up on it: the building is left alone.
- The mod is added to a colony in progress: it starts with no area, and nothing is cleared until the player marks one.
- The map is abandoned or left: its area goes with it and other maps keep theirs. That includes leaving by gravship: unlike the game's own areas, this one doesn't travel with the ship and has to be marked again.
- Mechanoids that do the same kind of work (cutting, hauling, cleaning) clear the area too, as they do the game's own jobs of that kind.
- A colonist is already carrying off a chunk when the area or the switch changes: that one chunk is still put away.

## Requirements *(mandatory)*

### Functional Requirements

**The area**

- **FR-001**: The mod MUST add two buttons beside the game's other zone and area buttons, "Expand ground clearing" and "Clear ground clearing", which add dragged ground to the area and take it out.
- **FR-002**: The area MUST be shown in lime-yellow on the map while either button is in use, and not otherwise.
- **FR-003**: Each map MUST have one ground-clearing area of its own, saved with the game.

**What is cleared**

- **FR-004**: Colonists MUST, without orders, cut wild plants and trees in the area, and the player MUST get what cutting them by hand would give.
- **FR-005**: Colonists MUST move rock chunks in the area to a stockpile that accepts them or, when there is none, to the nearest free ground outside the area, at most 10 tiles from its edge (S7).
- **FR-006**: A chunk in a stockpile that accepts it, even inside the area, or already put down outside the area MUST NOT be moved because of the area.
- **FR-007**: Colonists MUST clear away snow lying in the area, and sand where the game has it.
- **FR-008**: Anything in FR-004, FR-005 and FR-007 that comes back MUST be cleared again for as long as the ground is marked. A plant is cut as soon as it comes up, however small (S3).
- **FR-009**: Clearing MUST be part of the work the game already has (Plant cut for plants and trees, Haul for chunks, Clean for snow, sand, filth and rubble, as in the game itself), and MUST follow work priorities, allowed areas and forbidden items. Within each kind of work, the colony's ordinary jobs come first and clearing the area after them; snow and sand go in the same order as in the game's own snow-clearing area (S2).
- **FR-010**: Nothing else may be changed because of the area: not rock walls, ore, buildings, other items or corpses, filth and rubble only as FR-023 says, and nothing outside the area except where a chunk is put down.
- **FR-011**: Work that can't be done MUST be skipped without repeated attempts or errors.

- **FR-023**: While "Keep the area clean" is on, colonists MUST also clean up filth, blood and rubble in the area, inside or outside the home area, after the cleaning in the home area. While it is off, the area MUST NOT cause any of that.

**What is left alone**

- **FR-012**: A plant MUST NOT be cut because of the area when its kind is ticked in the list, when it has Prevent Cutting on, or when it was planted in a growing zone or a planter.
- **FR-013**: FR-012 MUST be checked when the work is given out and again just before the plant is cut.
- **FR-014**: Cutting the player orders by hand MUST work as it does without the mod, for protected plants too.

**The options**

- **FR-015**: The options MUST list every plant in the player's game, from DLCs and other mods too, each with a tick box and the name of the mod or DLC it comes from. The list can be narrowed by a search box (name), a button that shows one mod's plants only, and a tick "Only show ticked", which is off when the options are opened. The number of ticked plants is shown.
- **FR-016**: At the start, the plants in "Starting list" below MUST be ticked and everything else unticked.
- **FR-017**: The options MUST have a switch each for plants, trees, rocks, sand and snow, all on at the start, and a switch "Keep the area clean" for all areas, off at the start.
- **FR-018**: "Return to Default" MUST restore the starting ticks and switches and MUST NOT change any marked area.
- **FR-019**: Changes in the options MUST work straight away in a running game, apply to all colonies and survive restarts.
- **FR-020**: A ticked plant whose mod or DLC is missing MUST cause no error, and MUST still be ticked when it returns.

**Running alongside everything else**

- **FR-021**: The mod MUST load without errors or warnings, with and without the DLCs, and MUST be safe to add to a colony in progress.
- **FR-022**: All text the player sees MUST be translatable.

### Starting list

Taken from the plants in RimWorld 1.7 and its DLCs (checked 2026-12-31). A plant is only listed when its DLC is there.

| Ticked at the start | From | Why |
|---|---|---|
| Anima tree | Royalty | Special tree |
| Anima grass | Royalty | Grows from the anima tree |
| Gauranlen tree | Ideology | Special tree |
| Gauranlen moss | Ideology | Grows from the Gauranlen tree (Q7) |
| Gauranlen pod | Ideology | Holds the seed for a new Gauranlen tree (Q7) |
| Polux tree | Biotech | Special tree |
| Harbinger tree | Anomaly | Special tree (Q7) |
| Archean tree | Odyssey | Special tree |

The five trees are exactly the ones the game puts in its own "super" tree group. A tree from another mod that is in that group is ticked at the start too. Stumps of special trees are ordinary stumps and aren't on the list.

### Key Entities

- **Ground-clearing area**: the marked ground on one map. Saved with the game.
- **Plants to leave alone**: one list for the whole game of the kinds of plant that are ticked. Belongs to the player's options, not to a colony.
- **What to clear**: five switches (plants, trees, rocks, sand, snow) and "Keep the area clean". Belongs to the player's options.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: With the options as they come, after four seasons no anima tree or anima grass in a marked area has been cut because of the area, while the ordinary plants around them are gone.
- **SC-002**: With a free colonist who can do the work, all unprotected plants, trees, chunks, sand and snow in a marked area of 10 by 10 are gone within two in-game days, and things that come back are gone within two more.
- **SC-003**: No plant that is ticked, has Prevent Cutting on, or was planted in a growing zone or planter is ever cut because of the area.
- **SC-004**: A player can find a plant by name and tick it in under 15 seconds with 500 plants in the list.
- **SC-005**: With a marked area of 100 by 100 and 20 colonists, the game runs no more than 5% slower than without the area.
- **SC-006**: There are no errors or warnings from the mod on loading, with and without the DLCs, or while clearing.

## Assumptions

- "Trees" are the plants the game itself counts as trees, including saplings and every kind of stump (chopped, smashed, burned); "plants" are all the others. Felling a tree leaves a stump, and the stump is cleared too.
- Plants are cut whether or not they are ripe; the player gets what cutting by hand gives at that moment, which is nothing for an unripe berry bush or healroot (Q8).
- A wild plant that comes up inside a growing zone is left to the game's own growing work.
- A tree, crop or flower planted in a zone or planter that has since been removed counts as wild (Q9).
- A boomshroom is cut like any other plant. It explodes when it is damaged, not when it is cut (research R4).
- Snow and sand are cleared as far as the game's own snow clearing does it, which leaves a thin dusting (research R2).
- SC-002, SC-004 and SC-005 are the dev side's own targets; the PRD gives no numbers.
- The two buttons use the pictures from mockup round 1 (a sickle over a tuft of grass, with a red bar for "Clear"), which we drew ourselves. The customer chose to keep them.
- Running alongside Clear Ground isn't supported (PRD section 7).
- Out of scope (PRD sections 3 and 10): different lists for different areas, mining, clearing buildings or other items, and replanting.

## Scenario review (confirmed by the customer on 2026-12-31)

Every number or rule a player will notice, next to the acceptance scenarios above. The customer approved the whole list with our suggestions.

| # | What | Our suggestion |
|---|---|---|
| S1 | Who clears, and under which work | Any colonist with that work switched on: Plant cut for plants and trees, Haul for rock chunks, Clean for snow and sand. No skill needed. |
| S2 | What comes first | Within each kind of work, the colony's ordinary jobs come first (plants you marked by hand, normal hauling); clearing the area comes after them. Snow and sand go in the same order as in the game's own snow-clearing area. |
| S3 | How soon a plant that grows back is cut | As soon as it comes up, however small. |
| S4 | Plants that aren't ripe (Q8) | Cut straight away; you get nothing from an unripe berry bush or healroot. |
| S5 | Planted, but the growing zone is gone (Q9) | Counts as wild, so it is cut. |
| S6 | Trees | Includes saplings and stumps. Felling a tree leaves a stump, and the stump is cleared too. |
| S7 | Where chunks go without a stockpile | The nearest free ground outside the area, at most 10 tiles from its edge. If there is none, the chunk stays where it is. |
| S8 | How much snow and sand is cleared | The same as the game's own snow clearing does. |
| S9 | Left alone from the start (Q7) | The eight plants under "Starting list". |
| S10 | Switches | Plants, trees, rock chunks, sand and snow, all on from the start. "Keep the area clean" is off from the start (settled with the customer on 2026-12-30). |
| S11 | Number of areas | One area per map, in as many separate patches as you like. |
| S12 | Look | Place, button pictures and options layout as in mockup round 1, with the lime-yellow area (option B). |
| S13 | Keep the area clean: what comes first | The home area is cleaned first, then the marked areas, so a big area outdoors doesn't keep the base dirty. |

## Clarifications

### Settled with the customer before this spec (2026-12-30)

- The name is Groundskeeper.
- "Rocks" means rock chunks only.
- Planted crops and flowers are left alone; wild flowers are cut.
- A plant with Prevent Cutting on is always left alone.
- One plant list for all areas.
- Two buttons that work like the game's other area buttons.
- "Keep the area clean" (C1) is one switch for all areas, off at the start. It also covers filth, blood and rubble. The owner put it in the first version on 2026-12-31.

### Settled in the scenario review (2026-12-31)

- **S1-S13:** approved as listed above.
- **Q7:** the starting list of eight plants is right.
- **Q8:** plants that aren't ripe are cut straight away.
- **Q9:** something planted counts as wild once its growing zone or planter is gone, so it is cut.
- **Mockup round 1:** approved. The area is lime-yellow (option B) and is only shown while one of the two buttons is selected. The mockup's button pictures are the real ones. The options page is good as shown.

### Found while building

- **US3-6 (forbidden chunk):** the game's own rock chunks can't be forbidden by the player. "Forbidden" therefore means forbidden to a colonist, for example outside their allowed area. A chunk from another mod that can be forbidden is left alone too.

### Still open

Nothing that affects the build. The kind of picture for the Steam page is asked later.

Q numbers are the rows in the customer's question list. What we found in the game's code, and the decisions built on it, are in `research.md`.
