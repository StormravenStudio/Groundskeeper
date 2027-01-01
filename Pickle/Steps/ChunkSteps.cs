using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using RimWorks.Pickle;
using RimWorld;
using Verse;
using static Groundskeeper.Steps.ColonySteps;
using static Groundskeeper.Steps.Harness;

namespace Groundskeeper.Steps
{
    /// <summary>Things lying and built on the ground, stockpiles, and where a named thing ends up.</summary>
    [PickleSteps]
    public class ChunkSteps
    {
        private const int StepTimeoutSeconds = 600;

        /// <summary>The things one scenario named, and where it noted them.</summary>
        private sealed class Noted
        {
            public readonly Dictionary<string, Thing> Called = new Dictionary<string, Thing>();
            public readonly Dictionary<string, IntVec3> Places = new Dictionary<string, IntVec3>();
        }

        private static readonly ConditionalWeakTable<PickleContext, Noted> States = new ConditionalWeakTable<PickleContext, Noted>();

        // ====================================================================================
        // Helpers (main thread only)
        // ====================================================================================

        private static Thing Called(PickleContext ctx, string name)
        {
            ctx.Require(States.GetOrCreateValue(ctx).Called.TryGetValue(name, out Thing thing), $"nothing was called \"{name}\"");
            return thing;
        }

        private static string Where(Thing thing)
        {
            if (thing.Spawned)
            {
                return $"{thing.LabelShort} lies at ({thing.Position.x}, {thing.Position.z})";
            }

            return thing.Destroyed ? $"{thing.LabelShort} is destroyed" : $"{thing.LabelShort} is held by {thing.ParentHolder}";
        }

        private static string Seen(PickleContext ctx, string name)
        {
            return Where(Called(ctx, name)) + "; "
                + string.Join("; ", RequireMap(ctx).mapPawns.FreeColonistsSpawned.Select(Describe));
        }

        private static bool LiesOutside(PickleContext ctx, Thing thing)
        {
            return thing.Spawned && !RequireMap(ctx).GetComponent<MapComponent_GroundClearing>().IsMarked(thing.Position);
        }

        // ====================================================================================
        // Putting things on the map
        // ====================================================================================

        private static Thing Put(PickleContext ctx, string defName, int x, int z)
        {
            ThingDef def = Def<ThingDef>(ctx, defName);
            Thing thing = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.DefaultStuffFor(def) : null);

            // Natural rock and items have no faction, and the game logs an error for giving them one.
            if (def.category == ThingCategory.Building && def.CanHaveFaction)
            {
                thing.SetFaction(Faction.OfPlayer);
            }

            return GenSpawn.Spawn(thing, Cell(ctx, x, z), Find.CurrentMap, WipeMode.Vanish);
        }

        [Given("a {string} lies at \\({int}, {int}\\)")]
        public Task Lies(PickleContext ctx, string defName, int x, int z)
        {
            return OnMain(() => { Put(ctx, defName, x, z); });
        }

        [Given("a forbidden {string} lies at \\({int}, {int}\\)")]
        public Task LiesForbidden(PickleContext ctx, string defName, int x, int z)
        {
            return OnMain(() =>
            {
                Thing thing = Put(ctx, defName, x, z);
                thing.SetForbidden(true, false);
                ctx.Require(thing.IsForbidden(Faction.OfPlayer), $"the {defName} at ({x}, {z}) could not be forbidden");
            });
        }

        [Given("a {string} is built on the map at \\({int}, {int}\\)")]
        public Task Built(PickleContext ctx, string defName, int x, int z)
        {
            return OnMain(() => { Put(ctx, defName, x, z); });
        }

        [Given("a corpse of a {string} lies at \\({int}, {int}\\)")]
        public Task CorpseLies(PickleContext ctx, string kind, int x, int z)
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                IntVec3 cell = Cell(ctx, x, z);
                Pawn pawn = PawnGenerator.GeneratePawn(Def<PawnKindDef>(ctx, kind));
                GenSpawn.Spawn(pawn, cell, map, WipeMode.Vanish);
                pawn.Kill(null);
                ctx.Require(pawn.Corpse != null && pawn.Corpse.Spawned && pawn.Corpse.Position == cell,
                    $"no corpse of a {kind} came to lie at ({x}, {z})");
            });
        }

        [Given("filth {string} lies at \\({int}, {int}\\)")]
        public Task FilthLies(PickleContext ctx, string defName, int x, int z)
        {
            return OnMain(() =>
            {
                ctx.Require(FilthMaker.TryMakeFilth(Cell(ctx, x, z), RequireMap(ctx), Def<ThingDef>(ctx, defName)),
                    $"no {defName} could be made at ({x}, {z})");
            });
        }

        // ====================================================================================
        // Zones
        // ====================================================================================

        /// <summary>All of these have the same priority, and take stone chunks only.</summary>
        [Given("a stockpile zone for rock chunks covers \\({int}, {int}\\) to \\({int}, {int}\\)")]
        public Task ChunkStockpile(PickleContext ctx, int x1, int z1, int x2, int z2)
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                var zone = new Zone_Stockpile(StorageSettingsPreset.DefaultStockpile, map.zoneManager);
                map.zoneManager.RegisterZone(zone);
                foreach (IntVec3 cell in AreaSteps.Rect(x1, z1, x2, z2))
                {
                    zone.AddCell(cell);
                }

                zone.settings.filter.SetDisallowAll();
                zone.settings.filter.SetAllow(ThingCategoryDefOf.StoneChunks, true);
                zone.settings.Priority = StoragePriority.Normal;
                ctx.Require(zone.settings.filter.Allows(Def<ThingDef>(ctx, "ChunkGranite")), "the stockpile takes no rock chunks");
            });
        }

        [Given("a growing zone surrounds the ground from \\({int}, {int}\\) to \\({int}, {int}\\), {int} tiles wide")]
        public Task GrowingZoneAround(PickleContext ctx, int x1, int z1, int x2, int z2, int width)
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                CellRect inner = AreaSteps.Rect(x1, z1, x2, z2);
                var zone = new Zone_Growing(map.zoneManager);
                map.zoneManager.RegisterZone(zone);
                foreach (IntVec3 cell in inner.ExpandedBy(width))
                {
                    if (!inner.Contains(cell) && cell.InBounds(map))
                    {
                        zone.AddCell(cell);
                    }
                }
            });
        }

        // ====================================================================================
        // Where a named thing is
        // ====================================================================================

        [Given("I call the {string} at \\({int}, {int}\\) {string}")]
        public Task Call(PickleContext ctx, string defName, int x, int z, string name)
        {
            return OnMain(() =>
            {
                ThingDef def = Def<ThingDef>(ctx, defName);
                Thing thing = Cell(ctx, x, z).GetThingList(RequireMap(ctx)).FirstOrDefault(t => t.def == def);
                ctx.Require(thing != null, $"there is no {defName} at ({x}, {z})");
                States.GetOrCreateValue(ctx).Called[name] = thing;
            });
        }

        [When("the game runs until {string} lies outside the ground-clearing area, for at most {int} ticks", TimeoutSeconds = StepTimeoutSeconds)]
        public Task RunUntilOutside(PickleContext ctx, string name, int ticks)
        {
            return RunUntil(ctx, ticks, () => LiesOutside(ctx, Called(ctx, name)), () => Seen(ctx, name));
        }

        /// <summary>A diagonal step counts as one.</summary>
        [Then("{string} lies outside the ground-clearing area, at most {int} tiles from it")]
        public Task OutsideNear(PickleContext ctx, string name, int tiles)
        {
            return OnMain(() =>
            {
                Thing thing = Called(ctx, name);
                ctx.Assert(LiesOutside(ctx, thing), Where(thing) + ", not outside the area");
                MapComponent_GroundClearing clearing = thing.Map.GetComponent<MapComponent_GroundClearing>();
                ctx.Assert(CellRect.CenteredOn(thing.Position, tiles).Cells.Any(clearing.IsMarked),
                    Where(thing) + $", more than {tiles} tiles from the area");
            });
        }

        [When("I note where {string} lies")]
        public Task NotePlace(PickleContext ctx, string name)
        {
            return OnMain(() =>
            {
                Thing thing = Called(ctx, name);
                ctx.Require(thing.Spawned, Where(thing));
                States.GetOrCreateValue(ctx).Places[name] = thing.Position;
            });
        }

        [Then("{string} lies where I noted it")]
        public Task WhereNoted(PickleContext ctx, string name)
        {
            return OnMain(() =>
            {
                Thing thing = Called(ctx, name);
                ctx.Require(States.GetOrCreateValue(ctx).Places.TryGetValue(name, out IntVec3 place), $"the place of \"{name}\" was not noted");
                ctx.Assert(thing.Spawned && thing.Position == place, Where(thing) + $", noted at ({place.x}, {place.z})");
            });
        }

        private static bool LiesWithin(Thing thing, CellRect rect) => thing.Spawned && rect.Contains(thing.Position);

        [Then("{string} lies on the ground from \\({int}, {int}\\) to \\({int}, {int}\\)")]
        public Task OnGround(PickleContext ctx, string name, int x1, int z1, int x2, int z2)
        {
            return OnMain(() =>
            {
                Thing thing = Called(ctx, name);
                ctx.Assert(LiesWithin(thing, AreaSteps.Rect(x1, z1, x2, z2)), Where(thing));
            });
        }

        [When("the game runs until {string} lies on the ground from \\({int}, {int}\\) to \\({int}, {int}\\), for at most {int} ticks", TimeoutSeconds = StepTimeoutSeconds)]
        public Task RunUntilOnGround(PickleContext ctx, string name, int x1, int z1, int x2, int z2, int ticks)
        {
            return RunUntil(ctx, ticks, () => LiesWithin(Called(ctx, name), AreaSteps.Rect(x1, z1, x2, z2)),
                () => Seen(ctx, name));
        }

        [When("the game runs until {string} carries {string}, for at most {int} ticks", TimeoutSeconds = StepTimeoutSeconds)]
        public Task RunUntilCarries(PickleContext ctx, string pawnName, string name, int ticks)
        {
            return RunUntil(ctx, ticks, () => Colonist(ctx, pawnName).carryTracker.CarriedThing == Called(ctx, name),
                () => Seen(ctx, name));
        }

        [When("the game runs until {string} lies on the ground again, for at most {int} ticks", TimeoutSeconds = StepTimeoutSeconds)]
        public Task RunUntilPutDown(PickleContext ctx, string name, int ticks)
        {
            return RunUntil(ctx, ticks, () => Called(ctx, name).Spawned, () => Seen(ctx, name));
        }

        [Then("{string} carries nothing")]
        public Task CarriesNothing(PickleContext ctx, string pawnName)
        {
            return OnMain(() =>
            {
                Thing carried = Colonist(ctx, pawnName).carryTracker.CarriedThing;
                ctx.Assert(carried == null, $"{pawnName} carries {carried?.LabelShort}");
            });
        }
    }
}
