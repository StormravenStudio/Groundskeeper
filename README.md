# Groundskeeper

Mark an area, and your colonists keep it clear: plants, trees, rock chunks, sand and snow all go, and they go again whenever they come back. The difference is the list of plants to leave alone, which you set in the options. Anima trees and anima grass are on it from the start, so you can have a tidy clearing around your anima tree without losing the tree.

In development. The full product requirements are in [docs/PRD.md](docs/PRD.md).

## How to use it

1. Open Architect, then Zone, choose **Expand ground clearing** and drag over the ground. **Clear ground clearing** takes ground out again.
2. Colonists do the work by themselves: cutting under Plant cut, rock chunks under Haul, and sand, snow and cleaning under Clean.
3. In the mod's options, choose what they clear and which plants they leave alone.

Rock chunks go to a stockpile that takes them, or else just outside the area. "Keep the area clean" is off from the start; switch it on to have filth, blood and rubble cleaned up there too.

## What is left alone

- Plants you have ticked in the options.
- Plants with the game's Prevent Cutting on.
- Any plant in a growing zone or planter, whether it was sown there or came up by itself.

## Good to know

- **Special trees:** the anima tree and the other special trees have Prevent Cutting on by default. To have one cut, untick it in the options and also switch Prevent Cutting off on the tree itself.
- **Gravships:** the marked area doesn't travel with the ship. Mark it again where you land.
- **Clear Ground:** running both mods together isn't supported. Use one or the other.
- **Removing the mod:** after removing it from a saved game, the first load can show a red error message or a few. Save the game again and they're gone.

## Requirements

- RimWorld 1.7
- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)
- No DLC needed.

## Credits

Built with the help of Claude (Anthropic).
