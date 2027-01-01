using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Groundskeeper
{
    /// <summary>One plant kind in the list of the options page.</summary>
    public class PlantRow
    {
        public ThingDef Def;
        public string Name;

        /// <summary>The mod or DLC the plant comes from. Empty if the game doesn't know.</summary>
        public string Mod;

        public bool StartingValue;
    }

    /// <summary>
    /// The options page: the list of plants to leave alone, with its search, mod filter and "Only show ticked".
    /// The rows are only worked out again when something changes.
    /// </summary>
    public class OptionsWindow
    {
        private const float Gap = 8f;
        private const float RowHeight = 28f;
        private const float ToolbarHeight = 30f;
        private const float CheckboxSize = 24f;

        private List<PlantRow> allRows;
        private List<string> modNames;

        private readonly List<PlantRow> shownRows = new List<PlantRow>();
        private bool shownStale = true;
        private GroundskeeperSettings shownWithSettings;

        private int tickedCount;
        private GroundskeeperSettings countedWithSettings;
        private int countedWithVersion;

        private Vector2 scroll;

        /// <summary>Every plant kind in the game, sorted by name, then by mod.</summary>
        public IReadOnlyList<PlantRow> AllRows
        {
            get
            {
                if (allRows == null)
                {
                    BuildRows();
                }

                return allRows;
            }
        }

        /// <summary>The rows the search, the mod and "Only show ticked" leave.</summary>
        public IReadOnlyList<PlantRow> ShownRows
        {
            get
            {
                if (shownStale || shownWithSettings != Settings)
                {
                    FilterRows();
                }

                return shownRows;
            }
        }

        /// <summary>The mods that have plants, sorted by name.</summary>
        public IReadOnlyList<string> ModNames
        {
            get
            {
                if (allRows == null)
                {
                    BuildRows();
                }

                return modNames;
            }
        }

        public string Search { get; private set; } = "";

        /// <summary>The mod the list is narrowed to, or null for all mods.</summary>
        public string ChosenMod { get; private set; }

        public bool OnlyTicked { get; private set; }

        /// <summary>The ticked plants that are in the game, whatever the list is narrowed to.</summary>
        public int TickedCount
        {
            get
            {
                GroundskeeperSettings settings = Settings;
                if (settings != countedWithSettings || settings.Version != countedWithVersion)
                {
                    tickedCount = 0;
                    foreach (PlantRow row in AllRows)
                    {
                        if (IsTicked(row))
                        {
                            tickedCount++;
                        }
                    }

                    countedWithSettings = settings;
                    countedWithVersion = settings.Version;
                }

                return tickedCount;
            }
        }

        private static GroundskeeperSettings Settings => GroundskeeperMod.Settings;

        public bool IsTicked(PlantRow row) => Settings.IsPlantTicked(row.Def.defName, row.StartingValue);

        /// <summary>
        /// Ticks or unticks a plant. The list stays as it is, so that with "Only show ticked" on a slip can be
        /// put right.
        /// </summary>
        public void SetTicked(PlantRow row, bool ticked)
        {
            Settings.SetPlantTicked(row.Def.defName, ticked, row.StartingValue);
        }

        public void SetSearch(string search)
        {
            if (search != Search)
            {
                Search = search;
                ListChanged();
            }
        }

        public void SetMod(string mod)
        {
            if (mod != ChosenMod)
            {
                ChosenMod = mod;
                ListChanged();
            }
        }

        public void SetOnlyTicked(bool onlyTicked)
        {
            if (onlyTicked != OnlyTicked)
            {
                OnlyTicked = onlyTicked;
                ListChanged();
            }
        }

        /// <summary>How the page is when it is next opened: nothing narrows the list.</summary>
        public void Reset()
        {
            Search = "";
            ChosenMod = null;
            OnlyTicked = false;
            ListChanged();
        }

        public void Draw(Rect inRect)
        {
            float y = inRect.y;

            Text.Font = GameFont.Medium;
            var headingRect = new Rect(inRect.x, y, inRect.width, Text.LineHeight);
            Widgets.Label(headingRect, "GK_PlantsHeading".Translate());
            y = headingRect.yMax;

            Text.Font = GameFont.Small;
            var hintRect = new Rect(inRect.x, y, inRect.width, Text.LineHeight);
            Widgets.Label(hintRect, "GK_PlantsHint".Translate());
            y = hintRect.yMax + Gap;

            DrawToolbar(new Rect(inRect.x, y, inRect.width, ToolbarHeight));
            y += ToolbarHeight + Gap;

            DrawList(new Rect(inRect.x, y, inRect.width, inRect.yMax - y));
        }

        private void DrawToolbar(Rect rect)
        {
            var searchRect = new Rect(rect.x, rect.y, 220f, rect.height);
            SetSearch(Widgets.TextField(searchRect, Search));
            if (Search.Length == 0)
            {
                Text.Anchor = TextAnchor.MiddleLeft;
                GUI.color = Color.gray;
                Widgets.Label(searchRect.ContractedBy(6f, 0f), "GK_Search".Translate());
                GUI.color = Color.white;
                Text.Anchor = TextAnchor.UpperLeft;
            }

            var modRect = new Rect(searchRect.xMax + Gap, rect.y, 240f, rect.height);
            string modLabel = ChosenMod ?? "GK_AllMods".Translate().ToString();
            if (Widgets.ButtonText(modRect, "GK_ModFilter".Translate(modLabel).ToString().Truncate(modRect.width - 12f)))
            {
                OpenModMenu();
            }

            string onlyLabel = "GK_OnlyTicked".Translate();
            var onlyRect = new Rect(modRect.xMax + Gap * 2f, rect.y + (rect.height - CheckboxSize) / 2f,
                Text.CalcSize(onlyLabel).x + CheckboxSize + Gap, CheckboxSize);
            bool onlyTicked = OnlyTicked;
            Widgets.CheckboxLabeled(onlyRect, onlyLabel, ref onlyTicked);
            SetOnlyTicked(onlyTicked);

            Text.Anchor = TextAnchor.MiddleRight;
            Widgets.Label(new Rect(onlyRect.xMax, rect.y, rect.xMax - onlyRect.xMax, rect.height),
                "GK_TickedCount".Translate(TickedCount));
            Text.Anchor = TextAnchor.UpperLeft;
        }

        private void OpenModMenu()
        {
            var options = new List<FloatMenuOption>
            {
                new FloatMenuOption("GK_AllMods".Translate(), () => SetMod(null))
            };
            foreach (string name in ModNames)
            {
                string mod = name;
                options.Add(new FloatMenuOption(mod, () => SetMod(mod)));
            }

            Find.WindowStack.Add(new FloatMenu(options));
        }

        private void DrawList(Rect rect)
        {
            Widgets.DrawMenuSection(rect);
            Rect outRect = rect.ContractedBy(4f);
            IReadOnlyList<PlantRow> rows = ShownRows;
            if (rows.Count == 0)
            {
                Widgets.Label(outRect.ContractedBy(4f), "GK_NoPlants".Translate());
                return;
            }

            var viewRect = new Rect(0f, 0f, outRect.width - 16f, rows.Count * RowHeight);
            Widgets.BeginScrollView(outRect, ref scroll, viewRect);

            // Only the rows that can be seen are drawn, so a long list costs no more than a short one.
            int first = Math.Max(0, (int)(scroll.y / RowHeight));
            int last = Math.Min(rows.Count - 1, (int)((scroll.y + outRect.height) / RowHeight));
            for (int i = first; i <= last; i++)
            {
                DrawRow(new Rect(0f, i * RowHeight, viewRect.width, RowHeight), rows[i], i % 2 == 1);
            }

            Widgets.EndScrollView();
        }

        private void DrawRow(Rect rect, PlantRow row, bool shaded)
        {
            if (shaded)
            {
                Widgets.DrawLightHighlight(rect);
            }

            Widgets.DrawHighlightIfMouseover(rect);

            bool ticked = IsTicked(row);
            Widgets.CheckboxDraw(rect.x + 4f, rect.y + (rect.height - CheckboxSize) / 2f, ticked, false, CheckboxSize);

            float nameX = rect.x + CheckboxSize + 12f;
            float nameWidth = (rect.xMax - nameX) * 0.6f;
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(new Rect(nameX, rect.y, nameWidth, rect.height), row.Name.Truncate(nameWidth));

            var modRect = new Rect(nameX + nameWidth, rect.y, rect.xMax - nameX - nameWidth - 6f, rect.height);
            Text.Anchor = TextAnchor.MiddleRight;
            GUI.color = Color.gray;
            Widgets.Label(modRect, row.Mod.Truncate(modRect.width));
            GUI.color = Color.white;
            Text.Anchor = TextAnchor.UpperLeft;

            if (Widgets.ButtonInvisible(rect))
            {
                SetTicked(row, !ticked);
                (ticked ? SoundDefOf.Checkbox_TurnedOff : SoundDefOf.Checkbox_TurnedOn).PlayOneShotOnCamera();
            }
        }

        private void ListChanged()
        {
            shownStale = true;
            scroll = Vector2.zero;
        }

        private void BuildRows()
        {
            allRows = DefDatabase<ThingDef>.AllDefsListForReading
                .Where(def => def.plant != null)
                .Select(def => new PlantRow
                {
                    Def = def,
                    Name = def.LabelCap.ToString(),
                    Mod = def.modContentPack?.Name ?? "",
                    StartingValue = PlantList.IsStartingPlant(def.defName,
                        def.plant.treeCategory == TreeCategory.Super)
                })
                .OrderBy(row => row.Name, StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(row => row.Mod, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            modNames = allRows.Select(row => row.Mod)
                .Where(mod => mod.Length > 0)
                .Distinct()
                .OrderBy(mod => mod, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        private void FilterRows()
        {
            shownRows.Clear();
            foreach (PlantRow row in AllRows)
            {
                if (PlantList.Matches(row.Name, Search, row.Mod, ChosenMod, IsTicked(row), OnlyTicked))
                {
                    shownRows.Add(row);
                }
            }

            shownStale = false;
            shownWithSettings = Settings;
        }
    }
}
