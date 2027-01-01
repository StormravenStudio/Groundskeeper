# Groundskeeper: ready to try

## What we're building
Two new buttons in the Zone tab, "Expand ground clearing" and "Clear ground clearing". Mark an area, and your colonists keep it clear: plants, trees, rock chunks, sand and snow. The plants you want to keep are ticked in the mod's options.

## What we tested today
- The whole set of in-game tests passed with all the DLCs, and with the base game alone.
- We compared screenshots of the buttons, the marked area and the options page with the mockup.
- We also ran the tests next to Stackable Chunks and Complex Jobs.

## Issues we found (and fixed)
- With a lot of loose rock chunks and nowhere to put them, the game slowed down noticeably. This is much better now, though a very large pile of chunks with no room can still cause a brief hitch.
- With Stackable Chunks, a chunk can be added to a stack that is already stored inside the marked area, and it stays there. That follows the rule that stored chunks are left alone.

## Decisions you made
- Lime-yellow for the marked area, shown only while one of the two buttons is selected.
- The button pictures and the options page as in the mockup.
- "Keep the area clean" is in this first version, and is off from the start.

## Where this leaves ground clearing
Built and ready for you to try. The art was made with an AI image generator.
