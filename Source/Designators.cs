using RimWorld;
using UnityEngine;
using Verse;

namespace Groundskeeper
{
    /// <summary>The two buttons in the Zone tab. They drag like the home area buttons.</summary>
    public abstract class Designator_GroundClearing : Designator_Cells
    {
        private readonly bool marks;

        protected Designator_GroundClearing(bool marks, string label, string description, string iconPath)
        {
            this.marks = marks;
            defaultLabel = label.Translate();
            defaultDesc = description.Translate();
            icon = ContentFinder<Texture2D>.Get(iconPath);
            soundDragSustain = marks ? SoundDefOf.Designate_DragAreaAdd : SoundDefOf.Designate_DragAreaDelete;
            soundDragChanged = null;
            soundSucceeded = marks ? SoundDefOf.Designate_ZoneAdd : SoundDefOf.Designate_ZoneDelete;
            useMouseIcon = true;
        }

        public override DrawStyleCategoryDef DrawStyleCategory => DrawStyleCategoryDefOf.Areas;

        public override bool DragDrawMeasurements => true;

        private MapComponent_GroundClearing Clearing => Map.GetComponent<MapComponent_GroundClearing>();

        public override AcceptanceReport CanDesignateCell(IntVec3 c)
        {
            return c.InBounds(Map) && Clearing.IsMarked(c) != marks;
        }

        public override void DesignateSingleCell(IntVec3 c)
        {
            Clearing.SetMarked(c, marks);
        }

        public override void SelectedUpdate()
        {
            GenUI.RenderMouseoverBracket();
            Clearing.MarkForDraw();
        }
    }

    public class Designator_GroundClearingExpand : Designator_GroundClearing
    {
        public Designator_GroundClearingExpand()
            : base(true, "GK_ExpandLabel", "GK_ExpandDesc", "UI/Designators/GroundClearingOn")
        {
        }
    }

    public class Designator_GroundClearingClear : Designator_GroundClearing
    {
        public Designator_GroundClearingClear()
            : base(false, "GK_ClearLabel", "GK_ClearDesc", "UI/Designators/GroundClearingOff")
        {
        }
    }
}
