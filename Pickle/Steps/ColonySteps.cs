using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorks.Pickle;
using RimWorld;
using Verse;
using Verse.AI;
using static Groundskeeper.Steps.Harness;

namespace Groundskeeper.Steps
{
    /// <summary>Colonists, plants and other things on the test map. "At (x, z)" is the thing on that cell.</summary>
    [PickleSteps]
    public class ColonySteps
    {
        private const int StepTimeoutSeconds = 600;
        private const int TicksPerChunk = 60;

        /// <summary>What one scenario put on the map or noted down.</summary>
        private sealed class Noted
        {
            public readonly Dictionary<(string, IntVec3), Thing> Put = new Dictionary<(string, IntVec3), Thing>();
            public readonly Dictionary<(string, string), int> Amounts = new Dictionary<(string, string), int>();
        }

        private static readonly ConditionalWeakTable<PickleContext, Noted> States = new ConditionalWeakTable<PickleContext, Noted>();

        // ====================================================================================
        // Helpers (main thread only)
        // ====================================================================================

        internal static IntVec3 Cell(PickleContext ctx, int x, int z)
        {
            var cell = new IntVec3(x, 0, z);
            ctx.Require(cell.InBounds(RequireMap(ctx)), $"({x}, {z}) is outside the map");
            return cell;
        }

        internal static Pawn Colonist(PickleContext ctx, string name)
        {
            Pawn pawn = RequireMap(ctx).mapPawns.AllPawnsSpawned.FirstOrDefault(p => p.Name?.ToStringShort == name);
            ctx.Require(pawn != null, $"nobody called \"{name}\" is on the map");
            return pawn;
        }

        internal static T Def<T>(PickleContext ctx, string defName) where T : Def
        {
            T def = DefDatabase<T>.GetNamedSilentFail(defName);
            ctx.Require(def != null, $"there is no {typeof(T).Name} \"{defName}\"");
            return def;
        }

        private static Thing ThingAt(PickleContext ctx, ThingDef def, int x, int z)
        {
            return Cell(ctx, x, z).GetThingList(Find.CurrentMap).FirstOrDefault(t => t.def == def);
        }

        private static Plant PlantAt(PickleContext ctx, int x, int z)
        {
            Plant plant = Cell(ctx, x, z).GetPlant(Find.CurrentMap);
            ctx.Require(plant != null, $"there is no plant at ({x}, {z})");
            return plant;
        }

        internal static string Describe(Pawn pawn)
        {
            return $"{pawn.LabelShort} is at ({pawn.Position.x}, {pawn.Position.z}), job {pawn.CurJobDef?.defName ?? "none"} "
                + $"on {pawn.CurJob?.targetA.ToString() ?? "nothing"}";
        }

        /// <summary>Runs the game, checking after every tick, until <paramref name="done"/>.</summary>
        internal static async Task RunUntil(PickleContext ctx, int limit, Func<bool> done, Func<string> seen)
        {
            int target = await OnMain(() =>
            {
                RequireMap(ctx);
                return Find.TickManager.TicksGame + limit;
            });

            bool reached = false;
            while (!await OnMain(() =>
            {
                reached = done();
                for (int i = 0; i < TicksPerChunk && !reached && Find.TickManager.TicksGame < target; i++)
                {
                    TickOnce();
                    reached = done();
                }

                return reached || Find.TickManager.TicksGame >= target;
            }))
            {
                await ctx.WaitFrames(1);
            }

            string failure = reached ? null : await OnMain(seen);
            ctx.Assert(reached, $"not reached within {limit} ticks: {failure}");
            await ctx.WaitFrames(1);
        }

        // ====================================================================================
        // Colonists
        // ====================================================================================

        [Given("the pawn {string} stands at \\({int}, {int}\\)")]
        public Task StandsAt(PickleContext ctx, string name, int x, int z)
        {
            return OnMain(() =>
            {
                Pawn pawn = Colonist(ctx, name);
                pawn.Position = Cell(ctx, x, z);
                pawn.Notify_Teleported();
            });
        }

        [Then("the pawn {string} is healthy")]
        public Task IsHealthy(PickleContext ctx, string name)
        {
            return OnMain(() =>
            {
                Pawn pawn = Colonist(ctx, name);
                ctx.Assert(!pawn.Dead && !pawn.Downed && !pawn.health.HasHediffsNeedingTend(),
                    $"{name} is hurt: " + string.Join(", ", pawn.health.hediffSet.hediffs.Select(h => h.LabelCap)));
            });
        }

        [Given("{string} does only {string} work")]
        public Task DoesOnly(PickleContext ctx, string name, string workTypes)
        {
            return OnMain(() =>
            {
                Pawn pawn = Colonist(ctx, name);
                pawn.workSettings.DisableAll();
                foreach (string workType in workTypes.Split(','))
                {
                    pawn.workSettings.SetPriority(Def<WorkTypeDef>(ctx, workType.Trim()), 3);
                }

                pawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
            });
        }

        [Given("{string} is only allowed in the area from \\({int}, {int}\\) to \\({int}, {int}\\)")]
        public Task OnlyAllowedIn(PickleContext ctx, string name, int x1, int z1, int x2, int z2)
        {
            return OnMain(() =>
            {
                Pawn pawn = Colonist(ctx, name);
                ctx.Require(pawn.Map.areaManager.TryMakeNewAllowed(out Area_Allowed area), "no allowed area could be made");
                foreach (IntVec3 cell in AreaSteps.Rect(x1, z1, x2, z2))
                {
                    area[cell] = true;
                }

                pawn.playerSettings.AreaRestrictionInPawnCurrentMap = area;
            });
        }

        [Then("the activity of {string} reads {string}")]
        public Task ActivityReads(PickleContext ctx, string name, string text)
        {
            return OnMain(() =>
            {
                string report = Colonist(ctx, name).jobs.curDriver?.GetReport() ?? "";
                ctx.Assert(report.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0, $"{name}'s activity reads \"{report}\"");
            });
        }

        [When("the game runs until {string} is doing the job {string}, for at most {int} ticks", TimeoutSeconds = StepTimeoutSeconds)]
        public Task RunUntilDoing(PickleContext ctx, string name, string job, int ticks)
        {
            return RunUntil(ctx, ticks, () => Colonist(ctx, name).CurJobDef?.defName == job, () => Describe(Colonist(ctx, name)));
        }

        private static bool IsDoingOn(Pawn pawn, string job, IntVec3 cell)
        {
            return pawn.CurJobDef?.defName == job && pawn.CurJob.targetA.Cell == cell;
        }

        [When("the game runs until {string} is doing the job {string} on \\({int}, {int}\\), for at most {int} ticks", TimeoutSeconds = StepTimeoutSeconds)]
        public Task RunUntilDoingOn(PickleContext ctx, string name, string job, int x, int z, int ticks)
        {
            return RunUntil(ctx, ticks, () => IsDoingOn(Colonist(ctx, name), job, Cell(ctx, x, z)),
                () => Describe(Colonist(ctx, name)) + Diagnose(Colonist(ctx, name), Cell(ctx, x, z)));
        }

        /// <summary>
        /// TEMPORARY (FR-013 edge scenario): why the plant on the cell is not given to this colonist. Only
        /// reads; remove once the cause is known.
        /// </summary>
        private static string Diagnose(Pawn pawn, IntVec3 cell)
        {
            var text = new System.Text.StringBuilder(" || DIAG ");
            void Add(string label, Func<object> value)
            {
                try
                {
                    text.Append(label).Append('=').Append(value() ?? "null").Append("; ");
                }
                catch (Exception e)
                {
                    text.Append(label).Append(" threw ").Append((e.InnerException ?? e).Message).Append("; ");
                }
            }

            Plant plant = cell.GetPlant(pawn.Map);
            if (plant == null)
            {
                return text.Append("no plant on the cell").ToString();
            }

            MapComponent_GroundClearing clearing = pawn.Map.GetComponent<MapComponent_GroundClearing>();
            WorkGiverDef work = DefDatabase<WorkGiverDef>.GetNamedSilentFail("GK_CutPlantsInArea");
            var scanner = work?.Worker as WorkGiver_Scanner;

            // Read the list first: ShouldSkip below may rebuild it.
            Add("inList", () => clearing.Plants.Contains(plant));
            Add("listCount", () => clearing.Plants.Count);
            Add("plant", () => $"{plant.def.defName} spawned={plant.Spawned} destroyable={plant.def.destroyable} "
                + $"isTree={plant.def.plant.IsTree} category={plant.def.plant.treeCategory} loversCare={plant.def.plant.treeLoversCareIfChopped}");
            Add("marked", () => clearing.IsMarked(cell));
            Add("ticked", () => GroundskeeperMod.Settings.IsPlantTicked(plant.def.defName,
                PlantList.IsStartingPlant(plant.def.defName, plant.def.plant.treeCategory == TreeCategory.Super)));
            Add("preventCutting", () => plant.TryGetComp<CompPlantPreventCutting>()?.PreventCutting);
            Add("switches", () => $"plants={GroundskeeperMod.Settings.ClearPlants} trees={GroundskeeperMod.Settings.ClearTrees}");
            Add("wantedInArea", () => AccessTools.Method("Groundskeeper.PlantWork:IsWantedInArea").Invoke(null, new object[] { plant }));
            Add("canCut", () => AccessTools.Method("Groundskeeper.PlantWork:CanCut").Invoke(null, new object[] { pawn, plant, false }));
            Add("fogged", () => plant.Fogged());
            Add("burning", () => plant.IsBurning());
            Add("forbidden", () => plant.IsForbidden(pawn));
            Add("canReserve", () => pawn.CanReserve(plant));
            Add("reserver", () => pawn.Map.reservationManager.FirstRespectedReserver(plant, pawn)?.LabelShort);
            Add("willing", () => PlantUtility.PawnWillingToCutPlant_Job(plant, pawn));
            Add("jobFailReason", () => JobFailReason.HaveReason ? JobFailReason.Reason : "none");
            Add("canReach", () => pawn.CanReach(plant, PathEndMode.Touch, pawn.NormalMaxDanger()));
            Add("workActive", () => $"{pawn.workSettings.WorkIsActive(WorkTypeDefOf.PlantCutting)} "
                + $"giverInOrder={pawn.workSettings.WorkGiversInOrderNormal.Contains(scanner)}");
            Add("missingCapacity", () => scanner.MissingRequiredCapacity(pawn)?.defName);
            Add("shouldSkip", () => scanner.ShouldSkip(pawn));
            Add("hasJob", () => scanner.HasJobOnThing(pawn, plant));
            return text.ToString();
        }

        [Then("{string} is not doing the job {string} on \\({int}, {int}\\)")]
        public Task NotDoingOn(PickleContext ctx, string name, string job, int x, int z)
        {
            return OnMain(() =>
            {
                Pawn pawn = Colonist(ctx, name);
                ctx.Assert(!IsDoingOn(pawn, job, Cell(ctx, x, z)), Describe(pawn));
            });
        }

        /// <summary>At the plant, with work on it begun.</summary>
        [When("the game runs until {string} is cutting, for at most {int} ticks", TimeoutSeconds = StepTimeoutSeconds)]
        public Task RunUntilCutting(PickleContext ctx, string name, int ticks)
        {
            FieldInfo workDone = AccessTools.Field(typeof(JobDriver_PlantWork), "workDone");
            ctx.Require(workDone != null, "the game's plant work job has no work count");
            return RunUntil(ctx, ticks,
                () => Colonist(ctx, name).jobs.curDriver is JobDriver_PlantWork driver && (float)workDone.GetValue(driver) > 0f,
                () => Describe(Colonist(ctx, name)));
        }

        [Then("{string} is not doing the job {string}")]
        public Task NotDoing(PickleContext ctx, string name, string job)
        {
            return OnMain(() =>
            {
                Pawn pawn = Colonist(ctx, name);
                ctx.Assert(pawn.CurJobDef?.defName != job, Describe(pawn));
            });
        }

        [Given("{string} holds a reservation on the thing at \\({int}, {int}\\)")]
        public Task HoldsReservation(PickleContext ctx, string name, int x, int z)
        {
            return OnMain(() =>
            {
                Pawn pawn = Colonist(ctx, name);
                Thing thing = Cell(ctx, x, z).GetThingList(pawn.Map).FirstOrDefault(t => !(t is Pawn));
                ctx.Require(thing != null, $"there is nothing at ({x}, {z})");

                // A drafted colonist's waiting job doesn't end by itself, so the reservation stays.
                pawn.drafter.Drafted = true;
                ctx.Require(pawn.CurJob != null, $"{name} has no job when drafted");
                ctx.Require(pawn.Map.reservationManager.Reserve(pawn, pawn.CurJob, thing), $"{name} could not reserve {thing.LabelShort}");
            });
        }

        private static bool Offered(PickleContext ctx, string workName, string name, int x, int z)
        {
            WorkGiverDef work = Def<WorkGiverDef>(ctx, workName);
            var scanner = work.Worker as WorkGiver_Scanner;
            ctx.Require(scanner != null, $"{workName} does not scan for work");
            Pawn pawn = Colonist(ctx, name);
            IntVec3 cell = Cell(ctx, x, z);
            return (work.scanThings && cell.GetThingList(pawn.Map).ToList().Any(t => scanner.HasJobOnThing(pawn, t)))
                || (work.scanCells && scanner.HasJobOnCell(pawn, cell));
        }

        [Then("the work {string} is offered to {string} at \\({int}, {int}\\)")]
        public Task WorkOffered(PickleContext ctx, string work, string name, int x, int z)
        {
            return OnMain(() => ctx.Assert(Offered(ctx, work, name, x, z), $"{work} is not offered to {name} at ({x}, {z})"));
        }

        [Then("the work {string} is not offered to {string} at \\({int}, {int}\\)")]
        public Task WorkNotOffered(PickleContext ctx, string work, string name, int x, int z)
        {
            return OnMain(() => ctx.Assert(!Offered(ctx, work, name, x, z), $"{work} is offered to {name} at ({x}, {z})"));
        }

        [Given("the colony's ideoligion forbids cutting trees")]
        public Task ForbidTreeCutting(PickleContext ctx)
        {
            return OnMain(() =>
            {
                Ideo ideo = Faction.OfPlayer.ideos?.PrimaryIdeo;
                ctx.Require(ideo != null, "the colony has no ideoligion");
                ideo.AddPrecept(PreceptMaker.MakePrecept(Def<PreceptDef>(ctx, "TreeCutting_Prohibited")), true);
            });
        }

        [Given("a colony mechanoid {string} of kind {string} under the control of {string} stands at \\({int}, {int}\\)")]
        public Task ColonyMechanoid(PickleContext ctx, string mechName, string kind, string overseerName, int x, int z)
        {
            return OnMain(() =>
            {
                Pawn overseer = Colonist(ctx, overseerName);
                BodyPartRecord brain = overseer.health.hediffSet.GetBrain();
                overseer.health.AddHediff(Def<HediffDef>(ctx, "MechlinkImplant"), brain);

                Pawn mech = PawnGenerator.GeneratePawn(Def<PawnKindDef>(ctx, kind), Faction.OfPlayer);
                mech.Name = new NameSingle(mechName);
                GenSpawn.Spawn(mech, Cell(ctx, x, z), overseer.Map, WipeMode.Vanish);
                overseer.relations.AddDirectRelation(PawnRelationDefOf.Overseer, mech);
                mech.GetComp<CompCanBeDormant>()?.WakeUp();
                if (mech.needs?.energy != null)
                {
                    mech.needs.energy.CurLevelPercentage = 1f;
                }

                ctx.Require(mech.GetOverseer() == overseer, $"{overseerName} does not control {mechName}");
            });
        }

        // ====================================================================================
        // Plants and things
        // ====================================================================================

        private static Task Grow(PickleContext ctx, string defName, int x, int z, float growth)
        {
            return OnMain(() =>
            {
                ThingDef def = Def<ThingDef>(ctx, defName);
                var plant = (Plant)ThingMaker.MakeThing(def);
                plant.Growth = growth;
                IntVec3 cell = Cell(ctx, x, z);
                GenSpawn.Spawn(plant, cell, Find.CurrentMap, WipeMode.Vanish);
                States.GetOrCreateValue(ctx).Put[(defName, cell)] = plant;
            });
        }

        [Given("a {string} grows at \\({int}, {int}\\)")]
        public Task Grows(PickleContext ctx, string defName, int x, int z) => Grow(ctx, defName, x, z, 1f);

        [Given("a {string} has just come up at \\({int}, {int}\\)")]
        public Task ComesUp(PickleContext ctx, string defName, int x, int z) => Grow(ctx, defName, x, z, 0.05f);

        [Then("there is a {string} at \\({int}, {int}\\)")]
        public Task ThereIs(PickleContext ctx, string defName, int x, int z)
        {
            return OnMain(() => ctx.Assert(ThingAt(ctx, Def<ThingDef>(ctx, defName), x, z) != null, $"there is no {defName} at ({x}, {z})"));
        }

        [Then("there is no {string} at \\({int}, {int}\\)")]
        public Task ThereIsNo(PickleContext ctx, string defName, int x, int z)
        {
            return OnMain(() => ctx.Assert(ThingAt(ctx, Def<ThingDef>(ctx, defName), x, z) == null, $"there is a {defName} at ({x}, {z})"));
        }

        [Then("the {string} at \\({int}, {int}\\) is unharmed")]
        public Task Unharmed(PickleContext ctx, string defName, int x, int z)
        {
            return OnMain(() =>
            {
                ctx.Require(States.GetOrCreateValue(ctx).Put.TryGetValue((defName, Cell(ctx, x, z)), out Thing thing),
                    $"no step put a {defName} at ({x}, {z})");
                ctx.Assert(thing.Spawned && thing.Position == Cell(ctx, x, z), $"the {defName} at ({x}, {z}) is gone");
                ctx.Assert(thing.HitPoints == thing.MaxHitPoints, $"the {defName} at ({x}, {z}) has {thing.HitPoints} of {thing.MaxHitPoints} hit points");
            });
        }

        [When("the game runs until there is no {string} at \\({int}, {int}\\), for at most {int} ticks", TimeoutSeconds = StepTimeoutSeconds)]
        public Task RunUntilGone(PickleContext ctx, string defName, int x, int z, int ticks)
        {
            return RunUntil(ctx, ticks, () => ThingAt(ctx, Def<ThingDef>(ctx, defName), x, z) == null,
                () => $"the {defName} is still at ({x}, {z}); "
                    + string.Join("; ", Find.CurrentMap.mapPawns.AllPawnsSpawned.Select(Describe)));
        }

        [Given("the plant at \\({int}, {int}\\) is ordered cut by hand")]
        public Task OrderedCut(PickleContext ctx, int x, int z)
        {
            return OnMain(() =>
            {
                Plant plant = PlantAt(ctx, x, z);

                // The Orders tab's own Cut plants button. A fresh Designator_PlantsCut is the one on a
                // selected plant, which refuses a grown tree.
                Designator_PlantsCut order = DefDatabase<DesignationCategoryDef>.AllDefs
                    .SelectMany(c => c.AllResolvedDesignators)
                    .OfType<Designator_PlantsCut>()
                    .FirstOrDefault();
                ctx.Require(order != null, "no tab has the Cut plants button");
                ctx.Require(order.CanDesignateThing(plant).Accepted, "the plant can't be ordered cut");
                order.DesignateThing(plant);
            });
        }

        [Then("no plant on the map is marked for cutting")]
        public Task NothingMarkedForCutting(PickleContext ctx)
        {
            return OnMain(() =>
            {
                List<Designation> marks = RequireMap(ctx).designationManager.AllDesignations
                    .Where(d => d.def == DesignationDefOf.CutPlant || d.def == DesignationDefOf.HarvestPlant)
                    .ToList();
                ctx.Assert(marks.Count == 0, $"{marks.Count} plant(s) are marked, such as {marks.FirstOrDefault()?.target}");
            });
        }

        [Given("a sown {string} grows at \\({int}, {int}\\)")]
        public async Task SownGrows(PickleContext ctx, string defName, int x, int z)
        {
            await Grow(ctx, defName, x, z, 1f);
            await OnMain(() => { PlantAt(ctx, x, z).sown = true; });
        }

        [Given("a {string} is planted in a plant pot at \\({int}, {int}\\)")]
        public async Task PlantedInPot(PickleContext ctx, string defName, int x, int z)
        {
            await OnMain(() =>
            {
                ThingDef potDef = Def<ThingDef>(ctx, "PlantPot");
                Thing pot = ThingMaker.MakeThing(potDef, potDef.MadeFromStuff ? ThingDefOf.Steel : null);
                pot.SetFaction(Faction.OfPlayer);
                GenSpawn.Spawn(pot, Cell(ctx, x, z), Find.CurrentMap, WipeMode.Vanish);
            });
            await SownGrows(ctx, defName, x, z);
        }

        [Given("a growing zone covers \\({int}, {int}\\) to \\({int}, {int}\\)")]
        public Task GrowingZone(PickleContext ctx, int x1, int z1, int x2, int z2)
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                var zone = new Zone_Growing(map.zoneManager);
                map.zoneManager.RegisterZone(zone);
                foreach (IntVec3 cell in AreaSteps.Rect(x1, z1, x2, z2))
                {
                    zone.AddCell(cell);
                }
            });
        }

        [When("the growing zones are removed")]
        public Task RemoveGrowingZones(PickleContext ctx)
        {
            return OnMain(() =>
            {
                List<Zone_Growing> zones = RequireMap(ctx).zoneManager.AllZones.OfType<Zone_Growing>().ToList();
                ctx.Require(zones.Count > 0, "there is no growing zone");
                zones.ForEach(z => z.Delete());
            });
        }

        /// <summary>Presses the plant's own Prevent Cutting button.</summary>
        [Given("Prevent Cutting is switched on for the plant at \\({int}, {int}\\)")]
        public Task PreventCutting(PickleContext ctx, int x, int z)
        {
            return OnMain(() =>
            {
                CompPlantPreventCutting comp = PlantAt(ctx, x, z).TryGetComp<CompPlantPreventCutting>();
                ctx.Require(comp != null, $"the plant at ({x}, {z}) has no Prevent Cutting");
                if (!comp.PreventCutting)
                {
                    Command_Toggle button = comp.CompGetGizmosExtra().OfType<Command_Toggle>().FirstOrDefault();
                    ctx.Require(button != null, "the plant shows no Prevent Cutting button");
                    button.toggleAction();
                }

                ctx.Require(comp.PreventCutting, "Prevent Cutting did not switch on");
            });
        }

        /// <summary>Presses the plant's own Prevent Cutting button, which must be on beforehand.</summary>
        [Given("Prevent Cutting is switched off for the plant at \\({int}, {int}\\)")]
        public Task AllowCutting(PickleContext ctx, int x, int z)
        {
            return OnMain(() =>
            {
                CompPlantPreventCutting comp = PlantAt(ctx, x, z).TryGetComp<CompPlantPreventCutting>();
                ctx.Require(comp != null, $"the plant at ({x}, {z}) has no Prevent Cutting");
                ctx.Require(comp.PreventCutting, "Prevent Cutting was already off");
                Command_Toggle button = comp.CompGetGizmosExtra().OfType<Command_Toggle>().FirstOrDefault();
                ctx.Require(button != null, "the plant shows no Prevent Cutting button");
                button.toggleAction();
                ctx.Require(!comp.PreventCutting, "Prevent Cutting did not switch off");
            });
        }

        [Given("the tree at \\({int}, {int}\\) is marked for extraction")]
        public Task MarkedForExtraction(PickleContext ctx, int x, int z)
        {
            return OnMain(() =>
            {
                Plant tree = PlantAt(ctx, x, z);
                var order = new Designator_ExtractTree();
                ctx.Require(order.CanDesignateThing(tree).Accepted, "the tree can't be marked for extraction");
                order.DesignateThing(tree);
            });
        }

        [Given("walls close in the cell \\({int}, {int}\\)")]
        public Task WallsAround(PickleContext ctx, int x, int z)
        {
            return OnMain(() =>
            {
                IntVec3 middle = Cell(ctx, x, z);
                foreach (IntVec3 offset in GenAdj.AdjacentCells)
                {
                    Thing wall = ThingMaker.MakeThing(ThingDefOf.Wall, ThingDefOf.Steel);
                    wall.SetFaction(Faction.OfPlayer);
                    GenSpawn.Spawn(wall, middle + offset, Find.CurrentMap, WipeMode.Vanish);
                }
            });
        }

        [Then("there is no fire on the map")]
        public Task NoFire(PickleContext ctx)
        {
            return OnMain(() =>
            {
                int fires = RequireMap(ctx).listerThings.ThingsOfDef(ThingDefOf.Fire).Count;
                ctx.Assert(fires == 0, $"{fires} fire(s) are burning");
            });
        }

        // ====================================================================================
        // Amounts
        // ====================================================================================

        [When("I note how much {string} is on the map as {string}")]
        public Task NoteAmount(PickleContext ctx, string defName, string note)
        {
            return OnMain(() =>
            {
                ThingDef def = Def<ThingDef>(ctx, defName);
                States.GetOrCreateValue(ctx).Amounts[(defName, note)] =
                    RequireMap(ctx).listerThings.ThingsOfDef(def).Sum(t => t.stackCount);
            });
        }

        [Then("the {string} gained from {string} to {string} and from {string} to {string} differ by at most {int}")]
        public Task GainsDiffer(PickleContext ctx, string defName, string from1, string to1, string from2, string to2, int most)
        {
            return OnMain(() =>
            {
                Noted noted = States.GetOrCreateValue(ctx);
                int Amount(string note)
                {
                    ctx.Require(noted.Amounts.TryGetValue((defName, note), out int amount), $"no amount of {defName} was noted as \"{note}\"");
                    return amount;
                }

                int first = Amount(to1) - Amount(from1);
                int second = Amount(to2) - Amount(from2);
                ctx.Assert(first > 0 && Math.Abs(first - second) <= most, $"gained {first} and then {second} {defName}");
            });
        }
    }
}
