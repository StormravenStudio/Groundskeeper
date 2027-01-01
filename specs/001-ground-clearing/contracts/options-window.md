# Contract: The options page

Layout as in mockup round 1, approved on 2026-12-31. From top to bottom:

1. "Colonists clear these from the marked area:"
2. Five tick boxes in one row: Plants, Trees, Rock chunks, Sand, Snow. All on at the start.
3. One tick box: Keep the area clean. Next to it in gray: "Also clean up filth, blood and rubble there. Off from the start."
4. A line.
5. Heading "Plants to leave alone", below it "Ticked plants are never cut because of the area."
6. One row: Search box, button "Mod: All mods", tick box "Only show ticked", and at the right "8 ticked".
7. The list: tick box, plant name, and at the right in gray the mod or DLC it comes from. Every other row is shaded.
8. Button "Return to Default", bottom left.

## Behavior

- **Rows:** every plant kind in the game, sorted by name, then by mod. Two plants with the same name both appear.
- **Search, mod and "Only show ticked"** work together. Opening the page clears the search, sets "All mods" and turns "Only show ticked" off.
- **Mod button:** opens a menu with "All mods" and each mod that has plants, sorted by name.
- **"8 ticked"** counts ticked plants that are in the game now, whatever the list is narrowed to.
- **With "Only show ticked" on,** unticking a plant leaves its row in place until the search, the mod or that tick changes, so a slip can be put right.
- **No match:** the list shows "No plants found."
- **Changes count at once,** with the page still open, and are saved when it is closed.
- **Return to Default** works straight away, without asking first, and leaves the search, mod and "Only show ticked" as they are.
- **Cost:** the rows are only worked out again when something changes, and only the visible ones are drawn. 500 plants are no slower to scroll than 50.
