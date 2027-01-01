using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace Groundskeeper
{
    /// <summary>Looks up what <see cref="Rules"/> needs to know about a chunk, and finds where it can go.</summary>
    internal static class ChunkWork
    {
        /// <summary>Working space of the search, kept so it isn't made anew each time. Main thread only.</summary>
        private static long[] queue = new long[0];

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

        /// <summary>
        /// The suitable cell of the ring nearest to the chunk (D9); of several as near, the first in the ring.
        /// Cells are asked nearest first, so that the search stops at the first that will do: the asking is what
        /// costs.
        /// </summary>
        private static bool TryFindDropCell(Pawn pawn, Thing chunk, List<IntVec3> ring, out IntVec3 found)
        {
            int count = ring.Count;
            if (queue.Length < count)
            {
                queue = new long[count];
            }

            // One number per cell, which sorts by distance and then by place in the ring.
            IntVec3 from = chunk.Position;
            for (int i = 0; i < count; i++)
            {
                queue[i] = ((long)(ring[i] - from).LengthHorizontalSquared << 32) | (uint)i;
            }

            // A heap, not a full sort: usually only the first few are ever wanted.
            for (int i = count / 2 - 1; i >= 0; i--)
            {
                SiftDown(i, count);
            }

            while (count > 0)
            {
                IntVec3 cell = ring[(int)(queue[0] & uint.MaxValue)];
                if (CanPutDown(pawn, chunk, cell))
                {
                    found = cell;
                    return true;
                }

                queue[0] = queue[--count];
                SiftDown(0, count);
            }

            found = IntVec3.Invalid;
            return false;
        }

        /// <summary>Moves an entry of the heap down until no entry below it is smaller.</summary>
        private static void SiftDown(int at, int count)
        {
            long value = queue[at];
            while (true)
            {
                int child = 2 * at + 1;
                if (child >= count)
                {
                    break;
                }

                if (child + 1 < count && queue[child + 1] < queue[child])
                {
                    child++;
                }

                if (queue[child] >= value)
                {
                    break;
                }

                queue[at] = queue[child];
                at = child;
            }

            queue[at] = value;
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
