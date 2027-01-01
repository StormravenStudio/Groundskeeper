using System.Collections.Generic;
using Verse;

namespace Groundskeeper
{
    /// <summary>The ground just outside the area, where chunks go when no stockpile takes them.</summary>
    public static class DropRing
    {
        /// <summary>
        /// The cells that aren't marked and lie within <paramref name="reach"/> of a marked cell, a diagonal
        /// step counting as one. Each cell once, all on the map. The cost goes by the size of the map, not by
        /// the size of the area.
        /// </summary>
        public static List<IntVec3> Cells(IEnumerable<IntVec3> marked, int mapWidth, int mapHeight, int reach)
        {
            bool[] isMarked = new bool[mapWidth * mapHeight];
            foreach (IntVec3 cell in marked)
            {
                isMarked[cell.z * mapWidth + cell.x] = true;
            }

            // With diagonals counting as one, "within reach" is a square around each marked cell: spreading
            // along the rows first, then spreading that along the columns, covers it.
            bool[] nearInRow = new bool[isMarked.Length];
            for (int z = 0; z < mapHeight; z++)
            {
                Spread(isMarked, nearInRow, z * mapWidth, 1, mapWidth, reach);
            }

            bool[] near = new bool[isMarked.Length];
            for (int x = 0; x < mapWidth; x++)
            {
                Spread(nearInRow, near, x, mapWidth, mapHeight, reach);
            }

            List<IntVec3> ring = new List<IntVec3>();
            for (int i = 0; i < near.Length; i++)
            {
                if (near[i] && !isMarked[i])
                {
                    ring.Add(new IntVec3(i % mapWidth, 0, i / mapWidth));
                }
            }

            return ring;
        }

        /// <summary>Along one row or column, sets every place within reach of a set one, looking both ways.</summary>
        private static void Spread(bool[] from, bool[] to, int start, int step, int count, int reach)
        {
            int sinceSet = reach + 1;
            for (int i = 0; i < count; i++)
            {
                int index = start + i * step;
                sinceSet = from[index] ? 0 : sinceSet + 1;
                if (sinceSet <= reach)
                {
                    to[index] = true;
                }
            }

            sinceSet = reach + 1;
            for (int i = count - 1; i >= 0; i--)
            {
                int index = start + i * step;
                sinceSet = from[index] ? 0 : sinceSet + 1;
                if (sinceSet <= reach)
                {
                    to[index] = true;
                }
            }
        }
    }
}
