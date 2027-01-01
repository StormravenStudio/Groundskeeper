using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using RimWorks.Pickle;
using UnityEngine;
using Verse;
using static Groundskeeper.Steps.Harness;

namespace Groundskeeper.Steps
{
    /// <summary>
    /// The steps every feature file shares. Scenarios load the master save with Pickle's stock
    /// 'the save ... is loaded', between the two master steps here.
    /// </summary>
    [PickleSteps]
    public class CommonSteps
    {
        /// <summary>The trial load runs once per game session.</summary>
        private static bool trialLoadPassed;

        /// <summary>The player's own settings while a scenario runs on fresh ones.</summary>
        private static GroundskeeperSettings ownSettings;

        /// <summary>What one scenario remembers between these steps.</summary>
        private sealed class Noted
        {
            public DateTime? WriteTimeUtc;
        }

        private static readonly ConditionalWeakTable<PickleContext, Noted> States = new ConditionalWeakTable<PickleContext, Noted>();

        [AfterScenario]
        public Task PutBackAfterwards(PickleContext ctx)
        {
            return OnMain(() =>
            {
                if (ownSettings != null)
                {
                    GroundskeeperMod.Settings = ownSettings;
                    ownSettings = null;
                }

                if (Current.ProgramState == ProgramState.Playing)
                {
                    Find.TickManager.CurTimeSpeed = TimeSpeed.Paused;
                }
            });
        }

        // ====================================================================================
        // Options
        // ====================================================================================

        /// <summary>
        /// Swaps in fresh settings in memory and clears the options page's search and filters, which an
        /// earlier scenario can leave set. The settings file is never written.
        /// </summary>
        [Given("the mod's options are at their starting values")]
        public Task StartingOptions(PickleContext ctx)
        {
            return OnMain(() =>
            {
                ownSettings = ownSettings ?? GroundskeeperMod.Settings;
                GroundskeeperMod.Settings = new GroundskeeperSettings();
                LoadedModManager.GetMod<GroundskeeperMod>().Options.Reset();
            });
        }

        // ====================================================================================
        // The master test save
        // ====================================================================================

        [Given("the master test save {string} is up to date", TimeoutSeconds = 600)]
        public async Task MasterIsUpToDate(PickleContext ctx, string name)
        {
            RequireMasterName(ctx, name);
            MasterSave.Env env = await OnMain(() => MasterSave.Locate(ctx));

            string reason = MasterSave.RebuildReason(env);
            bool built = false;
            if (reason != null)
            {
                await MasterSave.Build(ctx, env, reason);
                built = true;
            }

            if (built || !trialLoadPassed)
            {
                List<string> problems = await MasterSave.TrialLoad(ctx, env, "master-trial-load-1");
                if (problems.Count > 0 && !built)
                {
                    ctx.Attach("master-trial-load-1", string.Join("\n", problems));
                    await MasterSave.Build(ctx, env, "the trial load was not clean");
                    problems = await MasterSave.TrialLoad(ctx, env, "master-trial-load-2");
                }

                ctx.Require(problems.Count == 0, $"the master test save {env.RwsPath} does not load cleanly:\n" + string.Join("\n", problems.Take(20)));
                trialLoadPassed = true;
            }

            States.GetOrCreateValue(ctx).WriteTimeUtc = File.GetLastWriteTimeUtc(env.RwsPath);

            string listProblem = await OnMain(MasterSave.RefreshFixtureList);
            ctx.Require(listProblem == null, listProblem);

            // Capture the log of the stock load step that runs next; closed by the map check.
            await OnMain(LogCapture.Start);
        }

        [Given("the loaded map matches the master test map definition", TimeoutSeconds = 60)]
        public async Task LoadedMapMatches(PickleContext ctx)
        {
            await OnMain(() =>
            {
                bool wasCapturing = LogCapture.IsCapturing;
                List<LogLine> logged = LogCapture.Stop();
                ctx.Require(wasCapturing, "the master load's log was not being captured; run 'the master test save ... is up to date' just before loading it");
                List<string> failing = LogRule.Check(ctx, "master-load", logged);
                ctx.Require(failing.Count == 0, "loading the master test save logged errors or warnings:\n" + string.Join("\n", failing.Take(20)));
            });

            // The storyteller's comps come back on every load.
            await MasterBuild.QuietWhenInControl(ctx);

            await OnMain(() =>
            {
                List<string> problems = MasterBuild.CheckMap(RequireMap(ctx));
                ctx.Require(problems.Count == 0, "the loaded map does not match the master test map definition:\n" + string.Join("\n", problems));
            });
        }

        [Then("the master test save {string} was not changed")]
        public async Task MasterNotChanged(PickleContext ctx, string name)
        {
            RequireMasterName(ctx, name);
            MasterSave.Env env = await OnMain(() => MasterSave.Locate(ctx));
            ctx.Require(File.Exists(env.StampPath), $"the master's stamp {env.StampPath} is missing");
            ctx.Assert(File.Exists(env.RwsPath), $"the master test save {env.RwsPath} is gone");
            ctx.Assert(MasterMap.FileSha256(env.RwsPath) == MasterStamp.Read(env.StampPath).RwsSha256, $"the master test save {env.RwsPath} was changed");

            Noted noted = States.GetOrCreateValue(ctx);
            if (noted.WriteTimeUtc.HasValue)
            {
                ctx.Assert(File.GetLastWriteTimeUtc(env.RwsPath) == noted.WriteTimeUtc.Value,
                    $"the master test save {env.RwsPath} was written to during the scenario");
            }
        }

        private static void RequireMasterName(PickleContext ctx, string name)
        {
            ctx.Require(name == MasterMap.Name, $"this mod has one master test save, \"{MasterMap.Name}\"; \"{name}\" is not it");
        }

        // ====================================================================================
        // Save and reload
        // ====================================================================================

        /// <summary>Saves the game under a scenario name and loads it back; the master is not touched.</summary>
        [When("I save and reload the game", TimeoutSeconds = 300)]
        public Task SaveAndReload(PickleContext ctx) => SaveAndLoadBack(ctx, null);

        /// <summary>The same, with <paramref name="change"/> run on the save file between the two.</summary>
        internal static async Task SaveAndLoadBack(PickleContext ctx, Action<string> change)
        {
            MasterSave.Env env = await OnMain(() => MasterSave.Locate(ctx));
            string saveName = "GroundskeeperTests-reload-" + Guid.NewGuid().ToString("N");
            string path = await OnMain(() =>
            {
                RequireMap(ctx);
                return GenFilePaths.FilePathForSavedGame(saveName);
            });
            ctx.Require(!MasterMap.IsUnder(path, env.FixturesDir), $"refusing to save a scenario into the fixtures folder: {path}");

            try
            {
                await OnMain(LogCapture.Start);
                string problem = null;
                List<LogLine> logged;
                try
                {
                    await OnMain(() => GameDataSaveLoader.SaveGame(saveName));
                    bool saved = await PollUntil(ctx, () => File.Exists(path) && !LongEventHandler.AnyEventNowOrWaiting, MasterSave.SaveTimeoutSeconds);
                    ctx.Require(saved, $"the game did not write the scenario's save {path}");
                    change?.Invoke(path);
                    problem = await MasterSave.LoadSave(ctx, saveName);
                }
                finally
                {
                    logged = await OnMain(LogCapture.Stop);
                }

                ctx.Require(problem == null, $"loading the scenario's save back failed: {problem}");
                List<string> failing = await OnMain(() => LogRule.Check(ctx, "save-and-reload", logged));
                ctx.Assert(failing.Count == 0, "saving and reloading logged errors or warnings:\n" + string.Join("\n", failing.Take(20)));
            }
            finally
            {
                MasterSave.DeleteIfExists(path);
            }
        }

        // ====================================================================================
        // Time
        // ====================================================================================

        /// <summary>Runs the game for real ticks, paused or not, letting frames draw between chunks.</summary>
        [When("the game runs for {int} ticks", TimeoutSeconds = 300)]
        public async Task GameRuns(PickleContext ctx, int ticks)
        {
            const int TicksPerChunk = 60;
            ctx.Require(ticks > 0, "the number of ticks must be above 0");
            int target = await OnMain(() =>
            {
                RequireMap(ctx);
                return Find.TickManager.TicksGame + ticks;
            });

            while (!await OnMain(() =>
            {
                for (int i = 0; i < TicksPerChunk && Find.TickManager.TicksGame < target; i++)
                {
                    TickOnce();
                }

                return Find.TickManager.TicksGame >= target;
            }))
            {
                await ctx.WaitFrames(1);
            }

            // One drawn frame after the last tick, for anything painted from the new state.
            await ctx.WaitFrames(1);
        }

        // ====================================================================================
        // Load checks
        // ====================================================================================

        /// <summary>Pickle's stock field step, for a defName that more than one def type uses.</summary>
        [Then("def {string} of type {string} field {string} is {string}")]
        public Task TypedDefField(PickleContext ctx, string defName, string typeName, string fieldName, string expected)
        {
            return OnMain(() =>
            {
                Type type = GenTypes.GetTypeInAnyAssembly(typeName);
                ctx.Require(type != null && typeof(Def).IsAssignableFrom(type), $"there is no def type \"{typeName}\"");
                Def def = GenDefDatabase.GetDefSilentFail(type, defName, false);
                ctx.Require(def != null, $"there is no {typeName} \"{defName}\"");
                FieldInfo field = def.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                ctx.Require(field != null, $"{typeName} has no field \"{fieldName}\"");
                string actual = Convert.ToString(field.GetValue(def), CultureInfo.InvariantCulture);
                ctx.Assert(string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase),
                    $"{typeName} \"{defName}\" field \"{fieldName}\" is \"{actual}\", not \"{expected}\"");
            });
        }

        [Then("the texture {string} exists")]
        public Task TextureExists(PickleContext ctx, string path)
        {
            return OnMain(() => ctx.Assert(ContentFinder<Texture2D>.Get(path, false) != null, $"no texture at \"{path}\""));
        }

        /// <summary>Searches the English texts the game loaded from this mod's Keyed files.</summary>
        [Then("Groundskeeper has a translated text containing {string}")]
        public Task TranslatedTextContaining(PickleContext ctx, string text)
        {
            return OnMain(() =>
            {
                string root = MasterSave.Locate(ctx).FixturesDir;
                root = Path.GetDirectoryName(Path.GetDirectoryName(root));
                LanguageDatabase.defaultLanguage.LoadData();
                List<string> own = LanguageDatabase.defaultLanguage.keyedReplacements.Values
                    .Where(r => !r.isPlaceholder && r.fileSourceFullPath != null && MasterMap.IsUnder(r.fileSourceFullPath, root))
                    .Select(r => r.value)
                    .ToList();
                ctx.Require(own.Count > 0, $"the game loaded no English Keyed text from {root}");
                ctx.Assert(own.Any(v => v.Contains(text)), $"none of the mod's {own.Count} texts contains \"{text}\"");
            });
        }

        [Then("no warnings involving Groundskeeper were logged while the game started")]
        public Task NoOwnStartupWarnings(PickleContext ctx)
        {
            return OnMain(() =>
            {
                if (StartupLogSnapshot.StartupLines == null)
                {
                    StartupLogSnapshot.Take();
                }

                List<string> failing = LogRule.Check(ctx, "startup", StartupLogSnapshot.StartupLines);
                ctx.Assert(failing.Count == 0, "logged while the game started:\n" + string.Join("\n", failing));
            });
        }
    }
}
