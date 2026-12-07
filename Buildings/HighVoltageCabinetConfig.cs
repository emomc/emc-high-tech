using TUNING;
using UnityEngine;

namespace EmcHighTech
{
    public sealed class HighVoltageCabinetConfig : PowerTransformerSmallConfig
    {
        public new const string ID = "EmcHighTechHighVoltageCabinet";
        internal const float CapacityJoules = 48_600_000f;
        internal const float ChargeWatts = 5_000f;
        internal const float OutputWatts = 11_500f;

        public override BuildingDef CreateBuildingDef()
        {
            var def = BuildingTemplates.CreateBuildingDef(
                ID, 2, 2, "emc_hv_cabinet_kanim", 100, 60f,
                new[] { 65f, 30f, 15f, 10f, 10f },
                new[] { "Steel", "Aluminum", "Copper", "RefinedCarbon", "Glass" },
                1600f, BuildLocationRule.OnFloor, BUILDINGS.DECOR.BONUS.TIER1, NOISE_POLLUTION.NONE);

            def.RequiresPowerInput = true;
            def.RequiresPowerOutput = true;
            def.PowerInputOffset = new CellOffset(0, 1);
            def.PowerOutputOffset = new CellOffset(1, 0);
            def.ElectricalArrowOffset = def.PowerOutputOffset;
            def.GeneratorWattageRating = OutputWatts;
            def.GeneratorBaseCapacity = OutputWatts;
            def.ViewMode = OverlayModes.Power.ID;
            def.AudioCategory = "Metal";
            def.SelfHeatKilowattsWhenActive = 0.5f;
            return def;
        }

        public override void ConfigureBuildingTemplate(GameObject go, Tag prefabTag)
        {
            var battery = go.AddOrGet<CabinetBattery>();
            base.ConfigureBuildingTemplate(go, prefabTag);
            battery.capacity = CapacityJoules;
            battery.chargeWattage = ChargeWatts;
        }

        public override void DoPostConfigureComplete(GameObject go)
        {
            Object.DestroyImmediate(go.GetComponent<EnergyConsumer>());
        }
    }
}
