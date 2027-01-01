using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace Groundskeeper
{
    /// <summary>Looks up what <see cref="Rules"/> needs to know about a piece of filth.</summary>
    internal static class CleaningWork
    {
        /// <summary>Is the filth in the area and to be cleaned? Nothing about a particular colonist.</summary>
        public static bool IsWantedInArea(Filth filth)
        {
            if (!filth.Spawned)
            {
                return false;
            }

            Map map = filth.Map;
            return map.GetComponent<MapComponent_GroundClearing>().IsMarked(filth.Position)
                && Rules.FilthIsWanted(GroundskeeperMod.Settings.KeepClean, map.areaManager.Home[filth.Position],
                    filth.TicksSinceThickened);
        }

        /// <summary>May this colonist be given the filth to clean?</summary>
        public static bool CanClean(Pawn pawn, Filth filth, bool forced)
        {
            return IsWantedInArea(filth)
                && !filth.Fogged()
                && !filth.IsForbidden(pawn)
                && pawn.CanReserve(filth, 1, -1, null, forced);
        }
    }

    /// <summary>
    /// Cleaning in the area, outside the home area. The game's own cleaning never leaves the home area, neither
    /// its work nor its job, so both are our own (D7).
    /// </summary>
    public class WorkGiver_CleanInArea : WorkGiver_Scanner
    {
        /// <summary>As many pieces as the game's own cleaning takes on in one go.</summary>
        private const int PiecesPerTrip = 15;

        /// <summary>How many cells around the first piece are searched for more.</summary>
        private const int CellsSearched = 100;

        public override PathEndMode PathEndMode => PathEndMode.Touch;

        public override Danger MaxPathDanger(Pawn pawn) => pawn.NormalMaxDanger();

        public override bool ShouldSkip(Pawn pawn, bool forced = false)
        {
            MapComponent_GroundClearing clearing = pawn.Map.GetComponent<MapComponent_GroundClearing>();
            if (clearing.MarkedCount == 0 || !GroundskeeperMod.Settings.KeepClean)
            {
                return true;
            }

            clearing.RefreshLists();
            return clearing.Filth.Count == 0;
        }

        public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
        {
            return pawn.Map.GetComponent<MapComponent_GroundClearing>().Filth;
        }

        public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            return t is Filth filth && CleaningWork.CanClean(pawn, filth, forced);
        }

        /// <summary>The piece asked for, and others near it in the same room.</summary>
        public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            Job job = JobMaker.MakeJob(GroundskeeperDefOf.GK_CleanInArea);
            job.AddQueuedTarget(TargetIndex.A, t);

            Map map = t.Map;
            Room room = t.GetRoom();
            List<LocalTargetInfo> queue = job.GetTargetQueue(TargetIndex.A);
            for (int i = 0; i < CellsSearched && queue.Count < PiecesPerTrip; i++)
            {
                IntVec3 cell = t.Position + GenRadial.RadialPattern[i];
                if (!cell.InBounds(map) || cell.GetRoom(map) != room)
                {
                    continue;
                }

                List<Thing> things = cell.GetThingList(map);
                for (int j = 0; j < things.Count && queue.Count < PiecesPerTrip; j++)
                {
                    if (things[j] != t && HasJobOnThing(pawn, things[j], forced))
                    {
                        queue.Add(things[j]);
                    }
                }
            }

            queue.SortBy(target => target.Cell.DistanceToSquared(pawn.Position));
            return job;
        }
    }

    /// <summary>
    /// Cleans the queued pieces one after another, at the game's own rate. A piece that is no longer wanted is
    /// skipped.
    /// </summary>
    public class JobDriver_CleanInArea : JobDriver
    {
        private float workDone;
        private float totalWorkDone;
        private float totalWorkNeeded;

        private Filth Piece => (Filth)job.GetTarget(TargetIndex.A).Thing;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            pawn.ReserveAsManyAsPossible(job.GetTargetQueue(TargetIndex.A), job);
            return true;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref workDone, "workDone");
            Scribe_Values.Look(ref totalWorkDone, "totalWorkDone");
            Scribe_Values.Look(ref totalWorkNeeded, "totalWorkNeeded");
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            Toil next = Toils_JobTransforms.ClearDespawnedNullOrForbiddenQueuedTargets(TargetIndex.A);
            yield return next;
            yield return Toils_JobTransforms.SucceedOnNoTargetInQueue(TargetIndex.A);
            yield return Toils_JobTransforms.ExtractNextTargetFromQueue(TargetIndex.A);

            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch)
                .JumpIfDespawnedOrNullOrForbidden(TargetIndex.A, next)
                .JumpIf(NoLongerWanted, next);

            Toil clean = ToilMaker.MakeToil("GK_CleanFilth");
            clean.initAction = () =>
            {
                workDone = 0f;
                totalWorkDone = 0f;
                totalWorkNeeded = Piece.def.filth.cleaningWorkToReduceThickness * Piece.thickness;
            };
            clean.tickIntervalAction = delta =>
            {
                Filth filth = Piece;
                float work = pawn.GetStatValue(StatDefOf.CleaningSpeed) * delta;
                float terrainFactor = filth.Position.GetTerrain(Map).GetStatValueAbstract(StatDefOf.CleaningTimeFactor);
                if (terrainFactor != 0f)
                {
                    work /= terrainFactor;
                }

                workDone += work;
                totalWorkDone += work;
                if (workDone <= filth.def.filth.cleaningWorkToReduceThickness)
                {
                    return;
                }

                filth.ThinFilth();
                workDone = 0f;
                if (filth.Destroyed)
                {
                    pawn.records.Increment(RecordDefOf.MessesCleaned);
                    ReadyForNextToil();
                }
            };
            clean.defaultCompleteMode = ToilCompleteMode.Never;
            clean.WithEffect(EffecterDefOf.Clean, TargetIndex.A);
            clean.WithProgressBar(TargetIndex.A, () => totalWorkDone / totalWorkNeeded, true);
            clean.PlaySustainerOrSound(() =>
            {
                SoundDef sound = Piece.def.filth.cleaningSound;
                return sound.NullOrUndefined() ? SoundDefOf.Interact_CleanFilth : sound;
            });
            clean.JumpIfDespawnedOrNullOrForbidden(TargetIndex.A, next);
            clean.JumpIf(NoLongerWanted, next);
            yield return clean;

            yield return Toils_Jump.Jump(next);
        }

        private bool NoLongerWanted()
        {
            return !(job.GetTarget(TargetIndex.A).Thing is Filth filth) || !CleaningWork.IsWantedInArea(filth);
        }
    }
}
