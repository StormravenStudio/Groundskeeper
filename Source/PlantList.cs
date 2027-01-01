using System;
using System.Collections.Generic;

namespace Groundskeeper
{
    /// <summary>
    /// The plants to leave alone: the starting list plus what the player changed. The changes are kept by Def
    /// name (true: ticked, false: unticked), so a plant whose mod is missing keeps its tick.
    /// </summary>
    public static class PlantList
    {
        /// <summary>Ticked at the start by name. A name from a DLC that isn't there matches nothing.</summary>
        private static readonly HashSet<string> StartingNames = new HashSet<string>
        {
            "Plant_TreeAnima",      // Royalty
            "Plant_GrassAnima",     // Royalty
            "Plant_TreeGauranlen",  // Ideology
            "Plant_MossGauranlen",  // Ideology
            "Plant_PodGauranlen",   // Ideology
            "Plant_TreePolux",      // Biotech
            "Plant_TreeHarbinger",  // Anomaly
            "Plant_TreeArchean"     // Odyssey
        };

        /// <summary>
        /// Ticked at the start? <paramref name="specialTree"/> is the game's "super" tree category, which also
        /// takes in special trees from other mods.
        /// </summary>
        public static bool IsStartingPlant(string defName, bool specialTree)
        {
            return specialTree || StartingNames.Contains(defName);
        }

        /// <summary>Is the plant ticked now?</summary>
        public static bool IsTicked(string defName, bool startingValue, IReadOnlyDictionary<string, bool> changes)
        {
            return changes.TryGetValue(defName, out bool ticked) ? ticked : startingValue;
        }

        /// <summary>Ticks or unticks a plant. Back at its starting value, nothing is kept for it.</summary>
        public static void Set(string defName, bool ticked, bool startingValue, IDictionary<string, bool> changes)
        {
            if (ticked == startingValue)
            {
                changes.Remove(defName);
            }
            else
            {
                changes[defName] = ticked;
            }
        }

        /// <summary>Back to the starting list.</summary>
        public static void Reset(IDictionary<string, bool> changes)
        {
            changes.Clear();
        }

        /// <summary>
        /// Does the options page show this plant? Search, mod and "Only show ticked" work together. An empty
        /// search and a <paramref name="chosenMod"/> of null ("All mods") narrow nothing.
        /// </summary>
        public static bool Matches(string name, string search, string mod, string chosenMod, bool ticked,
            bool onlyTicked)
        {
            if (onlyTicked && !ticked)
            {
                return false;
            }

            if (chosenMod != null && mod != chosenMod)
            {
                return false;
            }

            return string.IsNullOrEmpty(search) || name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
