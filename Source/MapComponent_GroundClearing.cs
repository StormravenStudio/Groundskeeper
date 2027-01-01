using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace Groundskeeper
{
    /// <summary>
    /// One map's ground-clearing area: the marked cells (saved with the game), their drawing, and the list of
    /// what in them may need clearing. The list is worked out again only when a colonist looks for work.
    /// </summary>
    public class MapComponent_GroundClearing : MapComponent, ICellBoolGiver
    {
        private static readonly Color AreaColor = new Color32(210, 255, 40, byte.MaxValue);

        private BoolGrid area;
        private CellBoolDrawer drawer;

        /// <summary>How far outside the area a chunk may be put down (S7).</summary>
        private const int DropReach = 10;

        /// <summary>How long a colonist who found no drop spot doesn't look again (D9).</summary>
        private const int DropSearchPauseTicks = 600;

        // Nothing below is saved; all of it is rebuilt when needed.
        private readonly List<IntVec3> areaCells = new List<IntVec3>();
        private readonly List<Thing> plants = new List<Thing>();
        private readonly List<Thing> chunks = new List<Thing>();
        private readonly List<IntVec3> snowCells = new List<IntVec3>();
        private readonly List<Thing> filth = new List<Thing>();
        private readonly Dictionary<Pawn, int> noDropSpotUntil = new Dictionary<Pawn, int>();
        private readonly Dictionary<Pawn, IntVec3> dropSpots = new Dictionary<Pawn, IntVec3>();
        private List<IntVec3> ring;
        private bool areaCellsStale = true;
        private bool listsChanged = true;
        private int listsBuiltAtTick;
        private GroundskeeperSettings builtWithSettings;
        private int builtWithVersion;

        public MapComponent_GroundClearing(Map map) : base(map)
        {
            area = new BoolGrid(map);
        }

        /// <summary>The plants in the area that may need cutting. An entry can be out of date.</summary>
        public List<Thing> Plants => plants;

        /// <summary>The rock chunks in the area that may need carrying off. An entry can be out of date.</summary>
        public List<Thing> Chunks => chunks;

        /// <summary>The cells in the area with snow or sand to clear away. An entry can be out of date.</summary>
        public List<IntVec3> SnowCells => snowCells;

        /// <summary>
        /// The filth in the area, filled only while "Keep the area clean" is on. An entry can be out of date.
        /// </summary>
        public List<Thing> Filth => filth;

        /// <summary>The cells just outside the area, worked out on first use after the area changed (D9).</summary>
        public List<IntVec3> Ring
        {
            get
            {
                if (ring == null)
                {
                    ring = DropRing.Cells(AreaCells(), map.Size.x, map.Size.z, DropReach);
                }

                return ring;
            }
        }

        public int MarkedCount => area.TrueCount;

        /// <summary>Is the colonist still waiting after a search for a drop spot that found nothing?</summary>
        public bool DropSearchPaused(Pawn pawn)
        {
            return noDropSpotUntil.TryGetValue(pawn, out int until) && Find.TickManager.TicksGame < until;
        }

        public void PauseDropSearch(Pawn pawn)
        {
            noDropSpotUntil[pawn] = Find.TickManager.TicksGame + DropSearchPauseTicks;
        }

        /// <summary>
        /// The drop spot last found for the colonist, in the area as it is now. It may have been filled since.
        /// </summary>
        public bool TryGetDropSpot(Pawn pawn, out IntVec3 cell) => dropSpots.TryGetValue(pawn, out cell);

        public void RememberDropSpot(Pawn pawn, IntVec3 cell)
        {
            dropSpots[pawn] = cell;
        }

        public CellBoolDrawer Drawer => drawer ?? (drawer = new CellBoolDrawer(this, map.Size.x, map.Size.z, 3650));

        public Color Color => AreaColor;

        public bool IsMarked(IntVec3 cell) => cell.InBounds(map) && area[cell];

        public void SetMarked(IntVec3 cell, bool marked)
        {
            if (area[cell] == marked)
            {
                return;
            }

            area[cell] = marked;
            areaCellsStale = true;
            listsChanged = true;
            ring = null;
            dropSpots.Clear();
            drawer?.SetDirty();
        }

        /// <summary>Shows the area this frame.</summary>
        public void MarkForDraw()
        {
            if (map == Find.CurrentMap)
            {
                Drawer.MarkForDraw();
            }
        }

        public override void MapComponentUpdate()
        {
            drawer?.CellBoolDrawerUpdate();
        }

        public bool GetCellBool(int index) => area[map.cellIndices.IndexToCell(index)];

        public Color GetCellExtraColor(int index) => Color.white;

        private List<IntVec3> AreaCells()
        {
            if (areaCellsStale)
            {
                areaCells.Clear();
                areaCells.AddRange(area.ActiveCells);
                areaCellsStale = false;
            }

            return areaCells;
        }

        /// <summary>
        /// Brings the lists up to date if the area or the options changed, or it has grown old (D3).
        /// </summary>
        public void RefreshLists()
        {
            GroundskeeperSettings settings = GroundskeeperMod.Settings;
            int now = Find.TickManager.TicksGame;

            // The version counts per settings object, so another object is a change too.
            bool changed = listsChanged || settings != builtWithSettings || settings.Version != builtWithVersion;
            if (!Rules.ListsAreStale(now, listsBuiltAtTick, changed))
            {
                return;
            }

            plants.Clear();
            chunks.Clear();
            snowCells.Clear();
            filth.Clear();
            bool wantPlants = settings.ClearPlants || settings.ClearTrees;
            bool wantSnow = settings.ClearSnow || settings.ClearSand;
            if (wantPlants || settings.ClearChunks || wantSnow || settings.KeepClean)
            {
                foreach (IntVec3 cell in AreaCells())
                {
                    if (wantPlants)
                    {
                        Plant plant = cell.GetPlant(map);
                        if (plant != null && (plant.def.plant.IsTree ? settings.ClearTrees : settings.ClearPlants))
                        {
                            plants.Add(plant);
                        }
                    }

                    if (wantSnow && SnowWork.LayersAt(map, cell) != Layers.None)
                    {
                        snowCells.Add(cell);
                    }

                    if (settings.ClearChunks || settings.KeepClean)
                    {
                        List<Thing> things = cell.GetThingList(map);
                        for (int i = 0; i < things.Count; i++)
                        {
                            if (settings.ClearChunks && ChunkWork.IsRockChunk(things[i].def))
                            {
                                chunks.Add(things[i]);
                            }
                            else if (settings.KeepClean && things[i] is Filth)
                            {
                                filth.Add(things[i]);
                            }
                        }
                    }
                }
            }

            listsChanged = false;
            listsBuiltAtTick = now;
            builtWithSettings = settings;
            builtWithVersion = settings.Version;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Deep.Look(ref area, "area");

            if (Scribe.mode == LoadSaveMode.PostLoadInit && area == null)
            {
                area = new BoolGrid(map);
            }
        }
    }
}
