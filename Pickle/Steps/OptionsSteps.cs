using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using RimWorks.Pickle;
using RimWorld;
using Verse;
using static Groundskeeper.Steps.Harness;

namespace Groundskeeper.Steps
{
    /// <summary>
    /// The options page. The steps call what its boxes, menu and rows call, and read what it would draw.
    /// </summary>
    [PickleSteps]
    public class OptionsSteps
    {
        private static readonly string[] StartingNames =
        {
            "Plant_TreeAnima", "Plant_GrassAnima", "Plant_TreeGauranlen", "Plant_MossGauranlen",
            "Plant_PodGauranlen", "Plant_TreePolux", "Plant_TreeHarbinger", "Plant_TreeArchean"
        };

        private static GroundskeeperMod Mod => LoadedModManager.GetMod<GroundskeeperMod>();

        private static OptionsWindow Page(PickleContext ctx)
        {
            ctx.Require(Find.WindowStack.IsOpen<Dialog_ModSettings>(), "the options are not open");
            return Mod.Options;
        }

        private static List<ThingDef> Plants()
        {
            return DefDatabase<ThingDef>.AllDefs.Where(d => d.plant != null).ToList();
        }

        private static bool StartsTicked(ThingDef def)
        {
            return StartingNames.Contains(def.defName) || def.plant?.treeCategory == TreeCategory.Super;
        }

        private static bool Ticked(ThingDef def)
        {
            return GroundskeeperMod.Settings.IsPlantTicked(def.defName, StartsTicked(def));
        }

        private static string Names(IEnumerable<string> names) => string.Join(", ", names.Take(10));

        [When("I open the options of Groundskeeper")]
        public async Task Open(PickleContext ctx)
        {
            await OnMain(() => Find.WindowStack.Add(new Dialog_ModSettings(Mod)));

            // Let the page draw.
            await ctx.WaitFrames(3);
        }

        [When("I type {string} into the plant search")]
        public async Task Type(PickleContext ctx, string text)
        {
            await OnMain(() => Page(ctx).SetSearch(text));
            await ctx.WaitFrames(2);
        }

        [When("I pick the mod {string} in the plant filter")]
        public async Task PickMod(PickleContext ctx, string mod)
        {
            await OnMain(() =>
            {
                OptionsWindow page = Page(ctx);
                if (mod == "GK_AllMods".Translate().ToString())
                {
                    page.SetMod(null);
                    return;
                }

                ctx.Require(page.ModNames.Contains(mod), $"the mod menu has no \"{mod}\", only: {Names(page.ModNames)}");
                page.SetMod(mod);
            });
            await ctx.WaitFrames(2);
        }

        private static async Task SetTick(PickleContext ctx, string defName, bool ticked)
        {
            await OnMain(() =>
            {
                OptionsWindow page = Page(ctx);
                PlantRow row = page.ShownRows.FirstOrDefault(r => r.Def.defName == defName);
                ctx.Require(row != null, $"the list shows no \"{defName}\"");
                page.SetTicked(row, ticked);
            });
            await ctx.WaitFrames(2);
        }

        [When("I tick {string} in the options")]
        public Task Tick(PickleContext ctx, string defName) => SetTick(ctx, defName, true);

        [When("I untick {string} in the options")]
        public Task Untick(PickleContext ctx, string defName) => SetTick(ctx, defName, false);

        [When("I switch {string} {word} in the options")]
        public async Task Switch(PickleContext ctx, string label, string state)
        {
            await OnMain(() =>
            {
                ctx.Require(state == "on" || state == "off", $"\"{state}\" is neither on nor off");
                OptionsWindow page = Page(ctx);
                if (label == "GK_OnlyTicked".Translate().ToString())
                {
                    page.SetOnlyTicked(state == "on");
                    return;
                }

                page.SetSwitch(SwitchCalled(ctx, label), state == "on");
            });
            await ctx.WaitFrames(2);
        }

        private static OptionSwitch SwitchCalled(PickleContext ctx, string label)
        {
            OptionSwitch option = OptionsWindow.Switches.FirstOrDefault(s => s.LabelKey.Translate().ToString() == label);
            ctx.Require(option != null, $"the options have no switch \"{label}\"");
            return option;
        }

        [Then("the options show the switch {string} as {word}")]
        public Task ShowsSwitch(PickleContext ctx, string label, string state)
        {
            return OnMain(() =>
            {
                ctx.Require(state == "on" || state == "off", $"\"{state}\" is neither on nor off");
                bool on = Page(ctx).IsOn(SwitchCalled(ctx, label));
                ctx.Assert(on == (state == "on"), $"the switch \"{label}\" is {(on ? "on" : "off")}");
            });
        }

        [When("I press Return to Default in the options")]
        public async Task PressReturnToDefault(PickleContext ctx)
        {
            await OnMain(() => Page(ctx).ReturnToDefault());
            await ctx.WaitFrames(2);
        }

        [Then("the options list every plant in the game, each with its mod")]
        public Task ListsEveryPlant(PickleContext ctx)
        {
            return OnMain(() =>
            {
                IReadOnlyList<PlantRow> rows = Page(ctx).ShownRows;
                var listed = new HashSet<ThingDef>(rows.Select(r => r.Def));
                List<string> missing = Plants().Where(d => !listed.Contains(d)).Select(d => d.defName).ToList();
                ctx.Assert(missing.Count == 0, $"{missing.Count} plant(s) are not listed: {Names(missing)}");
                ctx.Assert(rows.Count == Plants().Count, $"{rows.Count} rows for {Plants().Count} plants");

                List<string> wrongMod = rows.Where(r => r.Mod.NullOrEmpty() || r.Mod != r.Def.modContentPack?.Name)
                    .Select(r => r.Def.defName).ToList();
                ctx.Assert(wrongMod.Count == 0, $"{wrongMod.Count} row(s) lack their mod: {Names(wrongMod)}");
            });
        }

        [Then("the ticked plants are exactly the starting plants in this game")]
        public Task TickedAreStartingPlants(PickleContext ctx)
        {
            return OnMain(() =>
            {
                OptionsWindow page = Page(ctx);
                var ticked = new HashSet<string>(page.AllRows.Where(page.IsTicked).Select(r => r.Def.defName));
                List<string> expected = Plants().Where(StartsTicked).Select(d => d.defName).ToList();
                ctx.Assert(ticked.SetEquals(expected),
                    $"ticked: {Names(ticked)}; expected: {Names(expected)}");
            });
        }

        [Then("the ticked count matches the ticked plants")]
        public Task CountMatches(PickleContext ctx)
        {
            return OnMain(() =>
            {
                int shown = Page(ctx).TickedCount;
                int ticked = Plants().Count(Ticked);
                ctx.Assert(shown == ticked, $"the page counts {shown} ticked; {ticked} plants are");
            });
        }

        [Then("the shown plants include {string}")]
        public Task Includes(PickleContext ctx, string defName)
        {
            return OnMain(() => ctx.Assert(Page(ctx).ShownRows.Any(r => r.Def.defName == defName), $"{defName} is not shown"));
        }

        [Then("the shown plants do not include {string}")]
        public Task DoesNotInclude(PickleContext ctx, string defName)
        {
            return OnMain(() => ctx.Assert(Page(ctx).ShownRows.All(r => r.Def.defName != defName), $"{defName} is shown"));
        }

        [Then("the shown plants are exactly the ticked ones")]
        public Task ShownAreTicked(PickleContext ctx)
        {
            return OnMain(() =>
            {
                var shown = new HashSet<string>(Page(ctx).ShownRows.Select(r => r.Def.defName));
                List<string> ticked = Plants().Where(Ticked).Select(d => d.defName).ToList();
                ctx.Assert(shown.SetEquals(ticked), $"shown: {Names(shown)}; ticked: {Names(ticked)}");
            });
        }

        [Then("every shown plant has {string} in its name")]
        public Task EveryNameHas(PickleContext ctx, string text)
        {
            return OnMain(() =>
            {
                IReadOnlyList<PlantRow> rows = Page(ctx).ShownRows;
                ctx.Require(rows.Count > 0, "no plants are shown");
                List<string> wrong = rows.Where(r => r.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) < 0)
                    .Select(r => r.Name).ToList();
                ctx.Assert(wrong.Count == 0, $"without \"{text}\": {Names(wrong)}");
            });
        }

        [Then("every shown plant is from the mod {string}")]
        public Task EveryModIs(PickleContext ctx, string mod)
        {
            return OnMain(() =>
            {
                IReadOnlyList<PlantRow> rows = Page(ctx).ShownRows;
                ctx.Require(rows.Count > 0, "no plants are shown");
                List<string> wrong = rows.Where(r => r.Mod != mod).Select(r => $"{r.Name} ({r.Mod})").ToList();
                ctx.Assert(wrong.Count == 0, $"from another mod: {Names(wrong)}");
            });
        }

        [Then("no plants are shown and the list says {string}")]
        public Task NoPlants(PickleContext ctx, string text)
        {
            return OnMain(() =>
            {
                int count = Page(ctx).ShownRows.Count;
                ctx.Assert(count == 0, $"{count} plants are shown");
                ctx.Assert("GK_NoPlants".Translate().ToString() == text, $"the list says \"{"GK_NoPlants".Translate()}\"");
            });
        }

        /// <summary>A tick for a plant the game doesn't have, as one left by a mod that was removed.</summary>
        [When("the options list the missing plant {string} as ticked")]
        public Task TickMissing(PickleContext ctx, string defName)
        {
            return OnMain(() =>
            {
                ctx.Require(DefDatabase<ThingDef>.GetNamedSilentFail(defName) == null, $"{defName} is in the game");
                GroundskeeperMod.Settings.SetPlantTicked(defName, true, false);
            });
        }

        /// <summary>
        /// Writes and reads through the game's own mod settings methods, under a name of its own, so that the
        /// player's settings file is left alone.
        /// </summary>
        [When("the options are written to disk and read back as at a game start")]
        public Task WriteAndReadBack(PickleContext ctx)
        {
            return OnMain(() =>
            {
                const string Folder = "GroundskeeperTests";
                string handle = "Reload" + Guid.NewGuid().ToString("N");
                string path = Path.Combine(GenFilePaths.ConfigFolderPath,
                    GenText.SanitizeFilename($"Mod_{Folder}_{handle}.xml"));
                try
                {
                    LoadedModManager.WriteModSettings(Folder, handle, GroundskeeperMod.Settings);
                    ctx.Require(File.Exists(path), $"the game did not write {path}");
                    GroundskeeperMod.Settings = LoadedModManager.ReadModSettings<GroundskeeperSettings>(Folder, handle);
                }
                finally
                {
                    File.Delete(path);
                }
            });
        }

        [Then("the options still list the plant {string} as ticked")]
        public Task StillTicked(PickleContext ctx, string defName)
        {
            return OnMain(() =>
            {
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
                bool startingValue = def != null && StartsTicked(def);
                ctx.Assert(GroundskeeperMod.Settings.IsPlantTicked(defName, startingValue), $"{defName} is not ticked");
            });
        }
    }
}
