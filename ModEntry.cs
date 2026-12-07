using HarmonyLib;
using KMod;
using UnityEngine;

namespace EmcHighTech
{
    public sealed class ModEntry : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            Debug.Log("[EMC高科] Mod loaded.");
        }
    }
}
