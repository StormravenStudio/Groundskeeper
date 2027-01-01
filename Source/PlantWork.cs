using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace Groundskeeper
{
    [DefOf]
    public static class GroundskeeperDefOf
    {
        public static JobDef GK_CutInArea;
        public static JobDef GK_ClearSnowInArea;
        public static JobDef GK_CleanInArea;

        static GroundskeeperDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(GroundskeeperDefOf));
        }
    }

    /// <summary>Looks up what <see cref="Rules"/> needs to know about a plant.</summary>
    internal static class PlantWork
    {
        /// <summary>Is the plant in the area and to be cut? Nothing about a particular colonist.</summary>
        public static bool IsWantedInArea(Plant plant)
        {
            Map map = plant.Map;
            if (!map.GetComponent<MapComponent_GroundClearing>().IsMarked(plant.Position))
            {
                return false;
            }

            GroundskeeperSettings settings = GroundskeeperMod.Settings;
            ThingDef def = plant.def;
            bool startingValue = PlantList.IsStartingPlant(def.defName, def.plant.treeCategory == TreeCategory.Super);
            bool leftAlone = Rules.PlantIsLeftAlone(
                settings.IsPlantTicked(def.defName, startingValue),
                plant.TryGetComp<CompPlantPreventCutting>()?.PreventCutting ?? false,
                IsInGrowingZoneOrPlanter(plant.Position, map));

            return Rules.PlantIsWanted(def.plant.IsTree, settings.ClearPlants, settings.ClearTrees, leftAlone,
                PlantUtility.TreeMarkedForExtraction(plant));
        }

        /// <summary>May this colonist be given the plant to cut?</summary>
        public static bool CanCut(Pawn pawn, Plant plant, bool forced)
        {
            return plant.Spawned
                && plant.def.destroyable
                && IsWantedInArea(plant)
                && !plant.Fogged()
                && !plant.IsBurning()
                && !plant.IsForbidden(pawn)
                && pawn.CanReserve(plant, 1, -1, null, forced)
                && PlantUtility.PawnWillingToCutPlant_Job(plant, pawn);
        }

        /// <summary>Crops and potted plants are somebody's, sown or not (D5).</summary>
        private static bool IsInGrowingZoneOrPlanter(IntVec3 cell, Map map)
        {
            if (map.zoneManager.ZoneAt(cell) is IPlantToGrowSettable)
            {
                return true;
            }

            List<Thing> things = cell.GetThingList(map);
            for (int i = 0; i < things.Count; i++)
            {
                if (things[i] is IPlantToGrowSettable)
                {
                    return true;
                }
            }

            return false;
        }
    }

    public class WorkGiver_CutInArea : WorkGiver_Scanner
    {
        public override PathEndMode PathEndMode => PathEndMode.Touch;

        public override Danger MaxPathDanger(Pawn pawn) => pawn.NormalMaxDanger();

        public override bool ShouldSkip(Pawn pawn, bool forced = false)
        {
            MapComponent_GroundClearing clearing = pawn.Map.GetComponent<MapComponent_GroundClearing>();
            GroundskeeperSettings settings = GroundskeeperMod.Settings;
            if (clearing.MarkedCount == 0 || (!settings.ClearPlants && !settings.ClearTrees))
            {
                return true;
            }

            clearing.RefreshLists();
            return clearing.Plants.Count == 0;
        }

        public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
        {
            return pawn.Map.GetComponent<MapComponent_GroundClearing>().Plants;
        }

        public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            return t is Plant plant && PlantWork.CanCut(pawn, plant, forced);
        }

        public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            return JobMaker.MakeJob(GroundskeeperDefOf.GK_CutInArea, t);
        }
    }

    /// <summary>
    /// The game's plant cutting without a mark on the plant (D4). It chops, which leaves the same stump and
    /// yield but marks neither the stump nor blighted neighbors, and it stops once the plant is no longer
    /// wanted.
    /// </summary>
    public class JobDriver_CutInArea : JobDriver_PlantCut
    {
        protected override PlantDestructionMode PlantDestructionMode => PlantDestructionMode.Chop;

        protected override IEnumerable<Toil> MakeNewToils()
        {
            // Asked on every tick of walking and cutting. A plant just cut is no longer spawned.
            this.FailOn(() => job.GetTarget(TargetIndex.A).Thing is Plant plant && plant.Spawned
                && !PlantWork.IsWantedInArea(plant));
            return base.MakeNewToils();
        }

        protected override Toil PlantWorkDoneToil()
        {
            Toil toil = ToilMaker.MakeToil("GK_AfterCutting");
            toil.initAction = () =>
            {
                Thing cut = job.GetTarget(TargetIndex.A).Thing;
                if (cut == null)
                {
                    return;
                }

                // Chopping only picks a plant that grows back; cutting it down removes it.
                if (!cut.Destroyed)
                {
                    cut.Destroy();
                }

                // The stump of a felled tree joins this job.
                Plant stump = cut.Position.GetPlant(pawn.Map);
                if (stump != null && PlantWork.CanCut(pawn, stump, job.playerForced)
                    && pawn.Reserve(stump, job, 1, -1, null, false))
                {
                    job.AddQueuedTarget(TargetIndex.A, stump);
                }
            };
            return toil;
        }
    }
}
