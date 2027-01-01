using System;
using System.Linq;
using System.Threading.Tasks;
using RimWorks.Pickle;
using Verse;
using static Groundskeeper.Steps.ColonySteps;
using static Groundskeeper.Steps.Harness;

namespace Groundskeeper.Steps
{
    /// <summary>Snow and sand on the ground, and the game's own snow-clearing area.</summary>
    [PickleSteps]
    public class SnowSteps
    {
        private const int StepTimeoutSeconds = 600;

        /// <summary>Under this depth neither the game nor the mod bothers with a cell.</summary>
        private const float GoneBelow = 0.2f;

        /// <summary>"Still lies" asks for this much, so that a little melting doesn't matter.</summary>
        private const float LiesFrom = 0.5f;

        // ====================================================================================
        // Helpers (main thread only)
        // ====================================================================================

        private static float Depth(Map map, IntVec3 cell, bool sand)
        {
            return sand ? cell.GetSandDepth(map) : map.snowGrid.GetDepth(cell);
        }

        private static CellRect Ground(PickleContext ctx, int x1, int z1, int x2, int z2)
        {
            Cell(ctx, x1, z1);
            Cell(ctx, x2, z2);
            return AreaSteps.Rect(x1, z1, x2, z2);
        }

        private static bool IsGone(PickleContext ctx, CellRect rect, bool sand)
        {
            Map map = RequireMap(ctx);
            return rect.Cells.All(cell => Depth(map, cell, sand) < GoneBelow);
        }

        /// <summary>The first cell of the rectangle that fails, described; null when none does.</summary>
        private static string Wrong(PickleContext ctx, CellRect rect, bool sand, Func<float, bool> wrong)
        {
            Map map = RequireMap(ctx);
            foreach (IntVec3 cell in rect.Cells)
            {
                float depth = Depth(map, cell, sand);
                if (wrong(depth))
                {
                    return $"{(sand ? "sand" : "snow")} at ({cell.x}, {cell.z}) is {depth:0.00} deep";
                }
            }

            return null;
        }

        private static Task Put(PickleContext ctx, bool sand, float depth, int x1, int z1, int x2, int z2)
        {
            return OnMain(() =>
            {
                Map map = RequireMap(ctx);
                ctx.Require(!sand || map.sandGrid != null, "this game has no sand (Odyssey is not active)");
                foreach (IntVec3 cell in Ground(ctx, x1, z1, x2, z2).Cells)
                {
                    if (sand)
                    {
                        map.sandGrid.SetDepth(cell, depth);
                    }
                    else
                    {
                        map.snowGrid.SetDepth(cell, depth);
                    }

                    ctx.Require(Math.Abs(Depth(map, cell, sand) - depth) < 0.01f,
                        $"the ground at ({cell.x}, {cell.z}) does not hold {(sand ? "sand" : "snow")}");
                }
            });
        }

        private static Task Gone(PickleContext ctx, bool sand, int x1, int z1, int x2, int z2)
        {
            return OnMain(() =>
            {
                string wrong = Wrong(ctx, Ground(ctx, x1, z1, x2, z2), sand, depth => depth >= GoneBelow);
                ctx.Assert(wrong == null, wrong);
            });
        }

        private static Task StillLies(PickleContext ctx, bool sand, int x1, int z1, int x2, int z2)
        {
            return OnMain(() =>
            {
                string wrong = Wrong(ctx, Ground(ctx, x1, z1, x2, z2), sand, depth => depth < LiesFrom);
                ctx.Assert(wrong == null, wrong);
            });
        }

        private static Task RunUntilGone(PickleContext ctx, bool sand, int x1, int z1, int x2, int z2, int ticks)
        {
            return RunUntil(ctx, ticks, () => IsGone(ctx, Ground(ctx, x1, z1, x2, z2), sand),
                () => Wrong(ctx, Ground(ctx, x1, z1, x2, z2), sand, depth => depth >= GoneBelow) + "; "
                    + string.Join("; ", RequireMap(ctx).mapPawns.FreeColonistsSpawned.Select(Describe)));
        }

        // ====================================================================================
        // Steps
        // ====================================================================================

        [Given("snow lies {float} deep from \\({int}, {int}\\) to \\({int}, {int}\\)")]
        public Task SnowLies(PickleContext ctx, float depth, int x1, int z1, int x2, int z2)
        {
            return Put(ctx, false, depth, x1, z1, x2, z2);
        }

        [Given("sand lies {float} deep from \\({int}, {int}\\) to \\({int}, {int}\\)")]
        public Task SandLies(PickleContext ctx, float depth, int x1, int z1, int x2, int z2)
        {
            return Put(ctx, true, depth, x1, z1, x2, z2);
        }

        [Then("there is no snow from \\({int}, {int}\\) to \\({int}, {int}\\)")]
        public Task NoSnow(PickleContext ctx, int x1, int z1, int x2, int z2)
        {
            return Gone(ctx, false, x1, z1, x2, z2);
        }

        [Then("there is no sand from \\({int}, {int}\\) to \\({int}, {int}\\)")]
        public Task NoSand(PickleContext ctx, int x1, int z1, int x2, int z2)
        {
            return Gone(ctx, true, x1, z1, x2, z2);
        }

        [Then("snow still lies from \\({int}, {int}\\) to \\({int}, {int}\\)")]
        public Task SnowStillLies(PickleContext ctx, int x1, int z1, int x2, int z2)
        {
            return StillLies(ctx, false, x1, z1, x2, z2);
        }

        [Then("sand still lies from \\({int}, {int}\\) to \\({int}, {int}\\)")]
        public Task SandStillLies(PickleContext ctx, int x1, int z1, int x2, int z2)
        {
            return StillLies(ctx, true, x1, z1, x2, z2);
        }

        [When("the game runs until there is no snow from \\({int}, {int}\\) to \\({int}, {int}\\), for at most {int} ticks", TimeoutSeconds = StepTimeoutSeconds)]
        public Task RunUntilNoSnow(PickleContext ctx, int x1, int z1, int x2, int z2, int ticks)
        {
            return RunUntilGone(ctx, false, x1, z1, x2, z2, ticks);
        }

        [When("the game runs until there is no sand from \\({int}, {int}\\) to \\({int}, {int}\\), for at most {int} ticks", TimeoutSeconds = StepTimeoutSeconds)]
        public Task RunUntilNoSand(PickleContext ctx, int x1, int z1, int x2, int z2, int ticks)
        {
            return RunUntilGone(ctx, true, x1, z1, x2, z2, ticks);
        }

        [Given("the game's snow-clearing area covers \\({int}, {int}\\) to \\({int}, {int}\\)")]
        public Task SnowClearingArea(PickleContext ctx, int x1, int z1, int x2, int z2)
        {
            return OnMain(() =>
            {
                Area area = RequireMap(ctx).areaManager.SnowOrSandClear;
                foreach (IntVec3 cell in Ground(ctx, x1, z1, x2, z2).Cells)
                {
                    area[cell] = true;
                }
            });
        }

        [Given("the home area covers \\({int}, {int}\\) to \\({int}, {int}\\)")]
        public Task HomeArea(PickleContext ctx, int x1, int z1, int x2, int z2)
        {
            return OnMain(() =>
            {
                Area area = RequireMap(ctx).areaManager.Home;
                foreach (IntVec3 cell in Ground(ctx, x1, z1, x2, z2).Cells)
                {
                    area[cell] = true;
                }
            });
        }
    }
}
