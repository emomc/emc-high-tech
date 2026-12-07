using HarmonyLib;

namespace EmcHighTech
{
    internal static class ModuleRegistration
    {
        private const string ResearchId = "PrettyGoodConductors";

        [HarmonyPatch(typeof(GeneratedBuildings), nameof(GeneratedBuildings.LoadGeneratedBuildings))]
        private static class BuildMenuPatch
        {
            private static void Prefix()
            {
                AddBuildingStrings(
                    HighVoltageTransformerConfig.ID,
                    "超高压变电模组",
                    "将两条电路分开，向输出端最多输送 20 千瓦。",
                    "超高压模块电池的变电组件。上格输入电力，下格接出储能支路。");
                AddBuildingStrings(
                    HighVoltageStorageConfig.ID,
                    "超高压储能模组",
                    "储存最多 400 千焦电能，并在同一条电路上充放电。多台并联可以扩充总容量。",
                    "超高压模块电池的储能组件。可接在变电模组的输出侧，也可接入独立电网。");

                AddBuildingStrings(
                    HighVoltageCabinetConfig.ID,
                    "超高压一体储能柜",
                    "储存电能，并通过独立的输出电路给设备供电。",
                    "内置电池和变电装置。左上端口连接供电网，右下端口连接需要供电的支路。");

                ModUtil.AddBuildingToPlanScreen("Power", HighVoltageCabinetConfig.ID, "batteries", BatterySmartConfig.ID);
            }

            private static void AddBuildingStrings(string id, string name, string effect, string description)
            {
                string key = "STRINGS.BUILDINGS.PREFABS." + id.ToUpperInvariant();
                Strings.Add(key + ".NAME", name);
                Strings.Add(key + ".EFFECT", effect);
                Strings.Add(key + ".DESC", description);
            }
        }

        [HarmonyPatch(typeof(Db), nameof(Db.Initialize))]
        private static class ResearchPatch
        {
            private static void Postfix(Db __instance)
            {
                var tech = __instance.Techs.Get(ResearchId);
                tech.AddUnlockedItemIDs(HighVoltageCabinetConfig.ID);
            }
        }
    }
}
