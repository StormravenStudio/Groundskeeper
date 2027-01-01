using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace Groundskeeper
{
    /// <summary>Looks up what <see cref="Rules"/> needs to know about the snow and sand on a cell.</summary>
    internal static class SnowWork
    {
        /// <summary>The layers to take off the cell: none outside the area.</summary>
        public static Layers WantedAt(Map map, IntVec3 cell)
        {
            return map.GetComponent<MapComponent_GroundClearing>().IsMarked(cell) ? LayersAt(map, cell) : Layers.None;
        }

        /// <summary>
        /// The layers to take off a cell of the area. Without Odyssey the map has no sand grid and the sand depth
        /// is 0 (R2).
        /// </summary>
        public static Layers LayersAt(Map map, IntVec3 cell)
        {
            GroundskeeperSettings settings = GroundskeeperMod.Settings;
            return Rules.LayersToClear(map.snowGrid.GetDepth(cell), cell.GetSandDepth(map),
                settings.ClearSnow, settings.ClearSand);
        }

        /// <summary>Is it mostly sand that is to be cleared there? For the texts and the effect.</summary>
        public static bool IsSand(Map map, IntVec3 cell)
        {
            Layers layers = WantedAt(map, cell);
            if (layers == Layers.Both)
            {
                return cell.GetSandDepth(map) > map.snowGrid.GetDepth(cell);
            }

            return layers == Layers.Sand;
        }
    }

    public class WorkGiver_ClearSnowInArea : WorkGiver_Scanner
    {
        public override PathEndMode PathEndMode => PathEndMode.Touch;

        public override Danger MaxPathDanger(Pawn pawn) => pawn.NormalMaxDanger();

        public override bool ShouldSkip(Pawn pawn, bool forced = false)
        {
            MapComponent_GroundClearing clearing = pawn.Map.GetComponent<MapComponent_GroundClearing>();
            GroundskeeperSettings settings = GroundskeeperMod.Settings;
            if (clearing.MarkedCount == 0 || (!settings.ClearSnow && !settings.ClearSand))
            {
                return true;
            }

            clearing.RefreshLists();
            return clearing.SnowCells.Count == 0;
        }

        public override IEnumerable<IntVec3> PotentialWorkCellsGlobal(Pawn pawn)
        {
            return pawn.Map.GetComponent<MapComponent_GroundClearing>().SnowCells;
        }

        public override bool HasJobOnCell(Pawn pawn, IntVec3 c, bool forced = false)
        {
            return SnowWork.WantedAt(pawn.Map, c) != Layers.None
                && !c.Fogged(pawn.Map)
                && !c.IsForbidden(pawn)
                && pawn.CanReserve(c, 1, -1, null, forced);
        }

        public override Job JobOnCell(Pawn pawn, IntVec3 c, bool forced = false)
        {
            return JobMaker.MakeJob(GroundskeeperDefOf.GK_ClearSnowInArea, c);
        }

        public override string PostProcessedGerund(Job job)
        {
            if (SnowWork.IsSand(Find.CurrentMap, job.targetA.Cell))
            {
                return "ClearingSandGerund".Translate();
            }

            return base.PostProcessedGerund(job);
        }
    }

    /// <summary>
    /// The game's snow and sand clearing, except that it takes off only the switched-on layers (D6). It ends once
    /// nothing is left to clear.
    /// </summary>
    public class JobDriver_ClearSnowInArea : JobDriver
    {
        /// <summary>As in the game's own job.</summary>
        private const float WorkPerDepth = 50f;

        private float workDone;

        private IntVec3 Cell => job.GetTarget(TargetIndex.A).Cell;

        private float WorkNeeded
        {
            get
            {
                Layers layers = SnowWork.WantedAt(Map, Cell);
                float depth = (layers & Layers.Snow) != 0 ? Map.snowGrid.GetDepth(Cell) : 0f;
                if ((layers & Layers.Sand) != 0)
                {
                    depth += Cell.GetSandDepth(Map);
                }

                return WorkPerDepth * depth;
            }
        }

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref workDone, "workDone");
        }

        public override string GetReport()
        {
            if (GetReportStringOverride().NullOrEmpty() && SnowWork.IsSand(Map, Cell))
            {
                return "JobClearingSand".Translate();
            }

            return base.GetReport();
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            // Asked on every tick of walking and clearing.
            this.FailOn(() => SnowWork.WantedAt(Map, Cell) == Layers.None);

            yield return Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.Touch);

            Toil clear = ToilMaker.MakeToil("GK_ClearSnow");
            clear.tickIntervalAction = delta =>
            {
                // Not multiplied by delta: the game's own job counts once per interval, and ours is no faster.
                workDone += clear.actor.GetStatValue(StatDefOf.GeneralLaborSpeed);
                if (workDone < WorkNeeded)
                {
                    return;
                }

                Layers layers = SnowWork.WantedAt(Map, Cell);
                if ((layers & Layers.Snow) != 0)
                {
                    Map.snowGrid.SetDepth(Cell, 0f);
                }

                if ((layers & Layers.Sand) != 0)
                {
                    Map.sandGrid?.SetDepth(Cell, 0f);
                }

                ReadyForNextToil();
            };
            clear.defaultCompleteMode = ToilCompleteMode.Never;
            clear.WithEffect(() => SnowWork.IsSand(Map, Cell) ? EffecterDefOf.ClearSand : EffecterDefOf.ClearSnow,
                TargetIndex.A);
            clear.PlaySustainerOrSound(() => SoundDefOf.Interact_CleanFilth);
            clear.WithProgressBar(TargetIndex.A, () => workDone / WorkNeeded, true);
            clear.FailOnCannotTouch(TargetIndex.A, PathEndMode.Touch);
            yield return clear;
        }
    }
}
