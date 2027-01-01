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

        // Nothing below is saved; all of it is rebuilt when needed.
        private readonly List<IntVec3> areaCells = new List<IntVec3>();
        private readonly List<Thing> plants = new List<Thing>();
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

        public int MarkedCount => area.TrueCount;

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

        /// <summary>
        /// Brings the list up to date if the area or the options changed, or it has grown old (D3).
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

            if (areaCellsStale)
            {
                areaCells.Clear();
                areaCells.AddRange(area.ActiveCells);
                areaCellsStale = false;
            }

            plants.Clear();
            if (settings.ClearPlants || settings.ClearTrees)
            {
                foreach (IntVec3 cell in areaCells)
                {
                    Plant plant = cell.GetPlant(map);
                    if (plant != null && (plant.def.plant.IsTree ? settings.ClearTrees : settings.ClearPlants))
                    {
                        plants.Add(plant);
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
