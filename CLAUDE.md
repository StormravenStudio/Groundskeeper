# Groundskeeper

Studio rules come from `E:\RimWorldDev\CLAUDE.md` (loaded automatically). This file only adds facts about this mod.

- **Product docs:** `docs/PRD.md` (living), `docs/proposals/` (approved feature proposals), `docs/updates/` (progress reports), `docs/connected-mods.md` (every other mod we touch).
- **Specs:** `specs/NNN-<feature>/`, one per feature.
- **Version:** RimWorld 1.7 only. No `LoadFolders.xml`, no 1.6 folder; the assembly goes in `Assemblies/` (net10.0, Harmony 3.0).
- **Hard dependency:** Harmony. No DLC required.
- **Soft dependencies:** none. Plants from other mods and DLCs show up in the options list by themselves.
- **Replaces Clear Ground** (another author's mod). Running both isn't supported. Never copy its code or art.
- **Rule tests:** `Tests/Rules/` (numbers and decisions, run without opening RimWorld); everything else is Pickle. Each rule is tested once.
