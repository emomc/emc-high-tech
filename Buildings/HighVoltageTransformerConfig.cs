using TUNING;
using UnityEngine;

namespace EmcHighTech
{
    public sealed class HighVoltageTransformerConfig : PowerTransformerSmallConfig
    {
        public new const string ID = "EmcHighTechHighVoltageTransformer";
        internal const float MaxWatts = 20_000f;

        public override BuildingDef CreateBuildingDef()
        {
            var def = BuildingTemplates.CreateBuildingDef(
                ID, 1, 2, "emc_hv_transformer_kanim", 100, 60f,
                BUILDINGS.CONSTRUCTION_MASS_KG.TIER4, MATERIALS.REFINED_METALS, 1600f,
                BuildLocationRule.OnFloor, BUILDINGS.DECOR.PENALTY.TIER1, NOISE_POLLUTION.NOISY.TIER3);

            def.RequiresPowerInput = true;
            def.RequiresPowerOutput = true;
            def.PowerInputOffset = new CellOffset(0, 1);
            def.PowerOutputOffset = new CellOffset(0, 0);
            def.ElectricalArrowOffset = def.PowerOutputOffset;
            def.GeneratorWattageRating = MaxWatts;
            def.GeneratorBaseCapacity = MaxWatts;
            def.ViewMode = OverlayModes.Power.ID;
            def.AudioCategory = "Metal";
            def.SelfHeatKilowattsWhenActive = 2f;
            def.PermittedRotations = PermittedRotations.FlipH;
            def.AddSearchTerms(STRINGS.SEARCH_TERMS.POWER);
            return def;
        }
    }
}
