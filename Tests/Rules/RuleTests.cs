using System.Collections.Generic;
using System.Linq;
using Groundskeeper;
using Verse;

namespace RuleTests
{
    /// <summary>One test per row of cases.md.</summary>
    public static class GroundskeeperRuleTests
    {
        // Rules.PlantIsLeftAlone

        private static void LeftAlone(bool ticked, bool preventCutting, bool zone, bool expected)
        {
            Check.Equal(expected, Rules.PlantIsLeftAlone(ticked, preventCutting, zone), "left alone");
        }

        [Case("R1")]
        private static void NothingProtectsIt() => LeftAlone(false, false, false, false);

        [Case("R2")]
        private static void Ticked() => LeftAlone(true, false, false, true);

        [Case("R3")]
        private static void PreventCutting() => LeftAlone(false, true, false, true);

        [Case("R4")]
        private static void GrowingZoneOrPlanter() => LeftAlone(false, false, true, true);

        [Case("R5")]
        private static void AllAtOnce() => LeftAlone(true, true, true, true);

        // Rules.PlantIsWanted

        private static void Wanted(bool isTree, bool plants, bool trees, bool leftAlone, bool marked, bool expected)
        {
            Check.Equal(expected, Rules.PlantIsWanted(isTree, plants, trees, leftAlone, marked),
                isTree ? "cut the tree" : "cut the plant");
        }

        [Case("R6")]
        private static void OrdinaryPlant() => Wanted(false, true, true, false, false, true);

        [Case("R7")]
        private static void OrdinaryTree() => Wanted(true, true, true, false, false, true);

        [Case("R8")]
        private static void PlantsSwitchedOff() => Wanted(false, false, true, false, false, false);

        [Case("R9")]
        private static void PlantsSwitchDoesNotStopTrees() => Wanted(true, false, true, false, false, true);

        [Case("R10")]
        private static void TreesSwitchedOff() => Wanted(true, true, false, false, false, false);

        [Case("R11")]
        private static void TreesSwitchDoesNotStopPlants() => Wanted(false, true, false, false, false, true);

        [Case("R12")]
        private static void BothSwitchedOff()
        {
            Wanted(false, false, false, false, false, false);
            Wanted(true, false, false, false, false, false);
        }

        [Case("R13")]
        private static void LeftAloneIsNotCut()
        {
            Wanted(false, true, true, true, false, false);
            Wanted(true, true, true, true, false, false);
        }

        [Case("R14")]
        private static void TreeToBeMoved() => Wanted(true, true, true, false, true, false);

        // Rules.ChunkIsWanted

        private static void Chunk(bool on, bool rock, bool stored, bool expected)
        {
            Check.Equal(expected, Rules.ChunkIsWanted(on, rock, stored), "carry it off");
        }

        [Case("R15")]
        private static void LooseRockChunk() => Chunk(true, true, false, true);

        [Case("R16")]
        private static void RocksSwitchedOff() => Chunk(false, true, false, false);

        [Case("R17")]
        private static void NotARockChunk() => Chunk(true, false, false, false);

        [Case("R18")]
        private static void AlreadyStored() => Chunk(true, true, true, false);

        // Rules.LayersToClear

        private static void ClearLayers(float snow, float sand, bool snowOn, bool sandOn, Layers expected)
        {
            Check.Equal(expected, Rules.LayersToClear(snow, sand, snowOn, sandOn),
                $"snow {snow} ({(snowOn ? "on" : "off")}), sand {sand} ({(sandOn ? "on" : "off")})");
        }

        [Case("R19")]
        private static void BareGround() => ClearLayers(0f, 0f, true, true, Layers.None);

        [Case("R20")]
        private static void ThinDusting() => ClearLayers(0.19f, 0.19f, true, true, Layers.None);

        [Case("R21")]
        private static void SnowAtTheThreshold() => ClearLayers(0.2f, 0f, true, true, Layers.Snow);

        [Case("R22")]
        private static void SandAtTheThreshold() => ClearLayers(0f, 0.2f, true, true, Layers.Sand);

        [Case("R23")]
        private static void BothDeep() => ClearLayers(1f, 1f, true, true, Layers.Both);

        [Case("R24")]
        private static void BothAtTheThreshold() => ClearLayers(0.2f, 0.2f, true, true, Layers.Both);

        [Case("R25")]
        private static void DeepSnowThinSand() => ClearLayers(1f, 0.19f, true, true, Layers.Both);

        [Case("R26")]
        private static void ThinSnowDeepSand() => ClearLayers(0.19f, 1f, true, true, Layers.Both);

        [Case("R27")]
        private static void SnowSwitchedOff() => ClearLayers(1f, 1f, false, true, Layers.Sand);

        [Case("R28")]
        private static void SandSwitchedOff() => ClearLayers(1f, 1f, true, false, Layers.Snow);

        [Case("R29")]
        private static void SnowAndSandSwitchedOff() => ClearLayers(1f, 1f, false, false, Layers.None);

        [Case("R30")]
        private static void OnlyTheSwitchedOffLayerIsDeep()
        {
            ClearLayers(1f, 0f, false, true, Layers.None);
            ClearLayers(0f, 1f, true, false, Layers.None);
            ClearLayers(0.19f, 1f, true, false, Layers.None);
        }

        // Rules.FilthIsWanted

        private static void Filth(bool on, bool home, int ticks, bool expected)
        {
            Check.Equal(expected, Rules.FilthIsWanted(on, home, ticks), $"clean it at {ticks} ticks");
        }

        [Case("R31")]
        private static void OldEnough() => Filth(true, false, 600, true);

        [Case("R32")]
        private static void JustTooFresh() => Filth(true, false, 599, false);

        [Case("R33")]
        private static void JustLanded() => Filth(true, false, 0, false);

        [Case("R34")]
        private static void VeryOld() => Filth(true, false, 600000, true);

        [Case("R35")]
        private static void CleaningSwitchedOff()
        {
            Filth(false, false, 600, false);
            Filth(false, false, 600000, false);
        }

        [Case("R36")]
        private static void HomeArea()
        {
            Filth(true, true, 600, false);
            Filth(true, true, 600000, false);
        }

        // Rules.ListsAreStale

        private static void Stale(int now, int last, bool changed, bool expected)
        {
            Check.Equal(expected, Rules.ListsAreStale(now, last, changed), "rebuild");
        }

        [Case("R37")]
        private static void JustRebuilt() => Stale(1000, 1000, false, false);

        [Case("R38")]
        private static void JustUnderTheLimit() => Stale(1249, 1000, false, false);

        [Case("R39")]
        private static void AtTheLimit() => Stale(1250, 1000, false, true);

        [Case("R40")]
        private static void LongPast() => Stale(61000, 1000, false, true);

        [Case("R41")]
        private static void SomethingChanged() => Stale(1000, 1000, true, true);

        // DropRing.Cells

        /// <summary>The ring, after checking what every row expects of it.</summary>
        private static HashSet<IntVec3> Ring(int width, int height, params IntVec3[] marked)
        {
            List<IntVec3> ring = DropRing.Cells(marked, width, height, 10);
            HashSet<IntVec3> cells = new HashSet<IntVec3>(ring);
            Check.Equal(cells.Count, ring.Count, "no cell twice");
            Check.True(!marked.Any(cells.Contains), "no marked cell in the ring");
            Check.True(ring.All(c => c.x >= 0 && c.z >= 0 && c.x < width && c.z < height), "no cell off the map");
            return cells;
        }

        private static IntVec3 Cell(int x, int z) => new IntVec3(x, 0, z);

        private static IntVec3[] Block(int from, int size)
        {
            return Enumerable.Range(from, size)
                .SelectMany(x => Enumerable.Range(from, size).Select(z => Cell(x, z)))
                .ToArray();
        }

        [Case("R42")]
        private static void OneCellInTheMiddle()
        {
            HashSet<IntVec3> ring = Ring(250, 250, Cell(100, 100));
            Check.Equal(440, ring.Count, "cells");
            Check.True(ring.Contains(Cell(110, 100)), "has (110, 100)");
            Check.True(ring.Contains(Cell(100, 90)), "has (100, 90)");
            Check.True(ring.Contains(Cell(110, 110)), "has (110, 110)");
            Check.True(!ring.Contains(Cell(111, 100)), "has no (111, 100)");
            Check.True(!ring.Contains(Cell(111, 110)), "has no (111, 110)");
        }

        [Case("R43")]
        private static void MapCorners()
        {
            Check.Equal(120, Ring(250, 250, Cell(0, 0)).Count, "cells at (0, 0)");
            Check.Equal(120, Ring(250, 250, Cell(249, 249)).Count, "cells at (249, 249)");
        }

        [Case("R44")]
        private static void MapEdge() => Check.Equal(230, Ring(250, 250, Cell(0, 50)).Count, "cells");

        [Case("R45")]
        private static void NarrowMap() => Check.Equal(104, Ring(5, 50, Cell(2, 25)).Count, "cells");

        [Case("R46")]
        private static void TwoCellsSideBySide()
        {
            Check.Equal(460, Ring(250, 250, Cell(100, 100), Cell(101, 100)).Count, "cells");
        }

        [Case("R47")]
        private static void ThreeByThreeBlock() => Check.Equal(520, Ring(250, 250, Block(100, 3)).Count, "cells");

        [Case("R48")]
        private static void HoleInTheArea()
        {
            IntVec3 hole = Cell(101, 101);
            HashSet<IntVec3> ring = Ring(250, 250, Block(100, 3).Where(c => c != hole).ToArray());
            Check.Equal(521, ring.Count, "cells");
            Check.True(ring.Contains(hole), "has the hole");
        }

        [Case("R49")]
        private static void TwoPatchesFarApart()
        {
            Check.Equal(880, Ring(250, 250, Cell(50, 50), Cell(150, 150)).Count, "cells");
        }

        [Case("R50")]
        private static void SmallMap() => Check.Equal(24, Ring(5, 5, Cell(2, 2)).Count, "cells");

        [Case("R51")]
        private static void WholeMapMarked() => Check.Equal(0, Ring(20, 20, Block(0, 20)).Count, "cells");

        [Case("R52")]
        private static void NothingMarked() => Check.Equal(0, Ring(250, 250).Count, "cells");

        // PlantList.IsStartingPlant

        private static void Starting(string defName, bool specialTree, bool expected)
        {
            Check.Equal(expected, PlantList.IsStartingPlant(defName, specialTree), defName + " ticked at the start");
        }

        [Case("R53")]
        private static void TheEightByName()
        {
            foreach (string name in new[]
                     {
                         "Plant_TreeAnima", "Plant_GrassAnima", "Plant_TreeGauranlen", "Plant_MossGauranlen",
                         "Plant_PodGauranlen", "Plant_TreePolux", "Plant_TreeHarbinger", "Plant_TreeArchean"
                     })
            {
                Starting(name, false, true);
            }
        }

        [Case("R54")]
        private static void AnotherModsSpecialTree() => Starting("GK_Test_OtherTree", true, true);

        [Case("R55")]
        private static void EverythingElse()
        {
            Starting("Plant_Grass", false, false);
            Starting("Plant_TreeOak", false, false);
            Starting("ChoppedStump", false, false);
        }

        // PlantList.IsTicked / Set / Reset

        [Case("R56")]
        private static void NoChange()
        {
            var changes = new Dictionary<string, bool>();
            Check.Equal(true, PlantList.IsTicked("A", true, changes), "ticked with starting value true");
            Check.Equal(false, PlantList.IsTicked("A", false, changes), "ticked with starting value false");
        }

        [Case("R57")]
        private static void Tick()
        {
            var changes = new Dictionary<string, bool>();
            PlantList.Set("A", true, false, changes);
            Check.Equal(true, PlantList.IsTicked("A", false, changes), "ticked");
            Check.Equal(1, changes.Count, "changes kept");
        }

        [Case("R58")]
        private static void UntickAStartingPlant()
        {
            var changes = new Dictionary<string, bool>();
            PlantList.Set("A", false, true, changes);
            Check.Equal(false, PlantList.IsTicked("A", true, changes), "ticked");
            Check.Equal(1, changes.Count, "changes kept");
        }

        [Case("R59")]
        private static void BackToTheStart()
        {
            var changes = new Dictionary<string, bool>();
            PlantList.Set("A", true, false, changes);
            PlantList.Set("A", false, false, changes);
            Check.Equal(false, PlantList.IsTicked("A", false, changes), "ticked, starting value false");
            Check.Equal(0, changes.Count, "changes kept");

            PlantList.Set("B", false, true, changes);
            PlantList.Set("B", true, true, changes);
            Check.Equal(true, PlantList.IsTicked("B", true, changes), "ticked, starting value true");
            Check.Equal(0, changes.Count, "changes kept");
        }

        [Case("R60")]
        private static void ResetThePlantList()
        {
            var changes = new Dictionary<string, bool>();
            PlantList.Set("Extra", true, false, changes);
            PlantList.Set("Starting", false, true, changes);
            PlantList.Reset(changes);
            Check.Equal(false, PlantList.IsTicked("Extra", false, changes), "extra tick");
            Check.Equal(true, PlantList.IsTicked("Starting", true, changes), "starting plant");
            Check.Equal(0, changes.Count, "changes left");
        }

        [Case("R61")]
        private static void PlantThatIsNotInTheGame()
        {
            var changes = new Dictionary<string, bool>();
            PlantList.Set("GK_Test_GonePlant", true, false, changes);
            PlantList.Set("Plant_Grass", true, false, changes);
            PlantList.Set("Plant_Grass", false, false, changes);
            PlantList.Set("Plant_TreeAnima", false, true, changes);
            Check.Equal(true, PlantList.IsTicked("GK_Test_GonePlant", false, changes), "ticked");
            Check.True(changes.ContainsKey("GK_Test_GonePlant"), "still kept");
        }

        // PlantList.Matches

        private static void Matches(bool expected, string search = "", string chosenMod = null, bool ticked = false,
            bool onlyTicked = false, string name = "anima tree")
        {
            Check.Equal(expected, PlantList.Matches(name, search, "Royalty", chosenMod, ticked, onlyTicked),
                $"\"{name}\" shown (search \"{search}\", mod {chosenMod ?? "all"}, ticked {ticked}, only {onlyTicked})");
        }

        [Case("R62")]
        private static void NothingNarrows() => Matches(true);

        [Case("R63")]
        private static void PartOfTheName() => Matches(true, "ima tr");

        [Case("R64")]
        private static void Capitals()
        {
            Matches(true, "ANIMA");
            Matches(true, "anima", name: "Anima Tree");
        }

        [Case("R65")]
        private static void NoMatch() => Matches(false, "oak");

        [Case("R66")]
        private static void SearchIsByNameOnly() => Matches(false, "royal");

        [Case("R67")]
        private static void ChosenMod()
        {
            Matches(true, chosenMod: "Royalty");
            Matches(false, chosenMod: "Core");
        }

        [Case("R68")]
        private static void OnlyShowTicked()
        {
            Matches(true, ticked: true, onlyTicked: true);
            Matches(false, ticked: false, onlyTicked: true);
        }

        [Case("R69")]
        private static void AllThreeTogether() => Matches(true, "anima", "Royalty", true, true);

        [Case("R70")]
        private static void OneOfThreeFails()
        {
            Matches(false, "oak", "Royalty", true, true);
            Matches(false, "anima", "Core", true, true);
            Matches(false, "anima", "Royalty", false, true);
        }

        // GroundskeeperSettings

        private static void AsTheyCome(GroundskeeperSettings settings)
        {
            Check.Equal(true, settings.ClearPlants, "clear plants");
            Check.Equal(true, settings.ClearTrees, "clear trees");
            Check.Equal(true, settings.ClearChunks, "clear rocks");
            Check.Equal(true, settings.ClearSand, "clear sand");
            Check.Equal(true, settings.ClearSnow, "clear snow");
            Check.Equal(false, settings.KeepClean, "keep the area clean");
            Check.Equal(0, settings.PlantChanges.Count, "plant changes");
        }

        [Case("R71")]
        private static void SettingsAsTheyCome() => AsTheyCome(new GroundskeeperSettings());

        [Case("R72")]
        private static void ReturnToDefault()
        {
            var settings = new GroundskeeperSettings
            {
                ClearPlants = false,
                ClearTrees = false,
                ClearChunks = false,
                ClearSand = false,
                ClearSnow = false,
                KeepClean = true
            };
            settings.SetPlantTicked("Plant_Grass", true, false);
            settings.SetPlantTicked("Plant_TreeAnima", false, true);
            Check.Equal(2, settings.PlantChanges.Count, "plant changes before");

            settings.ReturnToDefault();
            AsTheyCome(settings);
        }

        [Case("R73")]
        private static void ChangeIsNoticed()
        {
            var settings = new GroundskeeperSettings();
            int before = settings.Version;
            settings.ClearSnow = false;
            Check.True(settings.Version > before, "higher after changing a switch");

            before = settings.Version;
            settings.SetPlantTicked("Plant_Grass", true, false);
            Check.True(settings.Version > before, "higher after ticking a plant");

            before = settings.Version;
            settings.ReturnToDefault();
            Check.True(settings.Version > before, "higher after Return to Default");
        }
    }
}
