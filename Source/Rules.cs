using System;

namespace Groundskeeper
{
    /// <summary>What lies on a cell and is to be cleared away.</summary>
    [Flags]
    public enum Layers
    {
        None = 0,
        Snow = 1,
        Sand = 2,
        Both = Snow | Sand
    }

    /// <summary>
    /// The mod's decisions, on plain values: no map, no Defs, no Find. The game-facing classes look the values
    /// up and call these, and the rule tests call them without opening the game.
    /// </summary>
    public static class Rules
    {
        /// <summary>The depth from which the game's own snow clearing bothers with a cell.</summary>
        private const float MinDepth = 0.2f;

        /// <summary>How long the game leaves filth alone after it was last added to.</summary>
        private const int FilthAgeTicks = 600;

        /// <summary>How long the lists of what needs clearing are good for.</summary>
        private const int ListLifeTicks = 250;

        /// <summary>A plant that must not be cut because of the area (FR-012).</summary>
        public static bool PlantIsLeftAlone(bool kindTicked, bool preventCutting, bool inGrowingZoneOrPlanter)
        {
            return kindTicked || preventCutting || inGrowingZoneOrPlanter;
        }

        /// <summary>Is a plant in the area to be cut? Trees have their own switch.</summary>
        public static bool PlantIsWanted(bool isTree, bool clearPlants, bool clearTrees, bool leftAlone,
            bool markedForExtraction)
        {
            bool switchedOn = isTree ? clearTrees : clearPlants;
            return switchedOn && !leftAlone && !markedForExtraction;
        }

        /// <summary>Is a thing in the area to be carried off?</summary>
        public static bool ChunkIsWanted(bool clearChunks, bool isRockChunk, bool inAcceptingStorage)
        {
            return clearChunks && isRockChunk && !inAcceptingStorage;
        }

        /// <summary>
        /// Which layers to take off a cell. Only switched-on layers count: one of them has to be deep enough,
        /// and then every switched-on layer lying there goes, a thin one too.
        /// </summary>
        public static Layers LayersToClear(float snowDepth, float sandDepth, bool clearSnow, bool clearSand)
        {
            float snow = clearSnow ? snowDepth : 0f;
            float sand = clearSand ? sandDepth : 0f;
            if (snow < MinDepth && sand < MinDepth)
            {
                return Layers.None;
            }

            return (snow > 0f ? Layers.Snow : Layers.None) | (sand > 0f ? Layers.Sand : Layers.None);
        }

        /// <summary>Is filth in the area to be cleaned? The home area is left to the game's own cleaning.</summary>
        public static bool FilthIsWanted(bool keepClean, bool inHomeArea, int ticksSinceLastAddedTo)
        {
            return keepClean && !inHomeArea && ticksSinceLastAddedTo >= FilthAgeTicks;
        }

        /// <summary>Do the lists of what needs clearing have to be rebuilt?</summary>
        public static bool ListsAreStale(int ticksNow, int ticksAtLastRebuild, bool somethingChanged)
        {
            return somethingChanged || ticksNow - ticksAtLastRebuild >= ListLifeTicks;
        }
    }
}
