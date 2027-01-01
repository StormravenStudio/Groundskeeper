using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml.Linq;
using HarmonyLib;
using RimWorks.Pickle;
using RimWorld;
using UnityEngine;
using Verse;
using static Groundskeeper.Steps.Harness;

namespace Groundskeeper.Steps
{
    /// <summary>The two buttons, the area they mark and its drawing.</summary>
    [PickleSteps]
    public class AreaSteps
    {
        private static readonly Color LimeYellow = new Color32(210, 255, 40, byte.MaxValue);

        private static bool drawPatched;
        private static CellBoolDrawer watched;
        private static int drawRequests;

        // ====================================================================================
        // The buttons
        // ====================================================================================

        private static List<Designator> ZoneDesignators(PickleContext ctx)
        {
            DesignationCategoryDef zone = DefDatabase<DesignationCategoryDef>.GetNamedSilentFail("Zone");
            ctx.Require(zone != null, "there is no Zone tab");
            return zone.AllResolvedDesignators;
        }

        private static Designator Button(PickleContext ctx, string label)
        {
            Designator button = ZoneDesignators(ctx).FirstOrDefault(
                d => d is Designator_GroundClearing && string.Equals(d.Label, label, StringComparison.OrdinalIgnoreCase));
            ctx.Require(button != null, $"the Zone tab has no ground clearing button \"{label}\"");
            return button;
        }

        [Then("the Zone tab lists the ground clearing buttons straight after the allowed area buttons")]
        public Task ButtonsInZoneTab(PickleContext ctx)
        {
            return OnMain(() =>
            {
                List<Designator> all = ZoneDesignators(ctx);
                int at = all.FindIndex(d => d is Designator_AreaAllowedClear);
                ctx.Require(at >= 0, "the Zone tab has no Clear allowed area button");
                ctx.Assert(all.Count > at + 2 && all[at + 1] is Designator_GroundClearingExpand && all[at + 2] is Designator_GroundClearingClear,
                    "the Zone tab holds: " + string.Join(", ", all.Select(d => d.GetType().Name)));
            });
        }

        [Then("the button {string} has the picture {string} and the description {string}")]
        public Task ButtonPictureAndDescription(PickleContext ctx, string label, string picture, string description)
        {
            return OnMain(() =>
            {
                Designator button = Button(ctx, label);
                Texture2D texture = ContentFinder<Texture2D>.Get(picture, false);
                ctx.Assert(texture != null && button.icon == texture, $"\"{label}\" has the picture \"{button.icon?.name}\", not \"{picture}\"");
                ctx.Assert(button.Desc == description, $"\"{label}\" is described as \"{button.Desc}\"");
            });
        }

        [When("I select the ground clearing button {string}")]
        public Task Select(PickleContext ctx, string label)
        {
            return OnMain(() =>
            {
                RequireMap(ctx);
                Designator button = Button(ctx, label);
                Find.DesignatorManager.Select(button);
                ctx.Assert(Find.DesignatorManager.SelectedDesignator == button, $"\"{label}\" could not be selected");
            });
        }

        [When("I deselect the ground clearing button")]
        public Task Deselect(PickleContext ctx)
        {
            return OnMain(() => Find.DesignatorManager.Deselect());
        }

        [When("I open the Architect tab {string}")]
        public Task OpenArchitectTab(PickleContext ctx, string name)
        {
            return OnMain(() =>
            {
                RequireMap(ctx);
                Find.MainTabsRoot.SetCurrentTab(MainButtonDefOf.Architect, false);
                var window = (MainTabWindow_Architect)MainButtonDefOf.Architect.TabWindow;
                var panels = (List<ArchitectCategoryTab>)AccessTools.Field(typeof(MainTabWindow_Architect), "desPanelsCached").GetValue(window);
                ArchitectCategoryTab panel = panels.FirstOrDefault(p => p.def.defName == name
                    || string.Equals(p.def.label, name, StringComparison.OrdinalIgnoreCase));
                ctx.Require(panel != null, $"the Architect menu has no tab \"{name}\"");
                window.selectedDesPanel = panel;
            });
        }

        // ====================================================================================
        // The area
        // ====================================================================================

        private static MapComponent_GroundClearing Clearing(PickleContext ctx)
        {
            MapComponent_GroundClearing clearing = RequireMap(ctx).GetComponent<MapComponent_GroundClearing>();
            ctx.Require(clearing != null, "the map has no ground clearing component");
            return clearing;
        }

        /// <summary>Uses the button on the cells, as a drag over them would.</summary>
        private static Task Drag<T>(PickleContext ctx, int x1, int z1, int x2, int z2) where T : Designator_GroundClearing
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                Designator button = ZoneDesignators(ctx).FirstOrDefault(d => d is T);
                ctx.Require(button != null, $"the Zone tab has no {typeof(T).Name}");
                List<IntVec3> cells = Rect(x1, z1, x2, z2).Cells.Where(c => button.CanDesignateCell(c).Accepted).ToList();
                ctx.Require(cells.Count > 0, "none of those cells can be designated");
                button.DesignateMultiCell(cells);
            });
        }

        internal static CellRect Rect(int x1, int z1, int x2, int z2)
        {
            return CellRect.FromLimits(new IntVec3(x1, 0, z1), new IntVec3(x2, 0, z2));
        }

        [Given("the ground from \\({int}, {int}\\) to \\({int}, {int}\\) is marked for ground clearing")]
        public Task Mark(PickleContext ctx, int x1, int z1, int x2, int z2)
        {
            return Drag<Designator_GroundClearingExpand>(ctx, x1, z1, x2, z2);
        }

        [When("the ground from \\({int}, {int}\\) to \\({int}, {int}\\) is taken out of ground clearing")]
        public Task TakeOut(PickleContext ctx, int x1, int z1, int x2, int z2)
        {
            return Drag<Designator_GroundClearingClear>(ctx, x1, z1, x2, z2);
        }

        [Then("the ground-clearing area is exactly the ground from \\({int}, {int}\\) to \\({int}, {int}\\)")]
        public Task AreaIsExactly(PickleContext ctx, int x1, int z1, int x2, int z2)
        {
            return OnMain(() =>
            {
                MapComponent_GroundClearing clearing = Clearing(ctx);
                CellRect rect = Rect(x1, z1, x2, z2);
                List<IntVec3> wrong = Find.CurrentMap.AllCells.Where(c => clearing.IsMarked(c) != rect.Contains(c)).ToList();
                ctx.Assert(wrong.Count == 0, $"{wrong.Count} cell(s) differ, such as "
                    + string.Join(", ", wrong.Take(5).Select(c => $"({c.x}, {c.z})")) + $"; {clearing.MarkedCount} cells are marked");
            });
        }

        [Then("the ground-clearing area is empty")]
        public Task AreaIsEmpty(PickleContext ctx)
        {
            return OnMain(() =>
            {
                int count = Clearing(ctx).MarkedCount;
                ctx.Assert(count == 0, $"{count} cells are marked for ground clearing");
            });
        }

        // ====================================================================================
        // Drawing
        // ====================================================================================

        private static async Task<int> DrawRequestsOverSomeFrames(PickleContext ctx)
        {
            // Let a change of button take effect first.
            await ctx.WaitFrames(3);
            await OnMain(() =>
            {
                if (!drawPatched)
                {
                    // The method that does the drawing: asking is one line, which can be inlined past a patch.
                    new Harmony("groundskeeper.pickle-steps.draw").Patch(
                        AccessTools.Method(typeof(CellBoolDrawer), "ActuallyDraw"),
                        prefix: new HarmonyMethod(typeof(AreaSteps), nameof(CountDrawRequest)));
                    drawPatched = true;
                }

                watched = Clearing(ctx).Drawer;
                drawRequests = 0;
            });
            await ctx.WaitFrames(8);
            return await OnMain(() =>
            {
                watched = null;
                return drawRequests;
            });
        }

        private static void CountDrawRequest(CellBoolDrawer __instance)
        {
            if (__instance == watched)
            {
                drawRequests++;
            }
        }

        [Then("the ground-clearing area is being drawn in lime-yellow")]
        public async Task DrawnInLimeYellow(PickleContext ctx)
        {
            int requests = await DrawRequestsOverSomeFrames(ctx);
            Color color = await OnMain(() => ((ICellBoolGiver)Clearing(ctx)).Color);
            ctx.Assert(requests > 0, "the area was not asked to draw");
            ctx.Assert(color == LimeYellow, $"the area's color is {(Color32)color}, not RGB 210, 255, 40");
        }

        [Then("the ground-clearing area is not being drawn")]
        public async Task NotDrawn(PickleContext ctx)
        {
            int requests = await DrawRequestsOverSomeFrames(ctx);
            ctx.Assert(requests == 0, $"the area was asked to draw {requests} times");
        }

        // ====================================================================================
        // Adding the mod to a running colony
        // ====================================================================================

        [When("the game is reloaded from a save without the ground-clearing data", TimeoutSeconds = 300)]
        public Task ReloadWithoutData(PickleContext ctx)
        {
            return CommonSteps.SaveAndLoadBack(ctx, path =>
            {
                XDocument save = XDocument.Load(path);
                List<XElement> own = save.Descendants("li")
                    .Where(e => (string)e.Attribute("Class") == typeof(MapComponent_GroundClearing).FullName)
                    .ToList();
                ctx.Require(own.Count > 0, "the save holds no ground clearing data to remove");
                own.ForEach(e => e.Remove());
                save.Save(path);
            });
        }
    }
}
