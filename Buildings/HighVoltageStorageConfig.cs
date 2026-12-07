using TUNING;
using UnityEngine;

namespace EmcHighTech
{
    public sealed class HighVoltageStorageConfig : BaseBatteryConfig
    {
        public const string ID = "EmcHighTechHighVoltageStorage";

        public override BuildingDef CreateBuildingDef()
        {
            var def = CreateBuildingDef(
                ID, 1, 2, 100, "emc_hv_storage_kanim", 60f,
                BUILDINGS.CONSTRUCTION_MASS_KG.TIER4, MATERIALS.REFINED_METALS, 1600f,
                0f, 1f, BUILDINGS.DECOR.PENALTY.TIER1, NOISE_POLLUTION.NONE);

            def.AddSearchTerms(STRINGS.SEARCH_TERMS.POWER);
            return def;
        }

        public override void ConfigureBuildingTemplate(GameObject go, Tag prefabTag)
        {
            base.ConfigureBuildingTemplate(go, prefabTag);
            go.GetComponent<KPrefabID>().AddTag(RoomConstraints.ConstraintTags.PowerBuilding);
        }

        public override void DoPostConfigureComplete(GameObject go)
        {
            base.DoPostConfigureComplete(go);
            var battery = go.GetComponent<Battery>();
            battery.capacity = 400_000f;
            battery.chargeWattage = HighVoltageTransformerConfig.MaxWatts;
            battery.joulesLostPerSecond = 1_000f / 600f;
        }
    }
}
