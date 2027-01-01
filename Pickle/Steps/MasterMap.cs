using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Groundskeeper.Steps
{
    /// <summary>One of the master map's colonists and where they stand.</summary>
    internal sealed class TestPawn
    {
        public readonly string Name;
        public readonly int X;
        public readonly int Z;
        public readonly bool Female;
        public readonly string LastName;

        public TestPawn(string name, int x, int z, bool female = false, string lastName = null)
        {
            Name = name;
            X = x;
            Z = z;
            Female = female;
            LastName = lastName;
        }

        public override string ToString() => $"{Name}: colonist {(Female ? "female" : "male")} {LastName} ({X},{Z})";
    }

    /// <summary>
    /// The definition of the master test map, as written in section 2 of
    /// specs/001-ground-clearing/test-plan.md: every value the master test save is built from. Bump
    /// <see cref="DefinitionVersion"/> whenever the build code changes in a way these values don't
    /// show, so the master is rebuilt. Pure data and file helpers, safe on any thread.
    /// </summary>
    internal static class MasterMap
    {
        public const string Name = "gk-base";
        public const string PackageId = "stormravenstudio.groundskeeper";
        public const int DefinitionVersion = 1;
        public const int WorldSeed = 20261231;

        public static string WorldSeedString => WorldSeed.ToString(CultureInfo.InvariantCulture);

        public const int MapSize = 200;
        public const int AreaMinX = 70, AreaMaxX = 140, AreaMinZ = 70, AreaMaxZ = 130;

        /// <summary>The local hour the saved game is at.</summary>
        public const int StartHour = 8;

        public const int ColonistAge = 25;
        public const int PlantsSkill = 20;

        public static readonly TestPawn[] Pawns =
        {
            new TestPawn("Wren", 80, 80, female: true, lastName: "Ashby"),
            new TestPawn("Tam", 80, 90, lastName: "Birch"),
        };

        public const string BuildSaveName = "GroundskeeperTests-master-build";
        public const string TrialSaveName = "GroundskeeperTests-master-trial";

        /// <summary>What the fingerprint hashes; the stamp keeps a readable copy.</summary>
        public static string CanonicalText => string.Join("\n", new[]
        {
            "name=" + Name,
            "definitionVersion=" + DefinitionVersion,
            "worldSeed=" + WorldSeedString,
            "mapSize=" + MapSize,
            "tile=first temperate forest tile, flat, that allows a settlement; summer",
            "start=Crashlanded quick test, run until the drop pods have landed",
            "storyteller=no incidents; no wild plant or animal spawning; clear weather held",
            "research=none done",
            $"testArea=({AreaMinX},{AreaMinZ})-({AreaMaxX},{AreaMaxZ}) bare soil, unroofed, unfogged, empty, no snow or sand",
            "homeArea=empty, does not grow by itself; zones=none; designations=none",
            "startHour=" + StartHour,
            $"humans=undrafted adults aged {ColonistAge} without health conditions, traits or incapabilities; "
                + $"Plants {PlantsSkill}; work all hours; every work type off; ideoligion without a rule on cutting trees",
            "pawns=" + string.Join("; ", Pawns.Select(p => p.ToString())),
            "otherPawns=none",
            "paused=true",
        }) + "\n";

        public static string Fingerprint => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(CanonicalText))).ToLowerInvariant();

        public static string FileSha256(string path)
        {
            using FileStream stream = File.OpenRead(path);
            return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
        }

        public static string RwsPath(string fixturesDir) => Path.Combine(fixturesDir, Name + ".rws");

        public static string TmpPath(string fixturesDir) => Path.Combine(fixturesDir, Name + ".rws.tmp");

        public static string StampPath(string fixturesDir) => Path.Combine(fixturesDir, Name + ".fingerprint.txt");

        public static bool IsUnder(string path, string dir)
        {
            string full = Path.GetFullPath(path).Replace('/', '\\').TrimEnd('\\');
            string root = Path.GetFullPath(dir).Replace('/', '\\').TrimEnd('\\');
            return full.Equals(root, StringComparison.OrdinalIgnoreCase) || full.StartsWith(root + "\\", StringComparison.OrdinalIgnoreCase);
        }
    }

    /// <summary>The stamp next to the master save, written last in a build.</summary>
    internal sealed class MasterStamp
    {
        private const string DefinitionHeader = "--- definition ---";

        public string Fingerprint;
        public string RwsSha256;
        public string GameVersion;
        public List<string> Mods = new List<string>();

        public static MasterStamp Read(string path)
        {
            var stamp = new MasterStamp();
            foreach (string line in File.ReadAllLines(path).TakeWhile(l => l != DefinitionHeader))
            {
                int eq = line.IndexOf('=');
                if (eq <= 0)
                {
                    continue;
                }

                string value = line.Substring(eq + 1);
                switch (line.Substring(0, eq))
                {
                    case "fingerprint": stamp.Fingerprint = value; break;
                    case "rwsSha256": stamp.RwsSha256 = value; break;
                    case "gameVersion": stamp.GameVersion = value; break;
                    case "mods": stamp.Mods = value.Split(';').ToList(); break;
                }
            }

            return stamp;
        }

        public void Write(string path)
        {
            File.WriteAllText(path,
                $"fingerprint={Fingerprint}\nrwsSha256={RwsSha256}\ngameVersion={GameVersion}\nmods={string.Join(";", Mods)}\n"
                + DefinitionHeader + "\n" + MasterMap.CanonicalText,
                new UTF8Encoding(false));
        }
    }
}
