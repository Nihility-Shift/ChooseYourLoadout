using CG.Client.UserData;
using CG.Game.Scenarios;
using HarmonyLib;
using Photon.Pun;
using ResourceAssets;
using System.Collections.Generic;
using System.Linq;

namespace ChooseYourLoadout
{
    [HarmonyPatch(typeof(ShipLoadoutDataContainer), "GetUnlockedShipDefinitionsFromHighestRankPlayer")]
    class Patch
    {
        /// <summary>
        /// Finds Session unlocked ships and adds to visible ships list.
        /// 
        /// The patched method is always called when the ship loadout terminal is loaded. There is a minor issue where the host changing in the hub won't update the displayed loadouts.
        /// </summary>
        /// <param name="__instance"></param>
        /// <param name="__result"></param>
        static void Postfix(ShipLoadoutDataContainer __instance, ref List<ShipLoadoutDataDef> __result)
        {
            if (!VoidManagerPlugin.HostHasMod) return;

            int num = ScenarioCriteriaHelper.FindHighestPlayerRank();
            foreach (UnlockItemDef unlockItemDef in UnlockContainer.Instance.GetUnlocksFromContainer(__instance).Where(t => t.UnlockOptions.UnlockCriteria == UnlockCriteriaType.Session))
            {
                ShipLoadoutDataDef assetDefById = __instance.GetAssetDefById(unlockItemDef.AssetGuid, true);
                __result.Add(assetDefById);
            }
        }
    }
}
