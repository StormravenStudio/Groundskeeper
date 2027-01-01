# Connected mods: Groundskeeper

Every other mod this one touches: needs, supports, adds content for, or was checked against. One place to look when one of them updates or a player reports a clash. Public file: never say whose game a mod came from, and never copy another author's code here.

**Last checked:** not yet; nothing is built

| Mod | Workshop | Needed? | What we rely on | Official? | Version checked | What was tested |
|---|---|---|---|---|---|---|
| Harmony | https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077 | Required | Patching the game | Yes, a public library | | Every test runs with it |
| Clear Ground | https://steamcommunity.com/sharedfiles/filedetails/?id=2013560306 | Not needed: this mod replaces it | Nothing | No | | Not tested |

- **What we rely on:** the exact things that would break us if they changed: Def names, public classes and methods, a setting, a texture path.
- **Official?** "Yes" when the author offers it for other mods (a public API, a documented Def), "No" when we found it by reading their mod and it could change without notice.
- **What was tested:** the scenario or the look, in a few words, or "Not tested" and why.

## If one of them changes
_For each "No" above: what a player would notice, and what we do about it (nothing happens, the feature switches itself off, an error in the log)._

## Known clashes
- **Clear Ground:** running both isn't supported. It doesn't know about our list of plants to leave alone, so its areas would still be cleared of them. Use one or the other.
