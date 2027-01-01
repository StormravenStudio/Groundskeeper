using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace Groundskeeper
{
    /// <summary>Looks up what <see cref="Rules"/> needs to know about a chunk, and finds where it can go.</summary>
    internal static class ChunkWork
    {
        /// <summary>Stone chunks only; slag chunks are in another category (D10).</summary>
        public static bool IsRockChunk(ThingDef def)
        {
            return def.category == ThingCategory.Item && def.IsWithinCategory(ThingCategoryDefOf.StoneChunks);
        }

        /// <summary>Is the thing in the area and to be carried off? Nothing about a particular colonist.</summary>
        public static bool IsWantedInArea(Thing thing)
        {
            return thing.Spawned
                && thing.Map.GetComponent<MapComponent_GroundClearing>().IsMarked(thing.Position)
                && Rules.ChunkIsWanted(GroundskeeperMod.Settings.ClearChunks, IsRockChunk(thing.def),
                    thing.IsInValidStorage());
        }

        /// <summary>
        /// The game's own hauling job that takes the chunk just outside the area, or null when there is no
        /// room. It is no storage job and asks for no haul mark (D8).
        /// </summary>
        public static Job OutsideAreaJob(Pawn pawn, Thing chunk, bool forced)
        {
            MapComponent_GroundClearing clearing = pawn.Map.GetComponent<MapComponent_GroundClearing>();
            if ((!forced && clearing.DropSearchPaused(pawn)) || !SearchDropCell(pawn, chunk, clearing, out IntVec3 cell))
            {
                return null;
            }

            Job job = JobMaker.MakeJob(JobDefOf.HaulToCell, chunk, cell);
            job.count = chunk.stackCount;
            job.haulOpportunisticDuplicates = false;
            job.haulMode = HaulMode.ToCellNonStorage;
            job.ignoreDesignations = true;
            return job;
        }

        /// <summary>
        /// Would <see cref="OutsideAreaJob"/> give a job? The game asks this of one chunk after another, so it
        /// searches only when the spot found last doesn't do for this chunk.
        /// </summary>
        public static bool HasDropSpot(Pawn pawn, Thing chunk, bool forced)
        {
            MapComponent_GroundClearing clearing = pawn.Map.GetComponent<MapComponent_GroundClearing>();
            if (!forced && clearing.DropSearchPaused(pawn))
            {
                return false;
            }

            return RememberedSpotStillGood(pawn, chunk, clearing) || SearchDropCell(pawn, chunk, clearing, out _);
        }

        /// <summary>
        /// Every condition is asked again, so a yes means that a search for this chunk finds a spot too: this
        /// one or a nearer one.
        /// </summary>
        private static bool RememberedSpotStillGood(Pawn pawn, Thing chunk, MapComponent_GroundClearing clearing)
        {
            return clearing.TryGetDropSpot(pawn, out IntVec3 cell) && CanPutDown(pawn, chunk, cell);
        }

        /// <summary>The one search: remembers what it found, or lets the colonist wait before the next.</summary>
        private static bool SearchDropCell(Pawn pawn, Thing chunk, MapComponent_GroundClearing clearing,
            out IntVec3 cell)
        {
            if (!TryFindDropCell(pawn, chunk, clearing.Ring, out cell))
            {
                clearing.PauseDropSearch(pawn);
                return false;
            }

            clearing.RememberDropSpot(pawn, cell);
            return true;
        }

        /// <summary>The suitable cell of the ring nearest to the chunk (D9).</summary>
        private static bool TryFindDropCell(Pawn pawn, Thing chunk, List<IntVec3> ring, out IntVec3 found)
        {
            found = IntVec3.Invalid;
            int best = int.MaxValue;
            IntVec3 from = chunk.Position;
            for (int i = 0; i < ring.Count; i++)
            {
                // The distance is the cheap question, so it comes first.
                int distance = (ring[i] - from).LengthHorizontalSquared;
                if (distance < best && CanPutDown(pawn, chunk, ring[i]))
                {
                    best = distance;
                    found = ring[i];
                }
            }

            return found.IsValid;
        }

        private static bool CanPutDown(Pawn pawn, Thing chunk, IntVec3 cell)
        {
            Map map = pawn.Map;
            return cell.Standable(map)
                && cell.GetDoor(map) == null
                && !(map.zoneManager.ZoneAt(cell) is Zone_Growing)
                && GenPlace.HaulPlaceBlockerIn(chunk, cell, map, true) == null
                && !cell.ContainsStaticFire(map)
                && !cell.ContainsTrap(map)
                && !IsNextToMarkedRock(cell, map)
                && !cell.IsForbidden(pawn)
                && pawn.CanReserveAndReach(cell, PathEndMode.OnCell, pawn.NormalMaxDanger());
        }

        /// <summary>A chunk there would be in the way of the miner.</summary>
        private static bool IsNextToMarkedRock(IntVec3 cell, Map map)
        {
            foreach (IntVec3 offset in GenAdj.AdjacentCells)
            {
                IntVec3 next = cell + offset;
                if (next.InBounds(map)
                    && (map.designationManager.DesignationAt(next, DesignationDefOf.Mine) != null
                        || map.designationManager.DesignationAt(next, DesignationDefOf.MineVein) != null))
                {
                    return true;
                }
            }

            return false;
        }
    }

    public class WorkGiver_ChunksFromArea : WorkGiver_Scanner
    {
        public override PathEndMode PathEndMode => PathEndMode.ClosestTouch;

        public override Danger MaxPathDanger(Pawn pawn) => pawn.NormalMaxDanger();

        public override bool ShouldSkip(Pawn pawn, bool forced = false)
        {
            MapComponent_GroundClearing clearing = pawn.Map.GetComponent<MapComponent_GroundClearing>();
            if (clearing.MarkedCount == 0 || !GroundskeeperMod.Settings.ClearChunks)
            {
                return true;
            }

            clearing.RefreshLists();
            return clearing.Chunks.Count == 0;
        }

        public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
        {
            return pawn.Map.GetComponent<MapComponent_GroundClearing>().Chunks;
        }

        // Both ask the same in the same order, and a stockpile that takes it comes first in both. HasJobOnThing
        // must never say yes where JobOnThing then gives nothing: the game logs an error for that.
        public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            return MayCarry(pawn, t, forced)
                && (HaulAIUtility.HaulToStorageJob(pawn, t, forced) != null
                    || ChunkWork.HasDropSpot(pawn, t, forced));
        }

        public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            if (!MayCarry(pawn, t, forced))
            {
                return null;
            }

            return HaulAIUtility.HaulToStorageJob(pawn, t, forced) ?? ChunkWork.OutsideAreaJob(pawn, t, forced);
        }

        private static bool MayCarry(Pawn pawn, Thing t, bool forced)
        {
            return ChunkWork.IsWantedInArea(t)
                && !t.IsForbidden(pawn)
                && HaulAIUtility.PawnCanAutomaticallyHaulFast(pawn, t, forced);
        }
    }
}
