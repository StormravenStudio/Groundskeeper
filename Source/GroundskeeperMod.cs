using System.Runtime.CompilerServices;
using UnityEngine;
using Verse;

// The rule tests call the rules without opening the game.
[assembly: InternalsVisibleTo("RuleTests")]

namespace Groundskeeper
{
    /// <summary>The mod's entry point: loads the settings and shows the options page.</summary>
    public class GroundskeeperMod : Mod
    {
        public static GroundskeeperSettings Settings;

        public readonly OptionsWindow Options = new OptionsWindow();

        public GroundskeeperMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<GroundskeeperSettings>();
        }

        public override string SettingsCategory() => "GK_SettingsCategory".Translate();

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Options.Draw(inRect);
        }

        /// <summary>The game calls this when the page is closed.</summary>
        public override void WriteSettings()
        {
            base.WriteSettings();
            Options.Reset();
        }
    }
}
