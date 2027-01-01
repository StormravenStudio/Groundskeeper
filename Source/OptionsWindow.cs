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

    /// <summary>One of the switches at the top of the options page.</summary>
    public class OptionSwitch
    {
        public readonly string LabelKey;
        public readonly Func<GroundskeeperSettings, bool> Get;
        public readonly Action<GroundskeeperSettings, bool> Set;

        public OptionSwitch(string labelKey, Func<GroundskeeperSettings, bool> get,
            Action<GroundskeeperSettings, bool> set)
        {
            LabelKey = labelKey;
            Get = get;
            Set = set;
        }
    }

    /// <summary>
    /// The options page: the switches, and the list of plants to leave alone, with its search, mod filter and
    /// "Only show ticked". The rows are only worked out again when something changes.
    /// </summary>
    public class OptionsWindow
    {
        private const float Gap = 8f;
        private const float RowHeight = 28f;
        private const float ToolbarHeight = 30f;
        private const float CheckboxSize = 24f;
        private const float ButtonHeight = 35f;

        /// <summary>What colonists clear from the area, in one row.</summary>
        private static readonly OptionSwitch[] ClearSwitches =
        {
            new OptionSwitch("GK_SwitchPlants", s => s.ClearPlants, (s, on) => s.ClearPlants = on),
            new OptionSwitch("GK_SwitchTrees", s => s.ClearTrees, (s, on) => s.ClearTrees = on),
            new OptionSwitch("GK_SwitchChunks", s => s.ClearChunks, (s, on) => s.ClearChunks = on),
            new OptionSwitch("GK_SwitchSand", s => s.ClearSand, (s, on) => s.ClearSand = on),
            new OptionSwitch("GK_SwitchSnow", s => s.ClearSnow, (s, on) => s.ClearSnow = on)
        };

        private static readonly OptionSwitch KeepCleanSwitch =
            new OptionSwitch("GK_KeepClean", s => s.KeepClean, (s, on) => s.KeepClean = on);

        /// <summary>All six switches, in the order of the page.</summary>
        public static IEnumerable<OptionSwitch> Switches => ClearSwitches.Concat(new[] { KeepCleanSwitch });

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

        public bool IsOn(OptionSwitch option) => option.Get(Settings);

        public void SetSwitch(OptionSwitch option, bool on) => option.Set(Settings, on);

        /// <summary>The switches and ticks as they come. What narrows the list stays.</summary>
        public void ReturnToDefault()
        {
            Settings.ReturnToDefault();
            shownStale = true;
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
            float y = DrawSwitches(inRect);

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

            DrawList(new Rect(inRect.x, y, inRect.width, inRect.yMax - y - ButtonHeight - Gap));

            if (Widgets.ButtonText(new Rect(inRect.x, inRect.yMax - ButtonHeight, 180f, ButtonHeight),
                    "GK_ReturnToDefault".Translate()))
            {
                ReturnToDefault();
            }
        }

        /// <summary>The switches and the line under them. Returns where the next part starts.</summary>
        private float DrawSwitches(Rect inRect)
        {
            float y = inRect.y;

            Text.Font = GameFont.Small;
            var introRect = new Rect(inRect.x, y, inRect.width, Text.LineHeight);
            Widgets.Label(introRect, "GK_SwitchesIntro".Translate());
            y = introRect.yMax + Gap;

            float x = inRect.x;
            foreach (OptionSwitch option in ClearSwitches)
            {
                x = DrawSwitch(x, y, option) + Gap * 3f;
            }

            y += CheckboxSize + Gap;

            float noteX = DrawSwitch(inRect.x, y, KeepCleanSwitch) + Gap * 2f;
            Text.Anchor = TextAnchor.MiddleLeft;
            GUI.color = Color.gray;
            Widgets.Label(new Rect(noteX, y, inRect.xMax - noteX, CheckboxSize), "GK_KeepCleanNote".Translate());
            GUI.color = Color.white;
            Text.Anchor = TextAnchor.UpperLeft;
            y += CheckboxSize + Gap;

            GUI.color = Color.gray;
            Widgets.DrawLineHorizontal(inRect.x, y, inRect.width);
            GUI.color = Color.white;
            return y + Gap;
        }

        /// <summary>One tick box with its name. Returns its right edge.</summary>
        private float DrawSwitch(float x, float y, OptionSwitch option)
        {
            string label = option.LabelKey.Translate();
            var rect = new Rect(x, y, Text.CalcSize(label).x + CheckboxSize + Gap, CheckboxSize);
            bool on = IsOn(option);
            Widgets.CheckboxLabeled(rect, label, ref on);
            SetSwitch(option, on);
            return rect.xMax;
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
