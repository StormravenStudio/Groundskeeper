# Connected mods: Groundskeeper

Every other mod this one touches: needs, supports, adds content for, or was checked against. One place to look when one of them updates or a player reports a clash. Public file: never say whose game a mod came from, and never copy another author's code here.

**Last checked:** 2027-01-01, with RimWorld 1.7

| Mod | Workshop | Needed? | What we rely on | Official? | Version checked | What was tested |
|---|---|---|---|---|---|---|
| Harmony | https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077 | Required | Listed as a dependency and loaded first | Yes, a public library | Workshop version, 2027-01-01 | Every test runs with it |
| Clear Ground | https://steamcommunity.com/sharedfiles/filedetails/?id=2013560306 | Not needed: this mod replaces it | Nothing | No | | Not tested: running both isn't supported |
| Stackable Chunks | https://steamcommunity.com/sharedfiles/filedetails/?id=3222674854 | No | Nothing. It lets rock chunks stack | No | Workshop version, 2027-01-01 | All in-game tests together with Complex Jobs: one difference, a chunk can join a stack already stored inside the area and stay there, which is allowed |
| [FSF] Complex Jobs | https://steamcommunity.com/sharedfiles/filedetails/?id=2069684319 | No | Nothing. It renames and reorders work columns; our jobs stay under Plant cut, Haul (which it renames) and Clean | No | Workshop version, 2027-01-01 | All in-game tests together with Stackable Chunks, default settings. Its "Clear Snow" work type setting not tested |

- **What we rely on:** the exact things that would break us if they changed: Def names, public classes and methods, a setting, a texture path.
- **Official?** "Yes" when the author offers it for other mods (a public API, a documented Def), "No" when we found it by reading their mod and it could change without notice.
- **What was tested:** the scenario or the look, in a few words, or "Not tested" and why.

Plants added by other mods and DLCs show up in the options list by themselves, with nothing to set up. Special trees (the game's top tree category) from other mods start ticked. No other mod's plants have been tested.

## If one of them changes
Nothing depends on another mod beyond Harmony being there. A change in Clear Ground doesn't affect this mod.

## Known clashes
- **Clear Ground:** running both isn't supported. It doesn't know about our list of plants to leave alone, so its areas would still be cleared of them. Use one or the other.

## Good to know
These come from the game itself rather than from another mod.

- The anima tree and the other special trees have the game's Prevent Cutting on by default. To have one cut, it must be unticked in the options and Prevent Cutting switched off on the tree.
- The marked area doesn't travel with a gravship and has to be marked again.
