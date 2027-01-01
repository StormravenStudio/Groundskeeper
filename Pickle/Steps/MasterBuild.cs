using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HarmonyLib;
using RimWorks.Pickle;
using RimWorld;
using RimWorld.Planet;
using Verse;
using static Groundskeeper.Steps.Harness;

namespace Groundskeeper.Steps
{
    /// <summary>
    /// Builds the master test map from <see cref="MasterMap"/>, and the checks shared by the build, the
    /// trial load and every scenario's load. The same approach as the studio's other mods: the game's
    /// quick test path with a fixed seed, run directly on the main thread (not as a long event, which
    /// would never start with Pickle's fast mode). Nothing of Groundskeeper's behavior is used here.
    /// </summary>
    internal static class MasterBuild
    {
        private const double MenuTimeoutSeconds = 120;
        private const double GenerationTimeoutSeconds = 270;
        private const double ControlTimeoutSeconds = 30;
        private const int PawnTries = 1000;
        private const string TreeCuttingIssue = "TreeCutting";

        private static volatile string generationError;
        private static bool spawnersOff;

        private static CellRect AreaRect => CellRect.FromLimits(
            new IntVec3(MasterMap.AreaMinX, 0, MasterMap.AreaMinZ), new IntVec3(MasterMap.AreaMaxX, 0, MasterMap.AreaMaxZ));

        public static async Task BuildMap(PickleContext ctx)
        {
            if (await OnMain(() => Current.ProgramState != ProgramState.Entry || Current.Game != null))
            {
                await OnMain(() => GenScene.GoToMainMenu());
            }

            bool atMenu = await PollUntil(ctx, () =>
                Current.ProgramState == ProgramState.Entry && Current.Game == null && !LongEventHandler.AnyEventNowOrWaiting,
                MenuTimeoutSeconds);
            ctx.Require(atMenu, "building the master: the game did not get back to the main menu in time: " + await OnMain(DescribeGameState));

            generationError = null;
            await OnMain(SetUpTestGame);

            bool playing = await PollUntil(ctx, () =>
                generationError != null
                || (Current.ProgramState == ProgramState.Playing && Find.CurrentMap != null && !LongEventHandler.AnyEventNowOrWaiting),
                GenerationTimeoutSeconds, framesBetween: 10);
            ctx.Require(generationError == null, "building the master: setting up the test game failed: " + generationError);
            ctx.Require(playing, "building the master: the test game did not start in time: " + await OnMain(DescribeGameState));

            await ctx.WaitFrames(10);
            await OnMain(() =>
            {
                ctx.Require(Find.World.info.seedString == MasterMap.WorldSeedString,
                    $"building the master: the world has seed \"{Find.World.info.seedString}\", not \"{MasterMap.WorldSeedString}\"");
            });
            await QuietWhenInControl(ctx);

            // Let the drop pods land first, so nothing arrives after the map has been shaped.
            await RunUntilColonistsLanded(ctx);

            await OnMain(() => ShapeTheMap(ctx));
            await ctx.WaitFrames(5);
            await QuietWhenInControl(ctx);
            await OnMain(() =>
            {
                List<string> problems = CheckMap(Find.CurrentMap);
                ctx.Require(problems.Count == 0, "building the master: the built map does not match the definition:\n" + string.Join("\n", problems.Take(40)));
            });
        }

        /// <summary>All in one frame, so the game never sees a colony without colonists.</summary>
        private static void ShapeTheMap(PickleContext ctx)
        {
            Map map = Find.CurrentMap;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned.ToList())
            {
                p.Destroy(DestroyMode.Vanish);
            }

            // First, so that nothing built or cleared below grows the home area.
            Find.PlaySettings.autoHomeArea = false;

            // Twice: removing the first lot can leave filth or dropped contents behind.
            Clear(map, AreaRect);
            Clear(map, AreaRect);

            foreach (Zone zone in map.zoneManager.AllZones.ToList())
            {
                zone.Delete();
            }

            foreach (Designation designation in map.designationManager.AllDesignations.ToList())
            {
                map.designationManager.RemoveDesignation(designation);
            }

            Area home = map.areaManager.Home;
            foreach (IntVec3 cell in home.ActiveCells.ToList())
            {
                home[cell] = false;
            }

            // Forward to the next morning; the clock never runs backwards.
            int hours = (MasterMap.StartHour - GenLocalDate.HourOfDay(map) + GenDate.HoursPerDay) % GenDate.HoursPerDay;
            Find.TickManager.DebugSetTicksGame(Find.TickManager.TicksGame + hours * GenDate.TicksPerHour);

            RemoveTreeRules();

            foreach (TestPawn wanted in MasterMap.Pawns)
            {
                Pawn pawn = Generate(ctx, wanted);
                GenSpawn.Spawn(pawn, new IntVec3(wanted.X, 0, wanted.Z), map, WipeMode.Vanish);
                Prepare(pawn);
            }

            StripGear(map);
            Find.ResearchManager.ResetAllProgress();
            map.regionAndRoomUpdater.TryRebuildDirtyRegionsAndRooms();
        }

        /// <summary>No traits, Plants at its top, work in every hour and every work type off.</summary>
        private static void Prepare(Pawn pawn)
        {
            foreach (Trait trait in pawn.story.traits.allTraits.ToList())
            {
                pawn.story.traits.RemoveTrait(trait);
            }

            pawn.skills.GetSkill(SkillDefOf.Plants).Level = MasterMap.PlantsSkill;

            if (ModsConfig.IdeologyActive && pawn.ideo != null && Faction.OfPlayer.ideos?.PrimaryIdeo != null)
            {
                pawn.ideo.SetIdeo(Faction.OfPlayer.ideos.PrimaryIdeo);
            }

            for (int hour = 0; hour < GenDate.HoursPerDay; hour++)
            {
                pawn.timetable.SetAssignment(hour, TimeAssignmentDefOf.Work);
            }

            pawn.workSettings.EnableAndInitialize();
            pawn.workSettings.DisableAll();
        }

        private static IEnumerable<Precept> TreeRules()
        {
            Ideo ideo = ModsConfig.IdeologyActive ? Faction.OfPlayer.ideos?.PrimaryIdeo : null;
            return ideo == null
                ? Enumerable.Empty<Precept>()
                : ideo.PreceptsListForReading.Where(p => p.def.issue?.defName == TreeCuttingIssue);
        }

        private static void RemoveTreeRules()
        {
            foreach (Precept precept in TreeRules().ToList())
            {
                Faction.OfPlayer.ideos.PrimaryIdeo.RemovePrecept(precept);
            }
        }

        /// <summary>
        /// Some mods give a weapon a second biocoding comp. Both comps read the same node of a save,
        /// so the game logs "the same load ID twice" when such a weapon is loaded, and no test save
        /// holding one loads cleanly. World pawns lose all their gear (no test looks at it); anywhere
        /// else only the doubly biocodable items go.
        /// </summary>
        private static void StripGear(Map map)
        {
            foreach (Pawn pawn in Find.WorldPawns.AllPawnsAliveOrDead.ToList())
            {
                pawn.equipment?.DestroyAllEquipment();
                pawn.apparel?.DestroyAll();
                pawn.inventory?.innerContainer.ClearAndDestroyContents();
            }

            var things = new List<Thing>(map.listerThings.AllThings);
            foreach (Pawn pawn in map.mapPawns.AllPawns)
            {
                things.AddRange(pawn.equipment?.AllEquipmentListForReading ?? new List<ThingWithComps>());
                things.AddRange(pawn.apparel?.WornApparel.Cast<Thing>() ?? Enumerable.Empty<Thing>());
                things.AddRange(pawn.inventory?.innerContainer.ToList() ?? new List<Thing>());
            }

            foreach (Thing thing in things)
            {
                if (!thing.Destroyed && thing is ThingWithComps withComps && withComps.AllComps.OfType<CompBiocodable>().Count() > 1)
                {
                    thing.Destroy(DestroyMode.Vanish);
                }
            }
        }

        /// <summary>A colonist of the definition: no health condition and nothing they can't do.</summary>
        private static Pawn Generate(PickleContext ctx, TestPawn wanted)
        {
            for (int i = 0; i < PawnTries; i++)
            {
                var request = new PawnGenerationRequest(PawnKindDefOf.Colonist, Faction.OfPlayer,
                    forceGenerateNewPawn: true,
                    canGeneratePawnRelations: false,
                    mustBeCapableOfViolence: true,
                    fixedBiologicalAge: MasterMap.ColonistAge,
                    fixedChronologicalAge: MasterMap.ColonistAge,
                    fixedGender: wanted.Female ? Gender.Female : Gender.Male,
                    developmentalStages: DevelopmentalStage.Adult,
                    forcedXenotype: ModsConfig.BiotechActive ? XenotypeDefOf.Baseliner : null);
                Pawn pawn = PawnGenerator.GeneratePawn(request);
                if (pawn.health.hediffSet.hediffs.Count == 0 && IsHealthyAndAble(pawn))
                {
                    pawn.Name = new NameTriple(wanted.Name, wanted.Name, wanted.LastName);
                    return pawn;
                }

                Find.WorldPawns.PassToWorld(pawn, PawnDiscardDecideMode.Discard);
            }

            ctx.Require(false, $"building the master: no suitable pawn for {wanted.Name} in {PawnTries} tries");
            return null;
        }

        private static bool IsHealthyAndAble(Pawn pawn)
        {
            return !pawn.health.Downed
                && !pawn.health.hediffSet.hediffs.Any(h => h.def.isBad)
                && pawn.skills.skills.All(s => !s.TotallyDisabled)
                && !DefDatabase<WorkTypeDef>.AllDefsListForReading.Any(pawn.WorkTypeIsDisabled);
        }

        private static async Task RunUntilColonistsLanded(PickleContext ctx)
        {
            const int MaxTicks = 5000;
            const int StableTicks = 250;
            int ran = 0;
            int lastCount = -1;
            int stableFor = 0;
            while (!await OnMain(() =>
            {
                Map map = Find.CurrentMap;
                for (int i = 0; i < 60 && ran < MaxTicks; i++)
                {
                    int count = map.mapPawns.FreeColonistsSpawnedCount;
                    bool arriving = map.listerThings.AllThings.Any(IsArrivalVehicle);
                    stableFor = count > 0 && !arriving && count == lastCount ? stableFor + 1 : 0;
                    if (stableFor >= StableTicks)
                    {
                        return true;
                    }

                    lastCount = count;
                    Find.TickManager.DoSingleTick();
                    ran++;
                }

                return ran >= MaxTicks;
            }))
            {
                await ctx.WaitFrames(1);
            }
        }

        private static bool IsArrivalVehicle(Thing t)
        {
            string cls = t.def.thingClass?.Name ?? string.Empty;
            return t is Skyfaller || cls.Contains("DropPod") || cls.Contains("ActiveTransporter");
        }

        private static void SetUpTestGame()
        {
            try
            {
                Rand.PushState(MasterMap.WorldSeed);
                try
                {
                    SetupForQuickTestPlayWithSeed(MasterMap.WorldSeedString);
                    Find.GameInitData.mapSize = MasterMap.MapSize;
                    Find.GameInitData.startingSeason = Season.Summer;
                    PlanetTile tile = FindTestTile();
                    if (tile.Valid)
                    {
                        Find.GameInitData.startingTile = tile;
                    }
                }
                finally
                {
                    Rand.PopState();
                }

                PageUtility.InitGameStart();
            }
            catch (Exception ex)
            {
                generationError = ex.ToString();
                Log.Error($"{LogPrefix}setting up the test game failed: {ex}");
            }
        }

        /// <summary>RimWorld 1.7's Root_Play.SetupForQuickTestPlay with a fixed world seed.</summary>
        private static void SetupForQuickTestPlayWithSeed(string seedString)
        {
            Current.ProgramState = ProgramState.Entry;
            Game.ClearCaches();
            Current.Game = new Game();
            Current.Game.InitData = new GameInitData();
            Current.Game.Scenario = ScenarioDefOf.Crashlanded.scenario;
            Find.Scenario.PreConfigure();
            Current.Game.storyteller = new Storyteller(StorytellerDefOf.Cassandra, DifficultyDefOf.Rough);
            Current.Game.World = WorldGenerator.GenerateWorld(0.3f, seedString,
                (OverallRainfall)3, (OverallTemperature)3, (OverallPopulation)3, (LandmarkDensity)3, null, 0f);
            Find.GameInitData.ChooseRandomStartingTile();
            Find.GameInitData.mapSize = 250;
            Find.Scenario.PostIdeoChosen();
        }

        private static PlanetTile FindTestTile()
        {
            WorldGrid grid = Find.WorldGrid;
            PlanetLayer surface = grid.Surface;
            for (int i = 0; i < surface.TilesCount; i++)
            {
                PlanetTile tile = new PlanetTile(i, surface);
                Tile info = grid[tile];
                if (info.PrimaryBiome == BiomeDefOf.TemperateForest
                    && info.hilliness == Hilliness.Flat
                    && TileFinder.IsValidTileForNewSettlement(tile))
                {
                    return tile;
                }
            }

            return PlanetTile.Invalid;
        }

        /// <summary>Clears a rectangle to bare, unroofed, unfogged soil without snow or sand.</summary>
        private static void Clear(Map map, CellRect rect)
        {
            foreach (IntVec3 c in rect)
            {
                foreach (Thing t in c.GetThingList(map).ToList())
                {
                    if (t.Destroyed || !t.Spawned)
                    {
                        continue;
                    }

                    if (t.def.destroyable)
                    {
                        t.Destroy(DestroyMode.Vanish);
                    }
                    else
                    {
                        t.DeSpawn(DestroyMode.Vanish);
                    }
                }

                map.terrainGrid.SetTerrain(c, TerrainDefOf.Soil);
                map.roofGrid.SetRoof(c, null);
                map.fogGrid.Unfog(c);
                map.snowGrid.SetDepth(c, 0f);
                map.sandGrid?.SetDepth(c, 0f);
            }
        }

        /// <summary>
        /// Waits until the player has control, then pauses, stops incidents, wildlife and weather, and
        /// closes dialogs. After a load the screen fades in, and until it has, the game silently ignores
        /// a pause request. The fade is queued as a long event of its own and doesn't count as fading
        /// while that event waits, so both have to be over.
        /// </summary>
        public static async Task QuietWhenInControl(PickleContext ctx)
        {
            bool quieted = await PollUntil(ctx, () =>
            {
                if (LongEventHandler.AnyEventNowOrWaiting || Current.ProgramState != ProgramState.Playing
                    || Find.CurrentMap == null || !Current.Game.PlayerHasControl)
                {
                    return false;
                }

                // In the same main-thread callback, so nothing can take control away in between.
                QuietTheGame();
                return true;
            }, ControlTimeoutSeconds, framesBetween: 2);
            if (!quieted)
            {
                ctx.Require(false, $"the game could not be paused: the player did not get control within {ControlTimeoutSeconds} seconds: "
                    + await OnMain(DescribeGameState));
            }
        }

        private static void QuietTheGame()
        {
            TurnOffSpawners();
            Find.TickManager.CurTimeSpeed = TimeSpeed.Paused;
            Find.Storyteller.storytellerComps.Clear();
            Find.Storyteller.incidentQueue.Clear();
            foreach (Map map in Find.Maps)
            {
                map.weatherManager.curWeather = WeatherDefOf.Clear;
                map.weatherManager.lastWeather = WeatherDefOf.Clear;
            }

            CloseDialogs();
        }

        /// <summary>
        /// The test area must hold only what the scenarios put there, but tests run thousands of
        /// ticks: switch off the game's wild plant and animal spawners and its weather changes for the
        /// test session. Rain would wash filth away.
        /// </summary>
        private static void TurnOffSpawners()
        {
            if (spawnersOff)
            {
                return;
            }

            var plants = AccessTools.Method(typeof(WildPlantSpawner), "WildPlantSpawnerTick");
            var animals = AccessTools.Method(typeof(WildAnimalSpawner), "WildAnimalSpawnerTick");
            var weather = AccessTools.Method(typeof(WeatherDecider), "WeatherDeciderTick");
            if (plants == null || animals == null || weather == null)
            {
                throw new InvalidOperationException("the game's wild plant or animal spawner or its weather decider was not found");
            }

            var harmony = new Harmony("groundskeeper.pickle-steps.quiet");
            var skip = new HarmonyMethod(typeof(MasterBuild), nameof(Skip));
            harmony.Patch(plants, prefix: skip);
            harmony.Patch(animals, prefix: skip);
            harmony.Patch(weather, prefix: skip);
            spawnersOff = true;
        }

        private static bool Skip() => false;

        /// <summary>Everything the definition promises about the map. Empty means it matches.</summary>
        public static List<string> CheckMap(Map map)
        {
            var problems = new List<string>();
            if (map == null)
            {
                problems.Add("there is no current map");
                return problems;
            }

            if (map.Size.x != MasterMap.MapSize || map.Size.z != MasterMap.MapSize)
            {
                problems.Add($"the map is {map.Size.x} by {map.Size.z}");
                return problems;
            }

            if (!Find.TickManager.Paused)
            {
                problems.Add("the game is not paused");
            }

            CheckPawns(map, problems);
            CheckArea(map, problems);

            if (Find.PlaySettings.autoHomeArea)
            {
                problems.Add("the home area grows by itself");
            }

            if (map.areaManager.Home.TrueCount > 0)
            {
                problems.Add($"the home area has {map.areaManager.Home.TrueCount} cells");
            }

            if (map.zoneManager.AllZones.Count > 0)
            {
                problems.Add("there are zones");
            }

            if (map.designationManager.AllDesignations.Any())
            {
                problems.Add("there are designations");
            }

            if (map.weatherManager.curWeather != WeatherDefOf.Clear)
            {
                problems.Add($"the weather is {map.weatherManager.curWeather.defName}");
            }

            int hour = GenLocalDate.HourOfDay(map);
            if (hour != MasterMap.StartHour)
            {
                problems.Add($"the hour is {hour}, not {MasterMap.StartHour}");
            }

            if (TreeRules().Any())
            {
                problems.Add("the colony's ideoligion has a rule on cutting trees");
            }

            List<string> researched = DefDatabase<ResearchProjectDef>.AllDefsListForReading
                .Where(r => Find.ResearchManager.GetProgress(r) > 0f)
                .Select(r => r.defName)
                .ToList();
            if (researched.Count > 0)
            {
                problems.Add("research has been done: " + string.Join(", ", researched));
            }

            return problems;
        }

        private static void CheckPawns(Map map, List<string> problems)
        {
            IReadOnlyList<Pawn> spawned = map.mapPawns.AllPawnsSpawned;
            foreach (TestPawn expected in MasterMap.Pawns)
            {
                Pawn p = spawned.FirstOrDefault(c => c.Name?.ToStringShort == expected.Name);
                if (p == null || p.Position != new IntVec3(expected.X, 0, expected.Z))
                {
                    problems.Add($"{expected.Name} is not at ({expected.X}, {expected.Z})");
                    continue;
                }

                if (p.Faction != Faction.OfPlayer || !p.IsFreeColonist || p.Drafted)
                {
                    problems.Add($"{expected.Name} is not an undrafted colonist");
                }

                if (!IsHealthyAndAble(p))
                {
                    problems.Add($"{expected.Name} is not healthy and able to do everything");
                }

                if (p.story.traits.allTraits.Count > 0)
                {
                    problems.Add($"{expected.Name} has traits");
                }

                if (p.skills.GetSkill(SkillDefOf.Plants).Level != MasterMap.PlantsSkill)
                {
                    problems.Add($"{expected.Name} has the wrong Plants skill");
                }

                if (Enumerable.Range(0, GenDate.HoursPerDay).Any(h => p.timetable.GetAssignment(h) != TimeAssignmentDefOf.Work))
                {
                    problems.Add($"{expected.Name} does not have work in every hour");
                }

                if (DefDatabase<WorkTypeDef>.AllDefsListForReading.Any(w => p.workSettings.GetPriority(w) != 0))
                {
                    problems.Add($"{expected.Name} has work types on");
                }
            }

            if (spawned.Count != MasterMap.Pawns.Length)
            {
                problems.Add($"{spawned.Count} pawns on the map, not {MasterMap.Pawns.Length}");
            }
        }

        private static void CheckArea(Map map, List<string> problems)
        {
            var wrong = new List<string>();
            foreach (IntVec3 c in AreaRect)
            {
                // Motes are passing effects, such as a chat bubble over a colonist, not things on the
                // map. Filth comes from pawns walking about.
                Thing extra = c.GetThingList(map).FirstOrDefault(t => !(t is Pawn) && !(t is Mote) && !(t is Filth));
                if (extra != null)
                {
                    wrong.Add($"{c}: {extra.def.defName}");
                }

                if (c.GetTerrain(map) != TerrainDefOf.Soil || c.Roofed(map) || c.Fogged(map))
                {
                    wrong.Add($"{c}: wrong terrain, roof or fog");
                }
            }

            if (wrong.Count > 0)
            {
                problems.Add($"{wrong.Count} problem(s) in the test area: " + string.Join("; ", wrong.Take(10)));
            }
        }

        /// <summary>Closes dialogs that block play, leaving the test runner's own windows alone.</summary>
        public static void CloseDialogs()
        {
            foreach (Window w in Find.WindowStack.Windows.ToList())
            {
                if (!(w.GetType().Namespace ?? string.Empty).StartsWith("RimWorks", StringComparison.Ordinal)
                    && (w.layer == WindowLayer.Dialog || w is Dialog_NodeTree || w is Dialog_MessageBox))
                {
                    Find.WindowStack.TryRemove(w, false);
                }
            }
        }

        public static string DescribeGameState()
        {
            return $"program state {Current.ProgramState}, game {(Current.Game == null ? "none" : "exists")}, "
                + $"long event running or waiting {LongEventHandler.AnyEventNowOrWaiting}, screen fading {ScreenFader.IsFading()}";
        }
    }
}
