using System.Collections.Generic;
using Verse;

namespace Groundskeeper
{
    /// <summary>
    /// The player's switches and plant list, one set for the whole game. Everything is changed through here,
    /// so that <see cref="Version"/> notices.
    /// </summary>
    public class GroundskeeperSettings : ModSettings
    {
        private bool clearPlants = true;
        private bool clearTrees = true;
        private bool clearChunks = true;
        private bool clearSand = true;
        private bool clearSnow = true;
        private bool keepClean;

        /// <summary>The ticks and unticks that differ from the starting list, by Def name.</summary>
        private Dictionary<string, bool> plantChanges = new Dictionary<string, bool>();

        /// <summary>Goes up with every change, so the maps rebuild their lists straight away. Not saved.</summary>
        public int Version { get; private set; }

        public bool ClearPlants
        {
            get => clearPlants;
            set => Change(ref clearPlants, value);
        }

        public bool ClearTrees
        {
            get => clearTrees;
            set => Change(ref clearTrees, value);
        }

        public bool ClearChunks
        {
            get => clearChunks;
            set => Change(ref clearChunks, value);
        }

        public bool ClearSand
        {
            get => clearSand;
            set => Change(ref clearSand, value);
        }

        public bool ClearSnow
        {
            get => clearSnow;
            set => Change(ref clearSnow, value);
        }

        public bool KeepClean
        {
            get => keepClean;
            set => Change(ref keepClean, value);
        }

        public IReadOnlyDictionary<string, bool> PlantChanges => plantChanges;

        /// <summary>Is the plant ticked, that is, left alone by the area?</summary>
        public bool IsPlantTicked(string defName, bool startingValue)
        {
            return PlantList.IsTicked(defName, startingValue, plantChanges);
        }

        public void SetPlantTicked(string defName, bool ticked, bool startingValue)
        {
            if (IsPlantTicked(defName, startingValue) == ticked)
            {
                return;
            }

            PlantList.Set(defName, ticked, startingValue, plantChanges);
            Version++;
        }

        /// <summary>The switches and the plant list as they come. The maps' areas stay as they are.</summary>
        public void ReturnToDefault()
        {
            clearPlants = true;
            clearTrees = true;
            clearChunks = true;
            clearSand = true;
            clearSnow = true;
            keepClean = false;
            PlantList.Reset(plantChanges);
            Version++;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref clearPlants, "clearPlants", true);
            Scribe_Values.Look(ref clearTrees, "clearTrees", true);
            Scribe_Values.Look(ref clearChunks, "clearChunks", true);
            Scribe_Values.Look(ref clearSand, "clearSand", true);
            Scribe_Values.Look(ref clearSnow, "clearSnow", true);
            Scribe_Values.Look(ref keepClean, "keepClean", false);
            Scribe_Collections.Look(ref plantChanges, "plantChanges", LookMode.Value, LookMode.Value);

            if (Scribe.mode == LoadSaveMode.PostLoadInit && plantChanges == null)
            {
                plantChanges = new Dictionary<string, bool>();
            }
        }

        private void Change(ref bool field, bool value)
        {
            if (field != value)
            {
                field = value;
                Version++;
            }
        }
    }
}
